using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BlazorApp3.Models;
using BlazorApp3.ViewModels;
using BlazorApp3.Services;
using BlazorApp3.Data;

namespace BlazorApp3.Controllers
{
    public class AccountsController(ApplicationDbContext context, IUserService userService) : Controller
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IUserService _userService = userService;

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.Users
                                     .Include(u => u.UserInRoles)
                                     .ThenInclude(ur => ur.Role)
                                     .FirstOrDefaultAsync(u => u.Iduser == model.UserId);

            if (user == null)
            {
                ModelState.AddModelError("UserId", "Pogrešno korisničko ime");
                return View(model);
            }

            var hasher = new PasswordHasher<User>();
            var result = hasher.VerifyHashedPassword(user, user.Password, model.Password);
            if (result != PasswordVerificationResult.Success)
            {
                ModelState.AddModelError("Password", "Pogrešna lozinka");
                return View(model);
            }

            var roles = user.UserInRoles.Select(r => r.Role?.Name).ToList();
            bool isAdmin = roles.Contains("Administrator");
            bool isTeacher = roles.Contains("Nastavnik");

            _userService.SetEncryptedUserIdCookie(user.Iduser, isAdmin, isTeacher);

            string redirectUrl;
            if (isAdmin)
            {
                redirectUrl = Url.Action("Index", "Courses"); // Admin and Admin+Teacher+Student go here
            }
            else if (isTeacher)
            {
                redirectUrl = Url.Action("Index", "TeacherCourses");
            }
            else
            {
                redirectUrl = Url.Action("Index", "StudentDashboard");
            }

            return Redirect(returnUrl ?? redirectUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            _userService.ClearAuthenticationCookies(); // This clears UserId, IsAdmin, IsTeacher
            return RedirectToAction("Login", "Accounts");
        }
    }
}
