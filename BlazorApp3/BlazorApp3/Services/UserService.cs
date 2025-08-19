using Microsoft.AspNetCore.DataProtection;

namespace BlazorApp3.Services
{
    public interface IUserService
    {
        string? GetDecryptedUserId();
        void SetEncryptedUserIdCookie(string userId, bool isAdmin, bool isTeacher);
        void ClearAuthenticationCookies();
    }

    public class UserService : IUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IDataProtector _protector;

        public UserService(IHttpContextAccessor httpContextAccessor, IDataProtectionProvider dataProtectionProvider)
        {
            _httpContextAccessor = httpContextAccessor;
            _protector = dataProtectionProvider.CreateProtector("UserIdProtector");
        }

        public string? GetDecryptedUserId()
        {
            var encryptedUserId = _httpContextAccessor.HttpContext?.Request.Cookies["UserId"];
            if (string.IsNullOrEmpty(encryptedUserId)) return null;

            try
            {
                return _protector.Unprotect(encryptedUserId);
            }
            catch
            {
                return null;
            }
        }

        public void SetEncryptedUserIdCookie(string userId, bool isAdmin, bool isTeacher)
        {
            var encryptedUserId = _protector.Protect(userId);
            var response = _httpContextAccessor.HttpContext?.Response;
            if (response == null) return;

            var options = new CookieOptions
            {
                HttpOnly = true,
                Secure = true, // false if testing locally
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddHours(2)
            };

            response.Cookies.Append("UserId", encryptedUserId, options);
            response.Cookies.Append("IsAdmin", isAdmin ? "true" : "false", options);
            response.Cookies.Append("IsTeacher", isTeacher ? "true" : "false", options);
        }

        public void ClearAuthenticationCookies()
        {
            var response = _httpContextAccessor.HttpContext?.Response;
            if (response != null)
            {
                response.Cookies.Delete("UserId");
                response.Cookies.Delete("IsAdmin");
                response.Cookies.Delete("IsTeacher");
            }
        }
    }
}
