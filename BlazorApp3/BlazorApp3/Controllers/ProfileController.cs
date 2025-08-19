using BlazorApp3.Data;
using BlazorApp3.Models;
using BlazorApp3.Services;
using BlazorApp3.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Controllers
{
    public class ProfileController(ApplicationDbContext context, IUserService userService) : Controller
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IUserService _userService = userService;
        private readonly PasswordHasher<User> _passwordHasher = new();

        // GET: Profile/Index
        public async Task<IActionResult> Index()
        {
            var userId = _userService.GetDecryptedUserId();

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound();

            var model = new StudentDetailsViewModel

            {
                Iduser = user.Iduser,
                Ime = user.Ime,
                Prezime = user.Prezime,
                Email = user.Email
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest();

            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            var model = new StudentEditViewModel
            {
                Iduser = user.Iduser,
                Ime = user.Ime,
                Prezime = user.Prezime,
                Email = user.Email
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(StudentEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.Users.FindAsync(model.Iduser);
            if (user == null)
                return NotFound();

            user.Ime = model.Ime;
            user.Prezime = model.Prezime;
            user.Email = model.Email;

            // Only update password if new one was provided
            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                var hashed = _passwordHasher.HashPassword(user, model.NewPassword);
                user.Password = hashed;
            }

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Profil je uspješno ažuriran.";
            return RedirectToAction("Index");
        }

    }

}
