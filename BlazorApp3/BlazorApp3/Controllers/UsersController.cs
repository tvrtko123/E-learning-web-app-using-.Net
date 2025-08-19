using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BlazorApp3.Data;
using BlazorApp3.Models;

namespace BlazorApp3.Controllers
{
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Users
        public IActionResult Index(string searchString, int page = 1, int pageSize = 10, string sortOrder = "id_asc")
        {
            // Define query
            var query = _context.Users.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(u =>
                    u.Ime.Contains(searchString) ||
                    u.Prezime.Contains(searchString) ||
                    u.Iduser.Contains(searchString));
            }

            // Sorting logic
            switch (sortOrder)
            {
                case "id_asc":
                    query = query.OrderBy(u => u.Iduser);
                    break;
                case "id_desc":
                    query = query.OrderByDescending(u => u.Iduser);
                    break;
                default:
                    query = query.OrderBy(u => u.Iduser); // Default sorting by Id ascending
                    break;
            }

            // Calculate total count of items (users in this case)
            var totalCount = query.Count();

            // Calculate total pages
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            // Ensure page is within valid range
            page = Math.Max(1, Math.Min(totalPages, page));

            // Fetch users for the current page
            var users = query
                            .Skip((page - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();

            // Setup pagination information and other ViewData
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentSortOrder = sortOrder;
            ViewBag.SearchString = searchString;

            return View(users);
        }

        // GET: Users/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.Iduser == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: Users/Create
        // GET: /User/Create
        public IActionResult Create()
        {
            // Populate role options from UserRoles table for dropdown or checkboxes
            var roles = _context.UserRoles.ToList(); // Fetch roles from UserRoles table

            // You can pass roles to the view or use ViewBag/ViewModel
            ViewBag.Roles = roles;

            return View();
        }

        // POST: /User/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User user, int selectedRole)
        {
            if (ModelState.IsValid)
            {
                // Save the user to database
                _context.Users.Add(user);
                _context.SaveChanges();

                // Create UserInRole entry for the selected role
                var userInRole = new UserInRole
                {
                    UserId = user.Iduser,
                    RoleId = selectedRole,
                    Created = DateTime.Now // Set creation date/time
                };

                _context.UserInRoles.Add(userInRole);
                _context.SaveChanges();

                return RedirectToAction("Index", "Users");
            }

            // If model state is not valid, re-render the form with validation errors
            // Populate roles again for the view
            var roles = _context.UserRoles.ToList();
            ViewBag.Roles = roles;

            return View(user);
        }

        // GET: Users/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        // POST: Users/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Iduser,Password,Email,Ime,Prezime,IsAdmin,IsTeacher")] User user)
        {
            if (id != user.Iduser)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(user);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(user.Iduser))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: Users/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.Iduser == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Iduser == id);

            if (user == null)
            {
                return NotFound();
            }

            // Find and delete associated UserInRole entries
            var userInRoles = _context.UserInRoles.Where(ur => ur.UserId == user.Iduser).ToList();

            // Check if there are associated UserInRole entries
            if (userInRoles.Any())
            {
                // Display a message indicating associated entries must be deleted first
                TempData["DeleteMessage"] = "Delete the associated UserInRole entry first.";
                return RedirectToAction(nameof(Delete), new { id }); // Redirect to the same view with message
            }

            // Remove user from Users table
            _context.Users.Remove(user);

            _context.SaveChanges();

            TempData["SuccessMessage"] = "User deleted successfully."; // Optional success message

            return RedirectToAction(nameof(Index));
        }

        private bool UserExists(string id)
        {
            return _context.Users.Any(e => e.Iduser == id);
        }
    }
}
