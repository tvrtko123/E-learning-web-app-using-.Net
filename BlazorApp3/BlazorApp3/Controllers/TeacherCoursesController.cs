using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using BlazorApp3.Data;
using BlazorApp3.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using BlazorApp3.Services;

namespace BlazorApp3.Controllers
{
    [ServiceFilter(typeof(CheckAuthorizationFilter))] // Ensure authorization check
    public class TeacherCoursesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserService _userService;

        public TeacherCoursesController(ApplicationDbContext context, IUserService userService)
        {
            _context = context;
            _userService = userService;
        }

        // GET: TeacherCourses
        public async Task<IActionResult> Index(string searchString, int page = 1, int pageSize = 10, string sortOrder = "name_asc")
        {
            // Get the logged-in teacher's ID
            var teacherId = _userService.GetDecryptedUserId();

            if (string.IsNullOrEmpty(teacherId))
            {
                return View("Error", "User not authenticated.");
            }

            // Fetch only courses assigned to this teacher
            var query = _context.Courses
                .Where(c => c.TeachersCourses.Any(tc => tc.TeacherId == teacherId))
                .Include(c => c.TeachersCourses)
                .ThenInclude(tc => tc.Teacher)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(c =>
                    c.CourseName.Contains(searchString) ||
                    c.TeachersCourses.Any(tc => (tc.Teacher.Ime + " " + tc.Teacher.Prezime).Contains(searchString)));
            }

            // Sorting logic
            query = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(c => c.CourseName),
                "startdate_asc" => query.OrderBy(c => c.BeginDate),
                "startdate_desc" => query.OrderByDescending(c => c.BeginDate),
                _ => query.OrderBy(c => c.CourseName), // default: name_asc
            };

            // Pagination
            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            page = Math.Max(1, Math.Min(totalPages, page));

            var courses = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // ViewData for pagination and filters
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentSortOrder = sortOrder;
            ViewBag.SearchString = searchString;

            return View(courses);
        }

        public IActionResult Create()
        {
            var teacherId = _userService.GetDecryptedUserId();
            if (string.IsNullOrEmpty(teacherId))
                return View("Error", "User not authenticated.");

            // Fetch all teachers except the one creating the course
            var teachers = _context.Teachers
                .Where(t => t.Idteacher != teacherId)
                .Select(t => new SelectListItem
                {
                    Value = t.Idteacher,
                    Text = $"{t.Ime} {t.Prezime}"
                })
                .ToList();

            ViewData["Teachers"] = new SelectList(teachers, "Value", "Text");

            return View();
        }

        // POST: TeacherCourses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
    [Bind("CourseName,BeginDate,Description,Shema,LearningOutcomes,CourseShortName")] Course course,
    List<string> selectedTeacherIds)
        {
            var teacherId = _userService.GetDecryptedUserId();
            if (string.IsNullOrEmpty(teacherId))
                return View("Error", "User not authenticated.");

            if (ModelState.IsValid)
            {
                _context.Add(course);
                await _context.SaveChangesAsync();

                // Always add the creating teacher
                var teacherCourse = new TeachersCourse
                {
                    CourseId = course.Idcourse,
                    TeacherId = teacherId
                };
                _context.TeachersCourses.Add(teacherCourse);

                // Add additional selected teachers if any (excluding the current one)
                if (selectedTeacherIds != null && selectedTeacherIds.Any())
                {
                    foreach (var otherTeacherId in selectedTeacherIds.Where(id => id != teacherId))
                    {
                        var additionalTeacherCourse = new TeachersCourse
                        {
                            CourseId = course.Idcourse,
                            TeacherId = otherTeacherId
                        };
                        _context.TeachersCourses.Add(additionalTeacherCourse);
                    }
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Kolegij {course.CourseName} uspješno dodan.";
                return RedirectToAction(nameof(Index));
            }

            // Repopulate the select list in case of validation errors
            ViewData["Teachers"] = new SelectList(_context.Teachers, "Idteacher", "FullName", selectedTeacherIds);
            return View(course);
        }

        // GET: TeacherCourses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var teacherId = _userService.GetDecryptedUserId();
            if (string.IsNullOrEmpty(teacherId)) return View("Error", "User not authenticated.");

            var course = await _context.Courses
                .Where(c => c.TeachersCourses.Any(tc => tc.TeacherId == teacherId))
                .Include(c => c.TeachersCourses) // Include the join table entries for the course
                    .ThenInclude(tc => tc.Teacher)
                .FirstOrDefaultAsync(m => m.Idcourse == id);

            if (course == null) return NotFound();

            return View(course);
        }

        // GET: TeacherCourses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var teacherId = _userService.GetDecryptedUserId();
            if (string.IsNullOrEmpty(teacherId)) return View("Error", "User not authenticated.");

            var course = await _context.Courses
                .Include(c => c.TeachersCourses)
                .ThenInclude(tc => tc.Teacher)
                .FirstOrDefaultAsync(c => c.Idcourse == id && c.TeachersCourses.Any(tc => tc.TeacherId == teacherId));

            if (course == null) return NotFound();

            // Get all selected teacher IDs
            var selectedTeacherIds = course.TeachersCourses.Select(tc => tc.TeacherId).ToList();

            // Load all teachers (excluding the logged-in teacher)
            var allTeachers = await _context.Teachers
                .Where(t => t.Idteacher != teacherId)
                .ToListAsync();

            // Project to SelectListItem with selected flags
            var teacherList = allTeachers
                .Select(t => new SelectListItem
                {
                    Value = t.Idteacher,
                    Text = $"{t.Ime} {t.Prezime}",
                    Selected = selectedTeacherIds.Contains(t.Idteacher)
                })
                .ToList();

            ViewData["Teachers"] = teacherList;

            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Course updatedCourse, List<string> selectedTeacherIds)
        {
            if (id != updatedCourse.Idcourse) return NotFound();

            var teacherId = _userService.GetDecryptedUserId();
            if (string.IsNullOrEmpty(teacherId)) return View("Error", "User not authenticated.");

            var course = await _context.Courses
                .Include(c => c.TeachersCourses)
                .FirstOrDefaultAsync(c => c.Idcourse == id && c.TeachersCourses.Any(tc => tc.TeacherId == teacherId));

            if (course == null) return Unauthorized();

            if (ModelState.IsValid)
            {
                // Update course fields
                course.CourseName = updatedCourse.CourseName;
                course.CourseShortName = updatedCourse.CourseShortName;
                course.Description = updatedCourse.Description;
                course.LearningOutcomes = updatedCourse.LearningOutcomes;
                course.Shema = updatedCourse.Shema;
                course.BeginDate = updatedCourse.BeginDate;

                // Handle teachers (keep logged-in teacher always linked)
                selectedTeacherIds = selectedTeacherIds ?? new List<string>();

                var existingTeacherIds = course.TeachersCourses.Select(tc => tc.TeacherId).ToList();

                // Remove deselected teachers (but never remove logged-in teacher)
                var teachersToRemove = course.TeachersCourses
                    .Where(tc => tc.TeacherId != teacherId && !selectedTeacherIds.Contains(tc.TeacherId))
                    .ToList();

                _context.TeachersCourses.RemoveRange(teachersToRemove);

                // Add new selected teachers
                var newTeachersToAdd = selectedTeacherIds
                    .Where(id => id != teacherId && !existingTeacherIds.Contains(id))
                    .Select(tid => new TeachersCourse
                    {
                        CourseId = course.Idcourse,
                        TeacherId = tid
                    })
                    .ToList();

                _context.TeachersCourses.AddRange(newTeachersToAdd);

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Kolegij {course.CourseName} uspješno uređen.";

                return RedirectToAction(nameof(Index));
            }

            // Reload dropdown if validation fails
            var allTeachers = await _context.Teachers
                .Where(t => t.Idteacher != teacherId)
                .ToListAsync();

            var teacherList = allTeachers
                .Select(t => new SelectListItem
                {
                    Value = t.Idteacher,
                    Text = $"{t.Ime} {t.Prezime}",
                    Selected = selectedTeacherIds?.Contains(t.Idteacher) ?? false
                })
                .ToList();

            ViewData["Teachers"] = teacherList;

            return View(updatedCourse);
        }

        // GET: TeacherCourses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var teacherId = _userService.GetDecryptedUserId();
            if (string.IsNullOrEmpty(teacherId)) return View("Error", "User not authenticated.");

            var course = await _context.Courses
                .Where(c => c.TeachersCourses.Any(tc => tc.TeacherId == teacherId))
                .Include(c => c.TeachersCourses) // Include the join table entries for the course
                    .ThenInclude(tc => tc.Teacher)
                .FirstOrDefaultAsync(m => m.Idcourse == id);

            if (course == null) return Unauthorized();

            return View(course);
        }

        // POST: TeacherCourses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var teacherId = _userService.GetDecryptedUserId();
            if (string.IsNullOrEmpty(teacherId)) return View("Error", "User not authenticated.");

            var course = await _context.Courses
                .Where(c => c.TeachersCourses.Any(tc => tc.TeacherId == teacherId))
                .Include(c => c.TeachersCourses) // Ensure related entities are loaded
                .FirstOrDefaultAsync(c => c.Idcourse == id);

            if (course == null) return Unauthorized();

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Kolegij {course.CourseName} uspješno obrisan.";
            return RedirectToAction(nameof(Index));
        }

        // Ensure only courses taught by the teacher are fetched
        private bool CourseExistsForTeacher(int id, string teacherId)
        {
            return _context.Courses.Any(c => c.Idcourse == id && c.TeachersCourses.Any(tc => tc.TeacherId == teacherId));
        }
    }
}
