using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BlazorApp3.Data;
using BlazorApp3.Models;
using BlazorApp3.ViewModels;
using BlazorApp3.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.Cors;
using Microsoft.AspNetCore.Identity;

namespace BlazorApp3.Controllers
{
    [ServiceFilter(typeof(CheckAuthorizationFilter))]

    public class StudentCoursesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public StudentCoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // AddExistingStudent logic
        public async Task<IActionResult> AddExistingStudent(string sourceController, int id, string searchString = "", int page = 1, int pageSize = 10)
        {
            ViewData["CourseId"] = id; // Pass the CourseId to the view

            // Get all students
            var students = await _context.Students.ToListAsync();

            // Get all students already enrolled in the course
            var enrolledStudentIds = await _context.StudentCourses
                .Where(sc => sc.CourseId == id)
                .Select(sc => sc.StudentId)
                .ToListAsync();

            // Filter out the students who are already enrolled in the course
            var studentsNotEnrolled = students.Where(s => !enrolledStudentIds.Contains(s.Idstudent)).AsQueryable();

            // Apply search filter if necessary (same filtering logic as EnrolledStudents)
            if (!string.IsNullOrEmpty(searchString))
            {
                // Case insensitive search
                studentsNotEnrolled = studentsNotEnrolled.Where(s =>
                    s.Idstudent.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    s.Ime.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    s.Prezime.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }

            // Calculate total count of students and total pages
            var totalCount = studentsNotEnrolled.Count();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            // Ensure page is within valid range
            page = Math.Max(1, Math.Min(totalPages, page));

            // Fetch students for the current page
            var studentsForPage = studentsNotEnrolled
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Pass pagination and search info to the view
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchString = searchString;
            ViewBag.CourseId = id;
            ViewBag.SourceController = sourceController;

            return View(studentsForPage);
        }

        public IActionResult CreateStudentForCourse(string sourceController, int courseId)
        {
            ViewBag.Sexes = new SelectList(_context.Sexes, "Idsex", "Spol");
            ViewBag.StudyProgrammes = new SelectList(_context.StudyProgrammes, "IdstudyProgramme", "StudijskiProgram");
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View();
        }

        // POST: Courses/CreateAndEnrollStudent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStudentForCourse(string sourceController, StudentCreateViewModel model, int courseId)
        {
            if (!ModelState.IsValid)
            {
                // Repopulate dropdowns in case of validation errors
                ViewBag.Sexes = new SelectList(_context.Sexes, "Idsex", "Spol", model.SexId);
                ViewBag.StudyProgrammes = new SelectList(_context.StudyProgrammes, "IdstudyProgramme", "StudijskiProgram", model.StudyProgrammeId);
                ViewBag.CourseId = courseId;
                ViewBag.SourceController = sourceController;

                return View("CreateStudentForCourse", model);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var passwordHasher = new PasswordHasher<User>();
                // Create the User entity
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

                // Create the Student entity
                var student = new Student
                {
                    Idstudent = model.Iduser, // Map to User ID
                    Ime = model.Ime,
                    Prezime = model.Prezime,
                    SexId = model.SexId,
                    StudyProgrammeId = model.StudyProgrammeId
                };
                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                // Add UserInRole entry for "Student" role
                var studentRole = await _context.UserRoles.FirstOrDefaultAsync(r => r.Name == "Student");
                if (studentRole == null)
                {
                    throw new Exception("Student role not found in the database.");
                }

                var userInRole = new UserInRole
                {
                    UserId = user.Iduser,
                    RoleId = studentRole.Idrole,
                    Created = DateTime.Now
                };
                _context.UserInRoles.Add(userInRole);
                await _context.SaveChangesAsync();

                // Enroll the student in the course
                var enrollment = new StudentCourse
                {
                    StudentId = student.Idstudent,
                    CourseId = courseId
                };
                _context.StudentCourses.Add(enrollment);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                if (model.SexId == 1)
                {
                    TempData["SuccessMessage"] = $"Novi student {student.Ime} {student.Prezime} uspješno dodan i upisan u kolegij.";
                }
                else
                {
                    TempData["SuccessMessage"] = $"Nova studentica {student.Ime} {student.Prezime} uspješno dodana i upisana u kolegij.";
                }
                return RedirectToAction("EnrolledStudents", new { id = courseId, sourceController = sourceController });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", $"Error creating and enrolling student: {ex.Message}");
            }

            // Repopulate dropdowns on error
            ViewBag.Sexes = new SelectList(_context.Sexes, "Idsex", "Spol", model.SexId);
            ViewBag.StudyProgrammes = new SelectList(_context.StudyProgrammes, "IdstudyProgramme", "StudijskiProgram", model.StudyProgrammeId);
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View("CreateStudentForCourse", model);
        }

        // Enrolls a student in a course
        [HttpPost]
        public async Task<IActionResult> EnrollStudent(string sourceController, [FromForm] int courseId, [FromForm] string studentId, string searchString)
        {
            Console.WriteLine($"EnrollStudent - Received Course ID: {courseId}, Student ID: {studentId}");

            if (courseId <= 0)
            {
                return NotFound("Course ID is invalid.");
            }

            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
            {
                return NotFound($"Course with ID {courseId} not found.");
            }

            var student = await _context.Students.Include(s => s.Sex).FirstOrDefaultAsync(s => s.Idstudent == studentId);
            if (student == null)
            {
                return NotFound($"Student with ID {studentId} not found.");
            }

            bool isAlreadyEnrolled = await _context.StudentCourses
                .AnyAsync(sc => sc.StudentId == studentId && sc.CourseId == courseId);

            if (isAlreadyEnrolled)
            {
                return BadRequest("Student is already enrolled in this course.");
            }

            _context.StudentCourses.Add(new StudentCourse
            {
                StudentId = studentId,
                CourseId = courseId
            });

            await _context.SaveChangesAsync();

            // Determine sex-based success message
            string sexBasedMessage = student.Sex?.Spol switch
            {
                "Muško" => $"Student {student.Ime} {student.Prezime} je uspješno upisan u kolegij.",
                "Žensko" => $"Studentica {student.Ime} {student.Prezime} je uspješno upisana u kolegij.",
                _ => $"Student/ica {student.Ime} {student.Prezime} je uspješno upisan/a u kolegij." // Default for unknown or other sexes
            };

            TempData["SuccessMessage"] = sexBasedMessage;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            // Redirect back to the AddExistingStudent view with the same search string and courseId
            return RedirectToAction("AddExistingStudent", new { id = courseId, searchString, sourceController });
        }

        [HttpPost]
        public async Task<IActionResult> UnenrollStudent(string sourceController, int courseId, string studentId)
        {
            if (string.IsNullOrEmpty(studentId))
            {
                return NotFound("Student ID is missing.");
            }

            var enrollment = await _context.StudentCourses
                .FirstOrDefaultAsync(sc => sc.CourseId == courseId && sc.StudentId == studentId);

            if (enrollment == null)
            {
                return NotFound("Enrollment record not found.");
            }

            _context.StudentCourses.Remove(enrollment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Student s ID {studentId} je uspješno uklonjen.";
            return RedirectToAction("EnrolledStudents", new { id = courseId, sourceController });
        }

        public async Task<IActionResult> ConfirmUnenroll(string sourceController, int courseId, string studentId)
        {
            if (string.IsNullOrEmpty(studentId))
            {
                return NotFound("Student ID is missing.");
            }

            var student = await _context.Students.FindAsync(studentId);
            if (student == null)
            {
                return NotFound($"Student with ID {studentId} not found.");
            }

            ViewData["CourseId"] = courseId;
            ViewBag.SourceController = sourceController;

            return View(student);
        }

        // Displays enrolled students for a course
        public async Task<IActionResult> EnrolledStudents(string sourceController, int id, string searchString = "", int page = 1, int pageSize = 10, string sortOrder = "id_asc")
        {
            // Fetch the course along with its student enrollments and their details (student's name, surname, etc.)
            var course = await _context.Courses.Include(c => c.StudentCourses)
                                                .ThenInclude(sc => sc.Student) // Ensure the Student is included
                                                .FirstOrDefaultAsync(c => c.Idcourse == id);

            if (course == null)
            {
                return NotFound($"Course with ID {id} not found.");
            }

            // Apply search filter if necessary
            var enrolledStudentsQuery = _context.Students.AsQueryable();

            // Join with StudentCourses table and filter by the course ID
            enrolledStudentsQuery = enrolledStudentsQuery.Where(s => s.StudentCourses.Any(sc => sc.CourseId == id));

            // Apply search filter to the query
            if (!string.IsNullOrEmpty(searchString))
            {
                enrolledStudentsQuery = enrolledStudentsQuery.Where(s =>
                    s.Ime.Contains(searchString) ||
                    s.Prezime.Contains(searchString) ||
                    s.Idstudent.Contains(searchString));
            }

            enrolledStudentsQuery = sortOrder switch
            {
                "id_asc" => enrolledStudentsQuery.OrderBy(s => s.Idstudent),
                "id_desc" => enrolledStudentsQuery.OrderByDescending(s => s.Idstudent),
                "name_asc" => enrolledStudentsQuery.OrderBy(s => s.Prezime),
                "name_desc" => enrolledStudentsQuery.OrderByDescending(s => s.Prezime),
                _ => enrolledStudentsQuery.OrderBy(s => s.Idstudent),
            };

            // Calculate total count of students and total pages
            var totalCount = await enrolledStudentsQuery.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            // Ensure page is within valid range
            page = Math.Max(1, Math.Min(totalPages, page));

            // Fetch students for the current page, including their details (first name, surname, etc.)
            var studentsForPage = await enrolledStudentsQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(s => s.StudentCourses) // Ensure StudentCourses are loaded
                .ThenInclude(sc => sc.Course) // Optionally include the Course for reference
                .ToListAsync();

            // Pass pagination and course info to the view
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchString = searchString;
            ViewBag.CourseId = id;
            ViewBag.SourceController = sourceController;
            ViewBag.CurrentSortOrder = sortOrder;
            ViewData["CourseName"] = course.CourseName;

            // Return the list of students to the view
            return View(studentsForPage);
        }
    }
}
