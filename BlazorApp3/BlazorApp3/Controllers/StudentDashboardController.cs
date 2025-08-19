using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlazorApp3.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using BlazorApp3.Services;

namespace BlazorApp3.Controllers
{
    [ServiceFilter(typeof(RequireStudentRoleFilter))]
    public class StudentDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserService _userService;

        public StudentDashboardController(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor, IUserService userService)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userService = userService;
        }

        public async Task<IActionResult> Index(string searchString, int page = 1, int pageSize = 10, string sortOrder = "name_asc")
        {
            var studentId = _userService.GetDecryptedUserId();

            if (string.IsNullOrEmpty(studentId))
            {
                return View("Error", "User not authenticated.");
            }

            // Fetch only courses where the student is enrolled
            var query = _context.Courses
                .Where(c => c.StudentCourses.Any(sc => sc.StudentId == studentId))
                .Include(c => c.StudentCourses)
                .ThenInclude(sc => sc.Student)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(c => c.CourseName.Contains(searchString));
            }

            // Sorting logic
            query = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(c => c.CourseName),
                _ => query.OrderBy(c => c.CourseName),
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

        public async Task<IActionResult> Details(int id)
        {
            var studentId = _userService.GetDecryptedUserId();

            if (string.IsNullOrEmpty(studentId))
            {
                return View("Error", "User not authenticated.");
            }

            var course = await _context.Courses
                .Where(c => c.Idcourse == id && c.StudentCourses.Any(sc => sc.StudentId == studentId))
                .Include(c => c.TeachersCourses)
                    .ThenInclude(tc => tc.Teacher)
                .Include(c => c.CourseLmodules)
                    .ThenInclude(cl => cl.LearningModule)
                .FirstOrDefaultAsync();

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }
    }
}
