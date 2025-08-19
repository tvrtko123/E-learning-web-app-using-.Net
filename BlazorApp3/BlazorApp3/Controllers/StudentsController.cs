using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BlazorApp3.Data;
using BlazorApp3.Models;
using BlazorApp3.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace BlazorApp3.Controllers
{
    [ServiceFilter(typeof(AdminAuthorizationFilter))]
    public class StudentsController(ApplicationDbContext context) : Controller
    {
        private readonly ApplicationDbContext _context = context;
        private readonly PasswordHasher<User> _passwordHasher = new();

        // GET: Students
        public async Task<IActionResult> Index(string searchString, int page = 1, int pageSize = 10, string sortOrder = "id_asc")
        {
            // Define query
            var query = _context.Students
                .Include(s => s.Sex)
                .Include(s => s.StudyProgramme)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(s =>
                    s.Ime.Contains(searchString) ||
                    s.Prezime.Contains(searchString) ||
                    s.Idstudent.ToString().Contains(searchString) ||
                    s.Sex.Spol.Contains(searchString) ||
                    s.StudyProgramme.StudijskiProgram.Contains(searchString));
            }

            // Sorting logic
            query = sortOrder switch
            {
                "id_asc" => query.OrderBy(s => s.Idstudent),
                "id_desc" => query.OrderByDescending(s => s.Idstudent),
                "name_asc" => query.OrderBy(s => s.Prezime),
                "name_desc" => query.OrderByDescending(s => s.Prezime),
                _ => query.OrderBy(s => s.Idstudent),// Default sorting by Id ascending
            };

            // Calculate total count of items
            var totalCount = await query.CountAsync();

            // Calculate total pages
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            // Ensure page is within valid range
            page = Math.Max(1, Math.Min(totalPages, page));

            // Fetch students for the current page
            var students = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Setup pagination information and other ViewData
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentSortOrder = sortOrder;
            ViewBag.SearchString = searchString;

            return View(students);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            ViewBag.Sexes = new SelectList(_context.Sexes, "Idsex", "Spol");
            ViewBag.StudyProgrammes = new SelectList(_context.StudyProgrammes, "IdstudyProgramme", "StudijskiProgram");
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Sexes = new SelectList(_context.Sexes, "Idsex", "Spol", model.SexId);
                ViewBag.StudyProgrammes = new SelectList(_context.StudyProgrammes, "IdstudyProgramme", "StudijskiProgram", model.StudyProgrammeId);
                return View(model);
            }

            // Check if user ID already exists
            var existingUser = await _context.Users.FindAsync(model.Iduser);
            if (existingUser != null)
            {
                ModelState.AddModelError("Iduser", "Student s ovim korisničkim imenom već postoji.");
                ViewBag.Sexes = new SelectList(_context.Sexes, "Idsex", "Spol", model.SexId);
                ViewBag.StudyProgrammes = new SelectList(_context.StudyProgrammes, "IdstudyProgramme", "StudijskiProgram", model.StudyProgrammeId);
                return View(model);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var passwordHasher = new PasswordHasher<User>();

                var user = new User
                {
                    Iduser = model.Iduser,
                    Ime = model.Ime,
                    Prezime = model.Prezime,
                    Email = model.Email,
                    IsTeacher = false,
                    IsAdmin = false
                };

                user.Password = passwordHasher.HashPassword(user, model.Password);

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                var student = new Student
                {
                    Idstudent = model.Iduser,
                    Ime = model.Ime,
                    Prezime = model.Prezime,
                    SexId = model.SexId,
                    StudyProgrammeId = model.StudyProgrammeId
                };
                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                var studentRole = await _context.UserRoles.FirstOrDefaultAsync(r => r.Name == "Student") ?? throw new Exception("Student role not found in the database.");
                var userInRole = new UserInRole
                {
                    UserId = user.Iduser,
                    RoleId = studentRole.Idrole,
                    Created = DateTime.Now
                };
                _context.UserInRoles.Add(userInRole);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", $"Error creating student: {ex.Message}");
            }

            ViewBag.Sexes = new SelectList(_context.Sexes, "Idsex", "Spol", model.SexId);
            ViewBag.StudyProgrammes = new SelectList(_context.StudyProgrammes, "IdstudyProgramme", "StudijskiProgram", model.StudyProgrammeId);
            return View(model);
        }

        // GET: Students/Edit/{id}
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .Include(s => s.IdstudentNavigation) // Include User details
                .FirstOrDefaultAsync(s => s.Idstudent == id);

            if (student == null)
            {
                return NotFound();
            }

            var model = new StudentEditViewModel
            {
                Iduser = student.Idstudent,
                Ime = student.Ime,
                Prezime = student.Prezime,
                SexId = student.SexId,
                StudyProgrammeId = student.StudyProgrammeId,
                Email = student.IdstudentNavigation.Email
            };

            ViewBag.Sexes = new SelectList(_context.Sexes, "Idsex", "Spol", student.SexId);
            ViewBag.StudyProgrammes = new SelectList(_context.StudyProgrammes, "IdstudyProgramme", "StudijskiProgram", student.StudyProgrammeId);

            return View(model);
        }

        // POST: Students/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, StudentEditViewModel model)
        {
            if (id != model.Iduser)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Sexes = new SelectList(_context.Sexes, "Idsex", "Spol", model.SexId);
                ViewBag.StudyProgrammes = new SelectList(_context.StudyProgrammes, "IdstudyProgramme", "StudijskiProgram", model.StudyProgrammeId);
                return View(model);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var student = await _context.Students.FindAsync(id);
                if (student == null) return NotFound();

                var user = await _context.Users.FindAsync(id);
                if (user == null) return NotFound();

                // Update student info
                student.Ime = model.Ime;
                student.Prezime = model.Prezime;
                student.SexId = model.SexId;
                student.StudyProgrammeId = model.StudyProgrammeId;

                // Update user info
                user.Ime = model.Ime;
                user.Prezime = model.Prezime;
                user.Email = model.Email;

                // Hash and update password if changed
                if (!string.IsNullOrEmpty(model.NewPassword) && !string.IsNullOrEmpty(model.ConfirmPassword))
                {
                    if (model.NewPassword != model.ConfirmPassword)
                    {
                        ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");
                        ViewBag.Sexes = new SelectList(_context.Sexes, "Idsex", "Spol", model.SexId);
                        ViewBag.StudyProgrammes = new SelectList(_context.StudyProgrammes, "IdstudyProgramme", "StudijskiProgram", model.StudyProgrammeId);
                        return View(model);
                    }

                    var hasher = new PasswordHasher<User>();
                    user.Password = hasher.HashPassword(user, model.NewPassword);
                }

                _context.Update(student);
                _context.Update(user);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", $"Error updating student: {ex.Message}");
            }

            ViewBag.Sexes = new SelectList(_context.Sexes, "Idsex", "Spol", model.SexId);
            ViewBag.StudyProgrammes = new SelectList(_context.StudyProgrammes, "IdstudyProgramme", "StudijskiProgram", model.StudyProgrammeId);

            return View(model);
        }

        // GET: Students/Details/{id}
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .Include(s => s.IdstudentNavigation) // Include User details
                .Include(s => s.Sex)
                .Include(s => s.StudyProgramme)
                .Include(s => s.StudentCourses)
                    .ThenInclude(sc => sc.Course)
                .FirstOrDefaultAsync(s => s.Idstudent == id);

            if (student == null)
            {
                return NotFound();
            }

            var model = new StudentDetailsViewModel
            {
                Iduser = student.Idstudent,
                Ime = student.Ime,
                Prezime = student.Prezime,
                Sex = student.Sex.Spol,
                StudyProgramme = student.StudyProgramme.StudijskiProgram,
                Email = student.IdstudentNavigation.Email,
                EnrolledCourseNames = student.StudentCourses
                    .Select(sc => sc.Course.CourseName)
                    .ToList()
            };

            return View(model);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .Include(s => s.IdstudentNavigation)
                .Include(s => s.Sex)
                .Include(s => s.StudyProgramme)
                .FirstOrDefaultAsync(m => m.Idstudent == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(string id)
        {
            return _context.Students.Any(e => e.Idstudent == id);
        }
    }
}
