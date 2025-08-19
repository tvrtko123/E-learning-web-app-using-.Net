using BlazorApp3.Data;
using BlazorApp3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Controllers
{
    public class SubtaskConceptsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SubtaskConceptsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string sourceController, int subtaskId, int taskId, int stemTestingActivityId, int activityId, int courseId, int learningModuleId)
        {
            // Pass IDs via ViewBag for navigation
            ViewBag.CourseId = courseId;
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.ActivityId = activityId;
            ViewBag.STEMTestingActivityId = stemTestingActivityId;
            ViewBag.TaskId = taskId;
            ViewBag.SubtaskId = subtaskId;
            ViewBag.SourceController = sourceController;

            // Fetch concepts linked to the given subtask
            var concepts = await _context.SubtaskConcepts
                .Include(sc => sc.LearningModuleConcept) // Ensure EF Core is imported for Include()
                .Where(sc => sc.SubtaskID == subtaskId)
                .ToListAsync();

            return View(concepts);
        }

        [HttpGet]
        public async Task<IActionResult> Create(string sourceController, int subtaskId, int taskId, int stemTestingActivityId, int activityId, int courseId, int learningModuleId)
        {
            // Pass IDs for navigation
            ViewBag.CourseId = courseId;
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.ActivityId = activityId;
            ViewBag.STEMTestingActivityId = stemTestingActivityId;
            ViewBag.TaskId = taskId;
            ViewBag.SubtaskId = subtaskId;
            ViewBag.SourceController = sourceController;

            // Get all concepts linked to this Learning Module
            var concepts = await _context.LearningModuleConcepts
                .Where(c => c.Lmid == learningModuleId)
                .ToListAsync();

            ViewBag.Concepts = new SelectList(concepts, "IdlearningModuleConcepts", "ConceptName");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string sourceController, int subtaskId, int selectedConceptId, int taskId, int stemTestingActivityId, int activityId, int courseId, int learningModuleId)
        {
            if (selectedConceptId == 0)
            {
                ModelState.AddModelError("selectedConceptId", "Please select a valid concept.");
            }

            if (!ModelState.IsValid)
            {
                return RedirectToAction("Create", new
                {
                    subtaskId,
                    taskId,
                    stemTestingActivityId,
                    activityId,
                    courseId,
                    learningModuleId,
                    sourceController
                });
            }

            // Create new SubtaskConcept entry
            var newSubtaskConcept = new SubtaskConcept
            {
                SubtaskID = subtaskId,
                LMConceptID = selectedConceptId
            };

            _context.SubtaskConcepts.Add(newSubtaskConcept);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new
            {
                subtaskId,
                taskId,
                stemTestingActivityId,
                activityId,
                courseId,
                learningModuleId,
                sourceController
            });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string sourceController, int subtaskConceptId, int subtaskId, int taskId, int stemTestingActivityId, int activityId, int courseId, int learningModuleId)
        {
            var subtaskConcept = await _context.SubtaskConcepts.FindAsync(subtaskConceptId);

            if (subtaskConcept == null)
            {
                return NotFound("The specified Subtask-Concept relation could not be found.");
            }

            _context.SubtaskConcepts.Remove(subtaskConcept);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new
            {
                subtaskId,
                taskId,
                stemTestingActivityId,
                activityId,
                courseId,
                learningModuleId,
                sourceController
            });
        }
    }
}
