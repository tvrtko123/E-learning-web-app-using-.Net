using BlazorApp3.Data;
using BlazorApp3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace BlazorApp3.Controllers
{
    public class LearningOutcomeConceptsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LearningOutcomeConceptsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // View Concepts assigned to a Learning Outcome
        public async Task<IActionResult> Index(string sourceController, int learningOutcomeId, int moduleId, int courseId)
        {
            ViewBag.LearningOutcomeId = learningOutcomeId;
            ViewBag.ModuleId = moduleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            var learningOutcome = await _context.LMLearningOutcomes
                .Include(lo => lo.ConceptsLMLearningOutcomes)
                .ThenInclude(clo => clo.LearningModuleConcept)
                .FirstOrDefaultAsync(lo => lo.IdlmLearningOutcomes == learningOutcomeId);

            if (learningOutcome == null)
            {
                return NotFound($"Learning Outcome with ID {learningOutcomeId} not found.");
            }

            ViewData["LearningOutcomeName"] = learningOutcome.LearningOutcome;

            return View(learningOutcome.ConceptsLMLearningOutcomes.ToList());
        }

        // Assign Concept to Learning Outcome
        [HttpGet]
        public IActionResult Create(string sourceController, int learningOutcomeId, int moduleId, int courseId)
        {
            ViewBag.LearningOutcomeId = learningOutcomeId;
            ViewBag.ModuleId = moduleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            // Get available concepts for this module, excluding those already assigned to the learning outcome
            var assignedConceptIds = _context.ConceptsLMLearningOutcomes
                .Where(c => c.LmLearningOutcomeId == learningOutcomeId)
                .Select(c => c.LmConceptId)
                .ToList();

            var availableConcepts = _context.LearningModuleConcepts
                .Where(c => c.Lmid == moduleId)
                .Where(c => !_context.ConceptsLMLearningOutcomes
                    .Any(cl => cl.LmConceptId == c.IdlearningModuleConcepts && cl.LmLearningOutcomeId == learningOutcomeId))
                .ToList();


            ViewBag.AvailableConcepts = availableConcepts;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string sourceController, int learningOutcomeId, int moduleId, int courseId, int selectedConceptId, string ponderLo)
        {
            ModelState["ponderLo"]?.Errors.Clear();
            ModelState["selectedConceptId"]?.Errors.Clear();
            var learningOutcome = await _context.LMLearningOutcomes
                .FirstOrDefaultAsync(lo => lo.IdlmLearningOutcomes == learningOutcomeId);

            if (learningOutcome == null)
            {
                return NotFound($"Learning Outcome with ID {learningOutcomeId} not found.");
            }

            var selectedConcept = await _context.LearningModuleConcepts
                .FirstOrDefaultAsync(c => c.IdlearningModuleConcepts == selectedConceptId);

            if (selectedConcept == null)
            {
                ModelState.AddModelError("selectedConceptId", "Morate odabrati koncept.");
            }

            decimal parsedPonderLo ;
            // Parse PonderLo value
            if (!decimal.TryParse(ponderLo, NumberStyles.Number, CultureInfo.InvariantCulture, out parsedPonderLo))
            {
                ModelState.AddModelError("ponderLo", "Ponder je obavezan.");
            }
            else
            {
                // Ensure it fits within decimal(5,2)
                if (parsedPonderLo >= 100000 || CountDecimalPlaces(parsedPonderLo) > 2)
                {
                    ModelState.AddModelError("ponderLo", "Ponder može imati najviše 5 znamenki ukupno i najviše 2 decimalna mjesta.");
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.LearningOutcomeId = learningOutcomeId;
                ViewBag.ModuleId = moduleId;
                ViewBag.CourseId = courseId;
                ViewBag.SourceController = sourceController;

                var availableConcepts = await _context.LearningModuleConcepts
                    .Where(c => c.Lmid == moduleId)
                    .Where(c => !_context.ConceptsLMLearningOutcomes
                        .Any(cl => cl.LmConceptId == c.IdlearningModuleConcepts && cl.LmLearningOutcomeId == learningOutcomeId))
                    .ToListAsync();

                ViewBag.AvailableConcepts = availableConcepts;

                return View();
            }

            var conceptAssignment = new ConceptsLMLearningOutcome
            {
                LmLearningOutcomeId = learningOutcomeId,
                LmConceptId = selectedConceptId,
                PonderLo = parsedPonderLo
            };

            _context.ConceptsLMLearningOutcomes.Add(conceptAssignment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Koncept uspješno dodan";
            return RedirectToAction("Index", new { learningOutcomeId, moduleId, courseId, sourceController });
        }

        // Edit Concept assigned to Learning Outcome
        [HttpGet]
        public async Task<IActionResult> Edit(string sourceController, int id, int learningOutcomeId, int moduleId, int courseId)
        {
            var assignment = await _context.ConceptsLMLearningOutcomes
                .FirstOrDefaultAsync(c => c.IdconceptsLMLearningOutcomes == id);

            if (assignment == null)
            {
                return NotFound("Assignment not found.");
            }

            ViewBag.LearningOutcomeId = learningOutcomeId;
            ViewBag.ModuleId = moduleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View(assignment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string sourceController, int id, int learningOutcomeId, int moduleId, int courseId, decimal ponderLo)
        {
            var assignment = await _context.ConceptsLMLearningOutcomes
                .FirstOrDefaultAsync(c => c.IdconceptsLMLearningOutcomes == id);

            if (assignment == null)
            {
                return NotFound("Assignment not found.");
            }

            assignment.PonderLo = ponderLo;

            _context.ConceptsLMLearningOutcomes.Update(assignment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Koncept uspješno uređen";
            return RedirectToAction("Index", new { learningOutcomeId, moduleId, courseId, sourceController });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(string sourceController, int id, int learningOutcomeId, int moduleId, int courseId)
        {
            var assignment = await _context.ConceptsLMLearningOutcomes
                .Include(c => c.LearningModuleConcept)
                .FirstOrDefaultAsync(c => c.IdconceptsLMLearningOutcomes == id);

            if (assignment == null)
            {
                return NotFound("Assignment not found.");
            }

            ViewBag.LearningOutcomeId = learningOutcomeId;
            ViewBag.ModuleId = moduleId;
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View(assignment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string sourceController, int id, int learningOutcomeId, int moduleId, int courseId)
        {
            var assignment = await _context.ConceptsLMLearningOutcomes
                .FirstOrDefaultAsync(c => c.IdconceptsLMLearningOutcomes == id);

            if (assignment == null)
            {
                return NotFound("Assignment not found.");
            }

            _context.ConceptsLMLearningOutcomes.Remove(assignment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Koncept uspješno uklonjen";
            return RedirectToAction("Index", new { learningOutcomeId, moduleId, courseId, sourceController });
        }

        private int CountDecimalPlaces(decimal number)
        {
            number = Math.Abs(number); // Ignore negative sign
            int[] bits = decimal.GetBits(number);
            return (bits[3] >> 16) & 0xFF;
        }
    }
}
