using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BlazorApp3.Data;
using BlazorApp3.Models;
using BlazorApp3.ViewModels;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace BlazorApp3.Controllers
{
    [ServiceFilter(typeof(CheckAuthorizationFilter))]
    public class LearningModulesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LearningModulesController(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IActionResult> ViewModules(string sourceController, int id, string searchString = "", int page = 1, int pageSize = 10)
        {
            ViewBag.CourseId = id;

            // Find the course
            var course = await _context.Courses
                .Include(c => c.CourseLmodules)
                .ThenInclude(clm => clm.LearningModule)
                .FirstOrDefaultAsync(c => c.Idcourse == id);

            if (course == null)
            {
                return NotFound($"Course with ID {id} not found.");
            }

            // Get the learning modules for the course
            var learningModulesQuery = _context.LearningModules
            .Include(m => m.CourseLmodules)
            .Where(m => m.CourseLmodules.Any(clm => clm.CourseId == id));

            // Apply search filter if necessary
            if (!string.IsNullOrEmpty(searchString))
            {
                learningModulesQuery = learningModulesQuery.Where(lm =>
                    lm.Name.Contains(searchString));
            }

            // Pagination logic
            var totalCount = await learningModulesQuery.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            page = Math.Max(1, Math.Min(totalPages, page));

            var learningModulesForPage = await learningModulesQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Pass data to the view
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchString = searchString;
            ViewBag.CourseId = id;
            ViewData["CourseName"] = course.CourseName;
            ViewBag.SourceController = sourceController;

            return View(learningModulesForPage);
        }

        [HttpGet]
        public IActionResult CreateForCourse(string sourceController, int courseId)
        {
            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateForCourse(string sourceController, LearningModuleCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Create a new LearningModule
                var learningModule = new LearningModule
                {
                    Name = model.Name,
                    Description = model.Description,
                    LearningOutcomes = model.LearningOutcomes,
                    ShemaLm = model.ShemaLm
                };

                _context.LearningModules.Add(learningModule);
                await _context.SaveChangesAsync(); // Save to get ID

                // Link the new learning module to the course
                var courseModuleLink = new CourseLmodule
                {
                    CourseId = model.CourseId,
                    LearningModuleId = learningModule.IdlearningModule,
                    Rank = model.Rank,
                    ActiveLink = model.ActiveLink
                };

                _context.CourseLmodules.Add(courseModuleLink);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Learning module created and associated successfully!";
                return RedirectToAction("ViewModules", new { id = model.CourseId, sourceController });
            }

            ViewBag.CourseId = model.CourseId;
            ViewBag.SourceController = sourceController;

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string sourceController, int courseId, int id)
        {
            var learningModule = await _context.LearningModules
                .Include(lm => lm.CourseLmodules)
                .FirstOrDefaultAsync(lm => lm.IdlearningModule == id);

            if (learningModule == null)
            {
                return NotFound();
            }

            var courseModuleLink = await _context.CourseLmodules
                .FirstOrDefaultAsync(clm => clm.CourseId == courseId && clm.LearningModuleId == id);

            var viewModel = new LearningModuleEditViewModel
            {
                IdlearningModule = learningModule.IdlearningModule,
                Name = learningModule.Name,
                Description = learningModule.Description,
                LearningOutcomes = learningModule.LearningOutcomes,
                ShemaLm = learningModule.ShemaLm,
                CourseId = courseId,
                SourceController = sourceController,
                Rank = courseModuleLink?.Rank ?? 1,
                ActiveLink = courseModuleLink?.ActiveLink ?? true
            };

            ViewBag.SourceController = sourceController;

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(LearningModuleEditViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.SourceController = viewModel.SourceController;
                return View(viewModel);
            }

            var learningModule = await _context.LearningModules
                .FirstOrDefaultAsync(lm => lm.IdlearningModule == viewModel.IdlearningModule);

            if (learningModule == null)
            {
                return NotFound();
            }

            learningModule.Name = viewModel.Name;
            learningModule.Description = viewModel.Description;
            learningModule.LearningOutcomes = viewModel.LearningOutcomes;
            learningModule.ShemaLm = viewModel.ShemaLm;

            var courseModuleLink = await _context.CourseLmodules
                .FirstOrDefaultAsync(clm => clm.CourseId == viewModel.CourseId && clm.LearningModuleId == viewModel.IdlearningModule);

            if (courseModuleLink != null)
            {
                courseModuleLink.Rank = viewModel.Rank;
                courseModuleLink.ActiveLink = viewModel.ActiveLink;
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Learning module updated successfully!";
            return RedirectToAction("ViewModules", new { id = viewModel.CourseId, sourceController = viewModel.SourceController });
        }

        [HttpGet]
        public async Task<IActionResult> Details(string sourceController, int courseId, int id)
        {
            var learningModule = await _context.LearningModules
                .Include(lm => lm.CourseLmodules)
                .ThenInclude(clm => clm.Course)
                .FirstOrDefaultAsync(lm => lm.IdlearningModule == id);

            if (learningModule == null)
            {
                return NotFound("Modul učenja nije pronađen.");
            }

            var courseModuleLink = learningModule.CourseLmodules
                .FirstOrDefault(clm => clm.CourseId == courseId);

            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;
            ViewBag.Rank = courseModuleLink?.Rank ?? 1;
            ViewBag.ActiveLink = courseModuleLink?.ActiveLink ?? true;
            ViewBag.CourseName = courseModuleLink?.Course?.CourseName ?? "";

            return View(learningModule);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(string sourceController, int courseId, int id)
        {
            var learningModule = await _context.LearningModules
                .FirstOrDefaultAsync(m => m.IdlearningModule == id);

            if (learningModule == null)
            {
                return NotFound();
            }

            ViewBag.CourseId = courseId;
            ViewBag.SourceController = sourceController;

            return View(learningModule);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string sourceController, int courseId, int id)
        {
            var learningModule = await _context.LearningModules.FindAsync(id);
            if (learningModule != null)
            {
                // Remove association first
                var courseModuleLink = await _context.CourseLmodules
                    .FirstOrDefaultAsync(cm => cm.LearningModuleId == id && cm.CourseId == courseId);

                if (courseModuleLink != null)
                {
                    _context.CourseLmodules.Remove(courseModuleLink);
                }

                // Delete the learning module
                _context.LearningModules.Remove(learningModule);
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "Modul učenja uspješno izbrisan.";
            return RedirectToAction("ViewModules", new { id = courseId, sourceController });
        }

    }
}