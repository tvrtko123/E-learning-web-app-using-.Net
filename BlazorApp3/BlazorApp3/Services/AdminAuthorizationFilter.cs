using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using BlazorApp3.Data;
using Microsoft.AspNetCore.DataProtection;
using BlazorApp3.Services;

public class AdminAuthorizationFilter : IAsyncActionFilter
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IUserService _userService;

    public AdminAuthorizationFilter(
        ApplicationDbContext dbContext,
        IUserService userService)
    {
        _dbContext = dbContext;
        _userService = userService;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var userId = _userService.GetDecryptedUserId();

        var user = await _dbContext.Users
                                   .Include(u => u.UserInRoles)
                                   .ThenInclude(ur => ur.Role)
                                   .FirstOrDefaultAsync(u => u.Iduser == userId);

        if (user == null || !user.UserInRoles.Any(ur => ur.Role.Name == "Administrator"))
        {
            DenyAccess(context);
            return;
        }

        await next(); // User is an admin, proceed
    }

    private void DenyAccess(ActionExecutingContext context)
    {
        context.Result = new ViewResult
        {
            ViewName = "Error",
            ViewData = new ViewDataDictionary<string>(
                new EmptyModelMetadataProvider(),
                new ModelStateDictionary())
            {
                Model = "You are not authorized to access this resource."
            }
        };
    }
}
