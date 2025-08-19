using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BlazorApp3.Data;
using System.Net;
using BlazorApp3.Services;

public class CheckEnrollmentFilter : IAsyncActionFilter
{
    private readonly ApplicationDbContext _context;
    private readonly IUserService _userService;

    public CheckEnrollmentFilter(ApplicationDbContext context, IUserService userService)
    {
        _context = context;
        _userService = userService;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var userId = _userService.GetDecryptedUserId();

        if (userId == null)
        {
            context.Result = RenderErrorView("You are not logged in.");
            return;
        }

        if (!context.ActionArguments.TryGetValue("courseId", out var courseIdObj) || courseIdObj == null)
        {
            context.Result = RenderErrorView("Invalid course ID.");
            return;
        }

        int courseId = (int)courseIdObj;

        bool isEnrolled = await _context.StudentCourses
            .AnyAsync(sc => sc.Student.Idstudent == userId && sc.CourseId == courseId);

        if (!isEnrolled)
        {
            context.Result = RenderErrorView("You are not enrolled in this course.");
            return;
        }

        await next(); // Proceed if the student is enrolled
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
