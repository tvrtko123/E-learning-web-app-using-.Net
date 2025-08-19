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

namespace BlazorApp3.Controllers
{
    [ServiceFilter(typeof(AdminAuthorizationFilter))]
    public class CoursesController(ApplicationDbContext context) : Controller
    {
        private readonly ApplicationDbContext _context = context;

        // GET: Courses
        public async Task<IActionResult> Index(string searchString, int page = 1, int pageSize = 10, string sortOrder = "name_asc")
        {
            // Define query
            var query = _context.Courses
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

            // Calculate total count of items
            var totalCount = await query.CountAsync();

            // Calculate total pages
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            // Ensure page is within valid range
            page = Math.Max(1, Math.Min(totalPages, page));

            // Fetch courses for the current page
            var courses = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Setup pagination information and other ViewData
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentSortOrder = sortOrder;
            ViewBag.SearchString = searchString;
            ViewBag.SourceController = "Courses";

            return View(courses);
        }

        // GET: Courses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses
                .FirstOrDefaultAsync(m => m.Idcourse == id);
            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // GET: Courses/Create
        public IActionResult Create()
        {
            // Fetch the list of teachers and populate the dropdown
            var teachers = _context.Teachers
                .Select(t => new SelectListItem
                {
                    Value = t.Idteacher, // Use the ID of the teacher for selection
                    Text = t.Ime + " " + t.Prezime // Combine first name and last name
                })
                .ToList();

            ViewData["Teachers"] = new SelectList(teachers, "Value", "Text");
            return View();
        }

        // POST: Courses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
        [Bind("Idcourse,CourseName,BeginDate,Description,Shema,LearningOutcomes,CourseShortName")] Course course,
        List<string> selectedTeacherIds)
        {
            if (selectedTeacherIds == null || selectedTeacherIds.Count == 0)
            {
                ModelState.AddModelError("selectedTeacherIds", "Morate odabrati barem jednog nastavnika.");
            }

            if (ModelState.IsValid)
            {
                // Add the course to the database
                _context.Add(course);
                await _context.SaveChangesAsync();

                if (selectedTeacherIds != null && selectedTeacherIds.Count != 0)
                {
                    foreach (var teacherId in selectedTeacherIds)
                    {
                        var teacherCourse = new TeachersCourse
                        {
                            CourseId = course.Idcourse,
                            TeacherId = teacherId
                        };
                        _context.Add(teacherCourse);
                    }
                    await _context.SaveChangesAsync();
                }

                TempData["SuccessMessage"] = $"Kolegij {course.CourseName} uspješno dodan.";

                return RedirectToAction(nameof(Index));
            }

            ViewData["Teachers"] = new SelectList(
                _context.Teachers.Select(t => new {
                    Id = t.Idteacher,
                    FullName = t.Ime + " " + t.Prezime
                }),
                "Id", "FullName", selectedTeacherIds
            );

            return View(course);
        }

        // GET: Courses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses
                .Include(c => c.TeachersCourses)
                .ThenInclude(tc => tc.Teacher)
                .FirstOrDefaultAsync(c => c.Idcourse == id);

            if (course == null)
            {
                return NotFound();
            }

            // Get selected teacher IDs for the course
            var selectedIds = course.TeachersCourses.Select(tc => tc.TeacherId).ToList();

            // Prepare dropdown
            var teacherEntities = await _context.Teachers.ToListAsync();
            var teachers = teacherEntities
                .Select(t => new SelectListItem
                {
                    Value = t.Idteacher.ToString(),
                    Text = $"{t.Ime} {t.Prezime}",
                    Selected = selectedIds.Contains(t.Idteacher)
                })
                .ToList();

            ViewData["Teachers"] = teachers;

            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Course model, List<string> SelectedTeacherIds)
        {
            if (id != model.Idcourse)
            {
                return NotFound();
            }

            if (SelectedTeacherIds == null || SelectedTeacherIds.Count == 0)
            {
                ModelState.AddModelError("selectedTeacherIds", "Morate odabrati barem jednog profesora.");
            }

            if (ModelState.IsValid)
            {
                var course = await _context.Courses
                    .Include(c => c.TeachersCourses)
                    .FirstOrDefaultAsync(c => c.Idcourse == id);

                if (course == null)
                {
                    return NotFound();
                }

                // Update course fields
                course.CourseName = model.CourseName;
                course.CourseShortName = model.CourseShortName;
                course.Description = model.Description;
                course.LearningOutcomes = model.LearningOutcomes;
                course.BeginDate = model.BeginDate;

                // Teacher relationships
                var existingTeacherIds = course.TeachersCourses.Select(tc => tc.TeacherId).ToList();
                var selectedIds = SelectedTeacherIds ?? new List<string>();

                // Remove deselected
                var toRemove = course.TeachersCourses
                    .Where(tc => !selectedIds.Contains(tc.TeacherId))
                    .ToList();
                _context.TeachersCourses.RemoveRange(toRemove);

                // Add newly selected
                var toAdd = selectedIds
                    .Where(tid => !existingTeacherIds.Contains(tid))
                    .Select(tid => new TeachersCourse
                    {
                        CourseId = course.Idcourse,
                        TeacherId = tid
                    })
                    .ToList();
                _context.TeachersCourses.AddRange(toAdd);

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Kolegij {course.CourseName} uspješno uređen.";
                return RedirectToAction(nameof(Index));
            }

            // Repopulate ViewData["Teachers"] on validation error
            var teacherEntities = await _context.Teachers.ToListAsync();
            var selectedIdsOnError = SelectedTeacherIds ?? new List<string>();
            var teachersList = teacherEntities
                .Select(t => new SelectListItem
                {
                    Value = t.Idteacher.ToString(),
                    Text = $"{t.Ime} {t.Prezime}",
                    Selected = selectedIdsOnError.Contains(t.Idteacher)
                })
                .ToList();

            ViewData["Teachers"] = teachersList;

            return View(model);
        }

        // GET: Courses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Idcourse == id);

            if (course == null) return NotFound();

            return View(course);
        }

        // POST: Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Kolegij {course.CourseName} uspješno izbrisan.";
            }
            return RedirectToAction(nameof(Index));
        }

        // Check if a course exists by its ID
        private bool CourseExists(int idcourse)
        {
            return _context.Courses.Any(e => e.Idcourse == idcourse);
        }
    }
}
