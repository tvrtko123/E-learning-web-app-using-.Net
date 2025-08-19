using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection;
using BlazorApp3.Data;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;

public class AuthorizeCourseAccessAttribute : TypeFilterAttribute
{
    public AuthorizeCourseAccessAttribute() : base(typeof(AuthorizeCourseAccessFilter))
    {
    }

    private class AuthorizeCourseAccessFilter : IAsyncActionFilter
    {
        private readonly ApplicationDbContext _context;
        private readonly IDataProtector _protector;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthorizeCourseAccessFilter(ApplicationDbContext context, IDataProtectionProvider provider, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _protector = provider.CreateProtector("UserId");
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var cookies = _httpContextAccessor.HttpContext?.Request.Cookies;
            var encryptedUserId = cookies?["UserId"];

            if (string.IsNullOrEmpty(encryptedUserId))
            {
                context.Result = RenderErrorView("User is not authenticated.");
                return;
            }

            string currentUserId;
            try
            {
                currentUserId = _protector.Unprotect(encryptedUserId);
            }
            catch
            {
                context.Result = RenderErrorView("Invalid or tampered authentication cookie.");
                return;
            }

            // Extract courseId and studentId
            if (!context.ActionArguments.TryGetValue("courseId", out var courseIdObj) || courseIdObj is not int courseId)
            {
                context.Result = RenderErrorView("Missing or invalid course ID.");
                return;
            }

            var studentId = context.ActionArguments.TryGetValue("studentId", out var studentIdObj)
                ? studentIdObj as string
                : currentUserId;

            if (studentId == null)
            {
                context.Result = RenderErrorView("Missing student ID.");
                return;
            }

            // Check if admin
            var user = await _context.Users.FindAsync(currentUserId);
            if (user?.IsAdmin == true)
            {
                await next(); return;
            }

            // Check if teacher of the course
            var isTeacher = await _context.TeachersCourses
                .AnyAsync(tc => tc.TeacherId == currentUserId && tc.CourseId == courseId);

            if (isTeacher)
            {
                await next(); return;
            }

            // Check if student viewing their own data
            if (currentUserId == studentId)
            {
                await next(); return;
            }

            // Otherwise unauthorized
            context.Result = RenderErrorView("You are not authorized to access this resource.");
        }

        private ViewResult RenderErrorView(string errorMessage)
        {
            return new ViewResult
            {
                ViewName = "Error",
                ViewData = new ViewDataDictionary<string>(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                {
                    Model = errorMessage
                }
            };
        }
    }
}
