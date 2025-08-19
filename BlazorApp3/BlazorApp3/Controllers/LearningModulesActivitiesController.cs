using Microsoft.AspNetCore.Mvc;
using BlazorApp3.Models;
using Microsoft.EntityFrameworkCore;
using BlazorApp3.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using BlazorApp3.ViewModels;
using System.Reflection;

namespace BlazorApp3.Controllers
{
    [ServiceFilter(typeof(CheckAuthorizationFilter))]
    public class LearningModulesActivitiesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LearningModulesActivitiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: LearningModulesActivities/Index
        public async Task<IActionResult> Index(string sourceController, int courseId, int learningModuleId)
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
            ViewBag.CourseId = courseId; // Ensure courseId is passed to the view
            ViewBag.SourceController = sourceController;

            var viewModel = new LearningModuleActivitiesViewModel
            {
                LearningModuleId = learningModuleId,
                LearningModuleName = learningModule.Name,
                CourseId = courseId,
                Activities = learningModule.LmoduleActivities.ToList()
            };

            return View(viewModel);
        }


        // GET: LearningModulesActivities/Create
        public async Task<IActionResult> Create(string sourceController, int learningModuleId, int courseId)
        {
            var viewModel = new LmoduleActivityCreateViewModel
            {
                ActivityTypes = await _context.ActivityTypes.ToListAsync(),
                LearningEnvironments = await _context.LearningEnvironments.ToListAsync()
            };

            // Pass the LearningModuleId to the ViewData
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View(viewModel);
        }

        // POST: LearningModulesActivities/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string sourceController, LmoduleActivityCreateViewModel model, int learningModuleId, int courseId)
        {
            if (ModelState.IsValid)
            {
                var activity = new Activity
                {
                    Name = model.Name,
                    Description = model.Description,
                    ActivityTypeId = model.ActivityTypeId,
                    LearningEnvironmentId = model.LearningEnvironmentId
                };

                _context.Activities.Add(activity);
                await _context.SaveChangesAsync();

                // Create a new LmoduleActivity linked to the newly created Activity and LearningModule
                var lmoduleActivity = new LmoduleActivity
                {
                    LearningModuleId = learningModuleId,
                    ActivityId = activity.Idactivity, // Link the newly created activity
                    BeginDate = model.BeginDate,
                    EndDate = model.EndDate,
                    Points = model.Points,
                    Rank = model.Rank
                };

                _context.LmoduleActivities.Add(lmoduleActivity);
                await _context.SaveChangesAsync();
                ViewBag.LearningModuleId = learningModuleId;
                ViewBag.CourseId = courseId;
                ViewBag.SourceController = sourceController;

                return RedirectToAction(nameof(Index), new { learningModuleId, courseId, sourceController });
            }

            // If validation fails, repopulate dropdowns and return the same view
            model.ActivityTypes = await _context.ActivityTypes.ToListAsync();
            model.LearningEnvironments = await _context.LearningEnvironments.ToListAsync();
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View(model);
        }

        // GET: LearningModulesActivities/Edit
        public async Task<IActionResult> Edit(string sourceController, int id, int learningModuleId, int courseId)
        {
            // Fetch the activity to edit
            var lmoduleActivity = await _context.LmoduleActivities
                .Include(lma => lma.Activity)
                .FirstOrDefaultAsync(lma => lma.IdlmoduleActivity == id);

            if (lmoduleActivity == null)
            {
                return NotFound();
            }

            // Prepare the ViewModel with current data
            var viewModel = new LmoduleActivityEditViewModel
            {
                IdlmoduleActivity = lmoduleActivity.IdlmoduleActivity,
                Name = lmoduleActivity.Activity.Name,
                Description = lmoduleActivity.Activity.Description,
                ActivityTypeId = lmoduleActivity.Activity.ActivityTypeId,
                LearningEnvironmentId = lmoduleActivity.Activity.LearningEnvironmentId,
                BeginDate = lmoduleActivity.BeginDate,
                EndDate = lmoduleActivity.EndDate,
                Points = lmoduleActivity.Points,
                Rank = lmoduleActivity.Rank,
                ActivityTypes = await _context.ActivityTypes.ToListAsync(),
                LearningEnvironments = await _context.LearningEnvironments.ToListAsync()
            };

            // Pass IDs to ViewBag for navigation
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View(viewModel);
        }

        // POST: LearningModulesActivities/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string sourceController, LmoduleActivityEditViewModel model, int learningModuleId, int courseId)
        {
            if (ModelState.IsValid)
            {
                // Fetch the existing activity
                var lmoduleActivity = await _context.LmoduleActivities
                    .Include(lma => lma.Activity)
                    .FirstOrDefaultAsync(lma => lma.IdlmoduleActivity == model.IdlmoduleActivity);

                if (lmoduleActivity == null)
                {
                    return NotFound();
                }

                // Update the Activity
                lmoduleActivity.Activity.Name = model.Name;
                lmoduleActivity.Activity.Description = model.Description;
                lmoduleActivity.Activity.ActivityTypeId = model.ActivityTypeId;
                lmoduleActivity.Activity.LearningEnvironmentId = model.LearningEnvironmentId;

                // Update the LmoduleActivity fields
                lmoduleActivity.BeginDate = model.BeginDate;
                lmoduleActivity.EndDate = model.EndDate;
                lmoduleActivity.Points = model.Points;
                lmoduleActivity.Rank = model.Rank;

                // Save changes
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index), new { learningModuleId, courseId, sourceController });
            }

            // If validation fails, reload dropdowns and return to the form
            model.ActivityTypes = await _context.ActivityTypes.ToListAsync();
            model.LearningEnvironments = await _context.LearningEnvironments.ToListAsync();
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(string sourceController, int id, int learningModuleId, int courseId)
        {
            var lmoduleActivity = await _context.LmoduleActivities
                .Include(lma => lma.Activity)
                    .ThenInclude(a => a.ActivityType)
                .Include(lma => lma.Activity)
                    .ThenInclude(a => a.LearningEnvironment)
                .FirstOrDefaultAsync(lma => lma.IdlmoduleActivity == id);

            if (lmoduleActivity == null)
            {
                return NotFound("Aktivnost nije pronađena.");
            }

            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View(lmoduleActivity);
        }

        // GET: LearningModulesActivities/Delete/5
        public async Task<IActionResult> Delete(string sourceController, int id, int learningModuleId, int courseId)
        {
            var lmoduleActivity = await _context.LmoduleActivities
                .Include(lma => lma.Activity) // Include the associated Activity
                .ThenInclude(a => a.ActivityType) // Include the ActivityType within the Activity
                .Include(lma => lma.Activity.LearningEnvironment) // Include LearningEnvironment within Activity
                .FirstOrDefaultAsync(lma => lma.IdlmoduleActivity == id);

            if (lmoduleActivity == null)
            {
                return NotFound();
            }

            // Pass the necessary information to the view
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View(lmoduleActivity);
        }

        // POST: LearningModulesActivities/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string sourceController, int id, int learningModuleId, int courseId)
        {
            // Find the LmoduleActivity by its ID
            var lmoduleActivity = await _context.LmoduleActivities.FindAsync(id);

            if (lmoduleActivity == null)
            {
                return NotFound();
            }

            // Remove the LmoduleActivity from the database
            _context.LmoduleActivities.Remove(lmoduleActivity);

            // Remove the associated Activity if no other references exist
            var activity = await _context.Activities.FindAsync(lmoduleActivity.ActivityId);
            if (activity != null)
            {
                _context.Activities.Remove(activity);
            }

            await _context.SaveChangesAsync();

            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            // Redirect to the Index page of LearningModuleActivities
            return RedirectToAction(nameof(Index), new { learningModuleId, courseId });
        }
    }
}
