using BlazorApp3.Data;
using BlazorApp3.Models;
using BlazorApp3.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System.Linq;
using System.Threading.Tasks;

namespace BlazorApp3.Controllers
{
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TasksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Tasks/Index
        public async Task<IActionResult> Index(string sourceController, int stemTestingActivityId, int activityId, int courseId, int learningModuleId)
        {
            // Fetch tasks associated with the given STEMTestingActivity
            var tasks = await _context.TATasks
                .Include(t => t.Task)
                .Where(t => t.STEMTA_ID == stemTestingActivityId)
                .ToListAsync();

            // Pass data to the view via ViewBag for navigation
            ViewBag.STEMTestingActivityId = stemTestingActivityId;
            ViewBag.CourseId = courseId;
            ViewBag.ActivityId = activityId;
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.SourceController = sourceController;

            return View(tasks);
        }

        [HttpGet]
        public IActionResult Create(string sourceController, int stemTestingActivityId, int activityId, int courseId, int learningModuleId)
        {
            // Pass required IDs for navigation and association
            ViewBag.StemTestingActivityId = stemTestingActivityId;
            ViewBag.ActivityId = activityId;
            ViewBag.CourseId = courseId;
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.SourceController = sourceController;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string sourceController, TaskCreateViewModel model, int stemTestingActivityId, int activityId, int courseId, int learningModuleId)
        {
            if (!ModelState.IsValid)
            {
                Console.WriteLine("Model state is invalid. Errors:");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);
                }
                return View(model);
            }

            if (!_context.STEMTestingActivities.Any(s => s.IDSTEMTestingActivity == stemTestingActivityId))
            {
                ModelState.AddModelError("", "Invalid STEM Testing Activity ID.");
                Console.WriteLine($"Invalid STEMTestingActivity ID: {stemTestingActivityId}");
                return View(model);
            }

            string uniqueFileName = null;

            if (model.Image != null)
            {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(model.Image.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.Image.CopyToAsync(fileStream);
                }
            }

            var task = new Tasks
            {
                TaskName = model.TaskName,
                TaskText = model.TaskText,
                FigureName = uniqueFileName,
                ActiveTask = model.ActiveTask
            };
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            var taTask = new TATasks
            {
                STEMTA_ID = stemTestingActivityId,
                TaskID = task.IDTask,
            };
            _context.TATasks.Add(taTask);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new { stemTestingActivityId, activityId, courseId, learningModuleId, sourceController });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string sourceController, int id, int stemTestingActivityId, int activityId, int courseId, int learningModuleId)
        {
            try
            {
                var task = await _context.TATasks
                    .Include(t => t.Task) // Include the Task details
                    .FirstOrDefaultAsync(t => t.IDTATask == id && t.STEMTA_ID == stemTestingActivityId);

                if (task == null)
                {
                    return NotFound("The specified task could not be found.");
                }

                var model = new TaskEditViewModel
                {
                    IDTATask = task.IDTATask,
                    STEMTestingActivityId = stemTestingActivityId,
                    ActivityId = activityId,
                    CourseId = courseId,
                    LearningModuleId = learningModuleId,
                    SourceController = sourceController,
                    TaskName = task.Task.TaskName,
                    TaskText = task.Task.TaskText,
                    ImagePath = task.Task.FigureName,
                    ActiveTask = task.Task.ActiveTask
                };

                return View(model);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GET Edit: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TaskEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Log all validation errors for debugging
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"Error: {error.ErrorMessage}");
                }

                return View(model);
            }

            var tatask = await _context.TATasks
                .Include(t => t.Task)
                .FirstOrDefaultAsync(t => t.IDTATask == model.IDTATask);

            if (tatask == null)
            {
                return NotFound("The specified task could not be found.");
            }

            // Update Task details
            tatask.Task.TaskName = model.TaskName;
            tatask.Task.TaskText = model.TaskText;
            tatask.Task.ActiveTask = model.ActiveTask;

            if (model.Image != null) // If a new image is uploaded
            {
                // Delete the old image if it exists
                if (!string.IsNullOrEmpty(tatask.Task.FigureName))
                {
                    var oldImagePath = Path.Combine("wwwroot/images", tatask.Task.FigureName);
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                // Save the new image
                var imageFileName = $"{Guid.NewGuid()}{Path.GetExtension(model.Image.FileName)}";
                var imagePath = Path.Combine("wwwroot/images", imageFileName);

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    await model.Image.CopyToAsync(stream);
                }

                tatask.Task.FigureName = imageFileName; // Update with the new image path
            }
            else if (!string.IsNullOrEmpty(model.ImagePath)) // If no new image is uploaded, keep the existing image
            {
                tatask.Task.FigureName = model.ImagePath;
            }

            // Save changes to the database
            _context.TATasks.Update(tatask);
            await _context.SaveChangesAsync();

            // Redirect back to the list or details page
            return RedirectToAction("Index", new
            {
                stemTestingActivityId = model.STEMTestingActivityId,
                activityId = model.ActivityId,
                courseId = model.CourseId,
                learningModuleId = model.LearningModuleId,
                sourceController = model.SourceController
            });
        }

        [HttpGet]
        public async Task<IActionResult> Details(string sourceController, int id, int stemTestingActivityId, int activityId, int courseId, int learningModuleId)
        {
            var tatask = await _context.TATasks
                .Include(t => t.Task)
                .FirstOrDefaultAsync(t => t.IDTATask == id && t.STEMTA_ID == stemTestingActivityId);

            if (tatask == null)
            {
                return NotFound("Zadatak nije pronađen.");
            }

            ViewBag.SourceController = sourceController;
            ViewBag.STEMTestingActivityId = stemTestingActivityId;
            ViewBag.ActivityId = activityId;
            ViewBag.CourseId = courseId;
            ViewBag.LearningModuleId = learningModuleId;

            return View(tatask.Task);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(string sourceController, int id, int stemTestingActivityId, int activityId, int courseId, int learningModuleId)
        {
            var tatask = await _context.TATasks
                .Include(t => t.Task)
                .FirstOrDefaultAsync(t => t.IDTATask == id && t.STEMTA_ID == stemTestingActivityId);

            if (tatask == null)
            {
                return NotFound("The specified task could not be found.");
            }

            var model = new TaskDeleteViewModel
            {
                IDTATask = tatask.IDTATask,
                TaskName = tatask.Task.TaskName,
                TaskText = tatask.Task.TaskText,
                ImagePath = tatask.Task.FigureName, // Include image if applicable
                STEMTestingActivityId = stemTestingActivityId,
                ActivityId = activityId,
                CourseId = courseId,
                LearningModuleId = learningModuleId,
                SourceController = sourceController
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(TaskDeleteViewModel model)
        {
            var tatask = await _context.TATasks
                .Include(t => t.Task)
                .FirstOrDefaultAsync(t => t.IDTATask == model.IDTATask);

            if (tatask == null)
            {
                return NotFound("The specified task could not be found.");
            }

            // Delete the image if it exists
            if (!string.IsNullOrEmpty(tatask.Task.FigureName))
            {
                var imagePath = Path.Combine("wwwroot/images", tatask.Task.FigureName);
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            // Remove the task and its associated TATask
            _context.Tasks.Remove(tatask.Task); // Remove the Task entity
            _context.TATasks.Remove(tatask);   // Remove the TATask entity

            await _context.SaveChangesAsync();

            // Redirect to the index page
            return RedirectToAction("Index", new
            {
                stemTestingActivityId = model.STEMTestingActivityId,
                activityId = model.ActivityId,
                courseId = model.CourseId,
                learningModuleId = model.LearningModuleId,
                sourceController = model.SourceController
            });
        }
    }
}
