using System.Security.Claims;
using BlazorApp3.Data;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Services
{
    public class CustomAuthenticationStateProvider(
        IUserService userService,
        ILogger<CustomAuthenticationStateProvider> logger,
        ApplicationDbContext dbContext) : AuthenticationStateProvider
    {
        private readonly IUserService _userService = userService;
        private readonly ILogger<CustomAuthenticationStateProvider> _logger = logger;
        private readonly ApplicationDbContext _dbContext = dbContext;

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var state = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

            var userId = _userService.GetDecryptedUserId();
            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogInformation("No user is logged in.");
                return await Task.FromResult(state);
            }

            var user = _dbContext.Users
                                 .Include(u => u.UserInRoles)
                                 .ThenInclude(ur => ur.Role)
                                 .FirstOrDefault(u => u.Iduser == userId);

            if (user != null)
            {
                var claims = new List<Claim> { new Claim(ClaimTypes.Name, userId) };

                foreach (var userInRole in user.UserInRoles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, userInRole.Role.Name));
                }

                var identity = new ClaimsIdentity(claims, "CustomAuth");
                state = new AuthenticationState(new ClaimsPrincipal(identity));

                _logger.LogInformation($"User {userId} is authenticated with roles: {string.Join(", ", claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value))}");
            }
            else
            {
                _logger.LogWarning($"User {userId} not found in the database.");
            }

            var roles = state.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            _logger.LogInformation($"User roles after authentication state: {string.Join(", ", roles)}");

            return await Task.FromResult(state);
        }

        public void MarkUserAsAuthenticated(string userId)
        {
            var user = _dbContext.Users
                                 .Include(u => u.UserInRoles)
                                 .ThenInclude(ur => ur.Role)
                                 .FirstOrDefault(u => u.Iduser == userId);

            if (user != null)
            {
                var claims = new List<Claim> { new Claim(ClaimTypes.Name, userId) };
                var roles = new List<string>();

                foreach (var userInRole in user.UserInRoles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, userInRole.Role.Name));
                    roles.Add(userInRole.Role.Name);
                }

                _logger.LogInformation($"User {userId} is authenticated with roles: {string.Join(", ", roles)}");

                var identity = new ClaimsIdentity(claims, "CustomAuth");
                var principal = new ClaimsPrincipal(identity);
                var state = new AuthenticationState(principal);

                _userService.SetEncryptedUserIdCookie(userId, user.IsAdmin == true, user.IsTeacher == true);

                NotifyAuthenticationStateChanged(Task.FromResult(state));

                _logger.LogInformation("AuthenticationState has been updated.");
            }
            else
            {
                _logger.LogWarning($"User {userId} not found.");
            }
        }

        public void MarkUserAsLoggedOut()
        {
            var state = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            NotifyAuthenticationStateChanged(Task.FromResult(state));
        }

        public void Logout()
        {
            _userService.ClearAuthenticationCookies();
            MarkUserAsLoggedOut();
        }
    }
}
