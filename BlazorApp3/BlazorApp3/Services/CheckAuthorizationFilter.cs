using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using BlazorApp3.Data;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using BlazorApp3.Services;

public class CheckAuthorizationFilter : IAsyncActionFilter
{
    private readonly ApplicationDbContext _context;
    private readonly IUserService _userService;

    public CheckAuthorizationFilter(ApplicationDbContext context, IUserService userService)
    {
        _context = context;
        _userService = userService;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var userId = _userService.GetDecryptedUserId();

        if (string.IsNullOrEmpty(userId))
        {
            context.Result = new ViewResult
            {
                ViewName = "Error",
                ViewData = new ViewDataDictionary<string>(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                {
                    Model = "User is not authenticated."
                }
            };
            return;
        }

        // Extract the course ID from the action arguments (if applicable)
        if (context.ActionArguments.TryGetValue("courseId", out var courseIdObj) && courseIdObj is int courseId)
        {
            // Check if the user is an admin
            bool isAdmin = await IsUserAdminAsync(userId);
            if (!isAdmin)
            {
                // Check if the user is the teacher of the course
                bool isTeacher = await IsUserCourseTeacherAsync(courseId, userId);
                if (!isTeacher)
                {
                    context.Result = new ViewResult
                    {
                        ViewName = "Error",
                        ViewData = new ViewDataDictionary<string>(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                        {
                            Model = "You are not authorized to access this resource."
                        }
                    };
                    return;
                }
            }
        }

        // Proceed with the action
        await next();
    }

    private async Task<bool> IsUserCourseTeacherAsync(int courseId, string userId)
    {
        // Check if the user is the teacher for the course
        return await _context.TeachersCourses
                         .AnyAsync(tc => tc.CourseId == courseId && tc.TeacherId == userId);
    }

    private async Task<bool> IsUserAdminAsync(string userId)
    {
        var user = await _context.Users.FindAsync(userId);
        return user?.IsAdmin ?? false;
    }
}
