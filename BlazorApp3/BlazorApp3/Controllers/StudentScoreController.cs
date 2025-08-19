using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlazorApp3.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using BlazorApp3.ViewModels;
using Microsoft.AspNetCore.Http;
using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;

namespace BlazorApp3.Controllers
{
    public class StudentScoreController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IDataProtector _protector;

        public StudentScoreController(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor, IDataProtectionProvider dataProtectionProvider)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _protector = dataProtectionProvider.CreateProtector("UserIdProtector");
        }

        public async Task<IActionResult> Index()
        {
            var encryptedUserId = _httpContextAccessor.HttpContext?.Request.Cookies["UserId"];

            if (string.IsNullOrEmpty(encryptedUserId))
            {
                return RedirectToAction("Login", "Account");
            }

            string studentId;
            try
            {
                studentId = _protector.Unprotect(encryptedUserId);
            }
            catch
            {
                // Cookie tampered or invalid - force logout or redirect to login
                return RedirectToAction("Login", "Account");
            }

            var coursesWithScores = await _context.Courses
                .Where(c => c.StudentCourses.Any(sc => sc.StudentId == studentId))
                .Select(course => new StudentCourseScoreViewModel
                {
                    CourseId = course.Idcourse,
                    CourseName = course.CourseName,
                    TotalScore = course.CourseLmodules
                        .SelectMany(clm => clm.LearningModule.LmoduleActivities)
                        .Where(lma => lma.Activity.ActivityTypeId == 5)
                        .Select(lma => lma.Activity.STEMTestingActivity)
                        .SelectMany(stem => _context.StudentSTEMAttempts
                            .Where(attempt => attempt.STEMTestingActivityID == stem.IDSTEMTestingActivity
                                && attempt.StudentID == studentId
                                && attempt.IsSubmitted)
                            .OrderByDescending(a => a.AttemptDate)
                            .Take(1)
                            .Select(a => a.TeacherScoreOverride ?? a.Score ?? 0)
                        )
                        .Sum()
                })
                .ToListAsync();

            return View(coursesWithScores);
        }

        // Existing method updated to accept optional studentId
        public async Task<IActionResult> CourseDetails(string sourceController, int courseId, string? studentId = null, int? page = null, string? searchString = null)
        {
            if (string.IsNullOrEmpty(studentId))
            {
                // fallback to current logged-in student
                var encryptedUserId = _httpContextAccessor.HttpContext?.Request.Cookies["UserId"];

                if (string.IsNullOrEmpty(encryptedUserId))
                {
                    return RedirectToAction("Login", "Account");
                }

                try
                {
                    studentId = _protector.Unprotect(encryptedUserId);
                }
                catch
                {
                    // Cookie tampered or invalid - force logout or redirect to login
                    return RedirectToAction("Login", "Account");
                }
            }

            var course = await _context.Courses
                .Include(c => c.CourseLmodules)
                    .ThenInclude(cl => cl.LearningModule)
                        .ThenInclude(lm => lm.LmoduleActivities)
                            .ThenInclude(lma => lma.Activity)
                                .ThenInclude(a => a.STEMTestingActivity)
                .FirstOrDefaultAsync(c => c.Idcourse == courseId);

            if (course == null)
                return NotFound();

            var student = await _context.Students.FindAsync(studentId);
            if (student == null)
            {
                // Optionally you could return NotFound or Unauthorized depending on your policy
                return NotFound($"Student with ID '{studentId}' not found.");
            }

            var relevantActivities = course.CourseLmodules
                .SelectMany(cl => cl.LearningModule.LmoduleActivities, (cl, lma) => new
                {
                    LearningModule = cl.LearningModule,   // tu imaš LearningModule
                    Activity = lma.Activity,
                    STEM = lma.Activity.STEMTestingActivity
                })
                .Where(x => x.Activity.ActivityTypeId == 5 && x.STEM != null)
                .ToList();

            var first = relevantActivities.FirstOrDefault();
            if (first != null)
            {
                ViewBag.LearningModuleId = first.LearningModule.IdlearningModule;
                ViewBag.ActivityId = first.Activity.Idactivity;
                ViewBag.StemTestingActivityId = first.STEM.IDSTEMTestingActivity;
            }

            var activityScores = new List<StudentActivityScoreViewModel>();

            foreach (var item in relevantActivities)
            {
                var latestAttempt = await _context.StudentSTEMAttempts
                    .Where(a => a.StudentID == studentId && a.STEMTestingActivityID == item.STEM.IDSTEMTestingActivity && a.IsSubmitted)
                    .OrderByDescending(a => a.AttemptDate)
                    .FirstOrDefaultAsync();

                activityScores.Add(new StudentActivityScoreViewModel
                {
                    ActivityName = item.Activity.Name,
                    Score = latestAttempt?.TeacherScoreOverride ?? latestAttempt?.Score ?? 0
                });
            }

            var model = new StudentCourseDetailViewModel
            {
                CourseName = course.CourseName,
                StudentId = student.Idstudent,
                StudentIme = student.Ime,
                StudentPrezime = student.Prezime,
                Activities = activityScores
            };

            ViewBag.SourceController = sourceController;
            ViewBag.CourseId = courseId;
            ViewBag.Page = page;
            ViewBag.SearchString = searchString;
            ViewBag.StudentId = studentId;

            return View("CourseDetails", model); // reuse the existing view
        }
    }
}
