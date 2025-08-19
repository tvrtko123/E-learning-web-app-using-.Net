using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlazorApp3.Data;
using BlazorApp3.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace BlazorApp3.Controllers
{
    [ServiceFilter(typeof(CheckEnrollmentFilter))]
    public class StudentLearningModulesActivitiesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentLearningModulesActivitiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int courseId, int learningModuleId)
        {
            var learningModule = await _context.LearningModules
                .Include(lm => lm.LmoduleActivities)
                    .ThenInclude(lma => lma.Activity)
                .Include(lm => lm.LmoduleActivities)
                    .ThenInclude(lma => lma.Activity.ActivityType)
                .Include(lm => lm.LmoduleActivities)
                    .ThenInclude(lma => lma.Activity.LearningEnvironment)
                .Include(lm => lm.CourseLmodules)
                    .ThenInclude(cl => cl.Course)
                .FirstOrDefaultAsync(lm => lm.IdlearningModule == learningModuleId);

            if (learningModule == null)
            {
                return NotFound();
            }

            ViewBag.LearningModuleName = learningModule.Name;
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.CourseId = courseId;

            // ✅ Filter activities: Only show those where ActivityType.Name == "STEM provjera"

            var viewModel = new LearningModuleActivitiesViewModel
            {
                LearningModuleId = learningModuleId,
                LearningModuleName = learningModule.Name,
                LearningModuleDescription = learningModule.Description,
                CourseId = courseId,
                Activities = learningModule.LmoduleActivities // ✅ Pass the filtered list
            };

            return View(viewModel);
        }
        public async Task<IActionResult> Details(int id, int courseId, int learningModuleId)
        {
            var activity = await _context.LmoduleActivities
                .Include(a => a.Activity)
                    .ThenInclude(a => a.ActivityType)
                .Include(a => a.Activity)
                    .ThenInclude(a => a.LearningEnvironment)
                .FirstOrDefaultAsync(a => a.IdlmoduleActivity == id);

            if (activity == null)
                return NotFound();

            ViewBag.CourseId = courseId;
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.SourceController = "StudentLearningModulesActivities";

            return View(activity);
        }
    }
}
