using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlazorApp3.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using BlazorApp3.Services;
using BlazorApp3.ViewModels;

namespace BlazorApp3.Controllers
{
    [ServiceFilter(typeof(CheckEnrollmentFilter))]
    public class StudentLearningModulesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserService _userService;

        public StudentLearningModulesController(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor, IUserService userService)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userService = userService;
        }

        [HttpGet("StudentLearningModules/{courseId}")]
        public async Task<IActionResult> Index(int courseId, string searchString = "", int page = 1, int pageSize = 10)
        {
            var studentId = _userService.GetDecryptedUserId();

            if (string.IsNullOrEmpty(studentId))
            {
                return View("Error", "User not authenticated.");
            }

            // Ensure the student is enrolled in the course
            var isEnrolled = await _context.StudentCourses
                .AnyAsync(sc => sc.StudentId == studentId && sc.CourseId == courseId);

            if (!isEnrolled)
            {
                return Forbid();
            }

            // Fetch the course and its learning modules
            var course = await _context.Courses
                .Include(c => c.CourseLmodules)
                .ThenInclude(clm => clm.LearningModule)
                .FirstOrDefaultAsync(c => c.Idcourse == courseId);

            if (course == null)
            {
                return NotFound($"Course with ID {courseId} not found.");
            }

            var learningModulesQuery = _context.LearningModules
                .Include(m => m.CourseLmodules)
                .Where(m => m.CourseLmodules.Any(clm => clm.CourseId == courseId && clm.ActiveLink));

            if (!string.IsNullOrEmpty(searchString))
            {
                learningModulesQuery = learningModulesQuery.Where(lm => lm.Name.Contains(searchString));
            }

            var totalCount = await learningModulesQuery.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            page = Math.Max(1, Math.Min(totalPages, page));

            var learningModules = await learningModulesQuery
                .OrderBy(m => m.CourseLmodules
                    .FirstOrDefault(clm => clm.CourseId == courseId)!.Rank)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CourseId = courseId;
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchString = searchString;
            ViewData["CourseName"] = course.CourseName;

            return View(learningModules);
        }

        public async Task<IActionResult> Overview(int courseId)
        {
            var studentId = _userService.GetDecryptedUserId();
            if (string.IsNullOrEmpty(studentId))
                return Forbid();

            var isEnrolled = await _context.StudentCourses
                .AnyAsync(sc => sc.StudentId == studentId && sc.CourseId == courseId);

            if (!isEnrolled)
                return Forbid();

            var course = await _context.Courses
                .Include(c => c.CourseLmodules)
                    .ThenInclude(clm => clm.LearningModule)
                .FirstOrDefaultAsync(c => c.Idcourse == courseId);

            if (course == null)
                return NotFound();

            // Get learning modules for the course
            var moduleIds = course.CourseLmodules.Select(clm => clm.LearningModuleId).ToList();

            var modules = await _context.LearningModules
                .Where(lm => moduleIds.Contains(lm.IdlearningModule))
                .Include(lm => lm.LearningModuleConcepts)
                .Include(lm => lm.LmoduleActivities)
                    .ThenInclude(lma => lma.Activity)
                .ThenInclude(a => a.ActivityType)
                .ToListAsync();

            var vm = new LearningModuleOverviewViewModel
            {
                CourseId = courseId,
                CourseName = course.CourseName,
                LearningModules = modules.Select(lm => new LearningModuleDetailsViewModel
                {
                    Id = lm.IdlearningModule,
                    Name = lm.Name,
                    Description = lm.Description,
                    Concepts = lm.LearningModuleConcepts.ToList(),
                    Activities = lm.LmoduleActivities.Select(lma => lma.Activity).ToList()
                }).ToList()
            };

            return View("Overview", vm);
        }
    }
}