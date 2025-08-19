using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlazorApp3.Data;
using BlazorApp3.Models;
using System.Reflection;

namespace BlazorApp3.Controllers
{
    public class LearningOutcomesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LearningOutcomesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // View Learning Outcomes for a Module
        public async Task<IActionResult> Index(string sourceController, int moduleId, int courseId)
        {
            ViewBag.ModuleId = moduleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            var learningModule = await _context.LearningModules
                .Include(lm => lm.LMLearningOutcomes)
                .FirstOrDefaultAsync(lm => lm.IdlearningModule == moduleId);

            if (learningModule == null)
            {
                return NotFound($"Learning Module with ID {moduleId} not found.");
            }

            ViewData["ModuleName"] = learningModule.Name;

            return View(learningModule.LMLearningOutcomes.ToList());
        }

        // Add Learning Outcome
        [HttpGet]
        public IActionResult Create(string sourceController, int moduleId, int courseId)
        {
            ViewBag.ModuleId = moduleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string sourceController, int moduleId, int courseId, LMLearningOutcome lmLearningOutcome)
        {
            Console.WriteLine($"moduleId: {moduleId}");
            Console.WriteLine($"courseId: {courseId}");
            Console.WriteLine($"LearningOutcome: {lmLearningOutcome.LearningOutcome}");
            Console.WriteLine($"RankLO: {lmLearningOutcome.RankLO}");

            if (moduleId == 0 || courseId == 0)
            {
                return BadRequest("Invalid module or course ID.");
            }

            // Remove the LearningModule field from validation
            ModelState.Remove("LearningModule");

            if (!ModelState.IsValid)
            {
                foreach (var state in ModelState)
                {
                    foreach (var error in state.Value.Errors)
                    {
                        Console.WriteLine($"Key: {state.Key}, Error: {error.ErrorMessage}");
                    }
                }
                ViewBag.ModuleId = moduleId;
                ViewBag.CourseId = courseId;
                ViewBag.SourceController = sourceController;

                return View(lmLearningOutcome);
            }

            lmLearningOutcome.Lmid = moduleId;

            _context.LMLearningOutcomes.Add(lmLearningOutcome);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Ishod učenja uspješno dodan.";
            return RedirectToAction("Index", new { moduleId, courseId, sourceController });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string sourceController, int moduleId, int id, int courseId)
        {
            // Retrieve the Learning Outcome by its ID
            var learningOutcome = await _context.LMLearningOutcomes
                .Include(lo => lo.LearningModule) // Include the related LearningModule
                .FirstOrDefaultAsync(lo => lo.IdlmLearningOutcomes == id);

            if (learningOutcome == null)
            {
                return NotFound($"Ishod učenja sa ID {id} nije pronađen.");
            }

            // Pass the CourseId to the view
            ViewBag.ModuleId = moduleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View(learningOutcome);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string sourceController, int moduleId, int id, int courseId, LMLearningOutcome updatedLearningOutcome)
        {
            if (id != updatedLearningOutcome.IdlmLearningOutcomes)
            {
                return BadRequest("Learning Outcome ID mismatch.");
            }

            // Remove the navigation property validation
            ModelState.Remove("LearningModule");

            if (!ModelState.IsValid)
            {
                ViewBag.CourseId = courseId;
                ViewBag.ModuleId = moduleId;
                ViewBag.SourceController = sourceController;

                return View(updatedLearningOutcome);
            }

            try
            {
                // Update the entity in the database
                _context.Update(updatedLearningOutcome);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Ishod učenja uspješno uređen.";
                return RedirectToAction("Index", new { moduleId = updatedLearningOutcome.Lmid, courseId, sourceController });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.LMLearningOutcomes.Any(lo => lo.IdlmLearningOutcomes == id))
                {
                    return NotFound($"Learning Outcome with ID {id} not found.");
                }

                throw;
            }
        }

        // GET: Show delete confirmation page
        [HttpGet]
        public async Task<IActionResult> Delete(string sourceController, int id, int moduleId, int courseId)
        {
            var learningOutcome = await _context.LMLearningOutcomes
                .FirstOrDefaultAsync(lo => lo.IdlmLearningOutcomes == id);

            if (learningOutcome == null)
            {
                return NotFound($"Learning Outcome with ID {id} not found.");
            }

            ViewBag.ModuleId = moduleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View(learningOutcome);
        }

        // POST: Confirm deletion
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string sourceController, int id, int moduleId, int courseId)
        {
            var learningOutcome = await _context.LMLearningOutcomes.FindAsync(id);

            if (learningOutcome == null)
            {
                return NotFound($"Learning Outcome with ID {id} not found.");
            }

            _context.LMLearningOutcomes.Remove(learningOutcome);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Learning Outcome deleted successfully!";
            return RedirectToAction("Index", new { moduleId, courseId, sourceController });
        }

    }
}
