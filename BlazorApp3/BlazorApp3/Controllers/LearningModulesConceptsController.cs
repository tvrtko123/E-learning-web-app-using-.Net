using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlazorApp3.Models;
using BlazorApp3.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BlazorApp3.Controllers
{
    public class LearningModulesConceptsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LearningModulesConceptsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: LearningConcepts/Index
        public async Task<IActionResult> Index(string sourceController, int moduleId, int courseId)
        {
            var concepts = await _context.LearningModuleConcepts
                .Where(c => c.Lmid == moduleId)
                .ToListAsync();

            ViewBag.ModuleId = moduleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View(concepts);
        }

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
        public async Task<IActionResult> Create(string sourceController, int moduleId, int courseId, LearningModuleConcept concept, IFormFile file)
        {
            if (moduleId == 0 || courseId == 0)
            {
                return BadRequest("Invalid data.");
            }

            ModelState.Remove("LearningModule");

            if (!ModelState.IsValid)
            {
                ViewBag.ModuleId = moduleId;
                ViewBag.CourseId = courseId;
                ViewBag.SourceController = sourceController;
                return View(concept);
            }

            if (file != null && file.Length > 0)
            {
                var filePath = Path.Combine("wwwroot/uploads", file.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                concept.FileName = file.FileName;
            }

            concept.Lmid = moduleId;
            _context.LearningModuleConcepts.Add(concept);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Learning Module Concept created successfully!";
            return RedirectToAction("Index", new { moduleId, courseId, sourceController });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string sourceController, int id, int moduleId, int courseId)
        {
            var concept = await _context.LearningModuleConcepts.FindAsync(id);
            if (concept == null)
            {
                return NotFound();
            }

            // Trim ConceptName to remove unwanted spaces
            concept.ConceptName = concept.ConceptName?.Trim();

            ViewBag.ModuleId = moduleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View(concept);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string sourceController, int moduleId, int courseId, LearningModuleConcept concept, IFormFile file)
        {
            ModelState.Remove("LearningModule");
            ModelState.Remove("File"); // Also remove validation for the file if keeping the old one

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

                return View(concept);
            }

            var existingConcept = await _context.LearningModuleConcepts.FindAsync(concept.IdlearningModuleConcepts);
            if (existingConcept == null)
            {
                return NotFound();
            }

            existingConcept.ConceptName = concept.ConceptName.Trim(); // Fix spaces

            if (file != null && file.Length > 0)
            {
                // Generate unique filename
                var fileName = Path.GetFileName(file.FileName);
                var filePath = Path.Combine("wwwroot/uploads", fileName);

                // Save the file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                existingConcept.FileName = fileName; // Update only if a new file is uploaded
            }

            _context.LearningModuleConcepts.Update(existingConcept);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { moduleId, courseId, sourceController });
        }

        // GET: LearningConcepts/Delete/5
        public async Task<IActionResult> Delete(string sourceController, int id, int moduleId, int courseId)
        {
            var concept = await _context.LearningModuleConcepts.FindAsync(id);
            if (concept == null)
            {
                return NotFound();
            }

            ViewBag.ModuleId = moduleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View(concept);
        }

        // POST: LearningConcepts/DeleteConfirmed/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string sourceController, int id, int moduleId, int courseId)
        {
            var concept = await _context.LearningModuleConcepts.FindAsync(id);
            if (concept == null)
            {
                return NotFound();
            }

            _context.LearningModuleConcepts.Remove(concept);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Concept deleted successfully!";
            return RedirectToAction(nameof(Index), new { moduleId, courseId, sourceController });
        }
    }
}
