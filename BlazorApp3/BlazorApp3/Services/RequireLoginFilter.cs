using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using BlazorApp3.Services;

public class RequireLoginFilter : IAsyncActionFilter
{
    private readonly IUserService _userService;

    public RequireLoginFilter(IUserService userService)
    {
        _userService = userService;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var userId = _userService.GetDecryptedUserId();

        if (string.IsNullOrEmpty(userId))
        {
            // If not logged in, show the error page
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

        await next(); // Proceed if the user is logged in
    }
}
