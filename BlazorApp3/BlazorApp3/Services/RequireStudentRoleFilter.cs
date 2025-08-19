using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using BlazorApp3.Data;
using Microsoft.EntityFrameworkCore;
using BlazorApp3.Services;

public class RequireStudentRoleFilter : IAsyncActionFilter
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<RequireStudentRoleFilter> _logger;
    private readonly IUserService _userService;

    public RequireStudentRoleFilter(ApplicationDbContext dbContext,
        ILogger<RequireStudentRoleFilter> logger,
        IUserService userService)
    {
        _dbContext = dbContext;
        _logger = logger;
        _userService = userService;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var userId = _userService.GetDecryptedUserId();

        if (string.IsNullOrEmpty(userId))
        {
            _logger.LogWarning("Access denied: No user is logged in.");
            context.Result = new ViewResult
            {
                ViewName = "Error",
                ViewData = new ViewDataDictionary<string>(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                {
                    Model = "You must be logged in to access this page."
                }
            };
            return;
        }

        // ✅ Forcefully get user roles from the database (in case claims are missing)
        var user = _dbContext.Users
                             .Include(u => u.UserInRoles)
                             .ThenInclude(ur => ur.Role)
                             .FirstOrDefault(u => u.Iduser == userId);

        if (user == null)
        {
            _logger.LogWarning($"User {userId} not found in the database.");
            context.Result = new ViewResult
            {
                ViewName = "Error",
                ViewData = new ViewDataDictionary<string>(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                {
                    Model = "User not found."
                }
            };
            return;
        }

        // ✅ Extract roles manually since HttpContext might not contain them
        var roles = user.UserInRoles.Select(ur => ur.Role.Name).ToList();
        _logger.LogInformation($"User {userId} has roles: {string.Join(", ", roles)}");

        // Check if the user is a student
        if (!roles.Contains("Student"))
        {
            _logger.LogWarning($"Access denied: User {userId} does not have the required 'Student' role.");
            context.Result = new ViewResult
            {
                ViewName = "Error",
                ViewData = new ViewDataDictionary<string>(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                {
                    Model = "You do not have permission to access this page."
                }
            };
            return;
        }

        await next(); // Proceed if user is a student
    }
}

