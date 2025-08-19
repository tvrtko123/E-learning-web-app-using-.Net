using BlazorApp3.Data;
using BlazorApp3.Models;
using BlazorApp3.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Microsoft.Extensions.Logging;

namespace BlazorApp3.Controllers
{
    public class SubtasksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SubtasksController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string sourceController, int taskId, int stemTestingActivityId, int activityId, int courseId, int learningModuleId)
        {
            var task = await _context.Tasks
                .Include(t => t.Subtasks)
                .FirstOrDefaultAsync(t => t.IDTask == taskId);

            if (task == null)
            {
                return NotFound("The specified task could not be found.");
            }

            var model = new SubtaskIndexViewModel
            {
                TaskId = taskId,
                TaskText = task.TaskText,
                TaskName = task.TaskName,
                Subtasks = task.Subtasks.Select(s => new SubtaskViewModel
                {
                    IDSubtask = s.IDSubtask,
                    SubtaskRank = s.SubtaskRank,
                    SubtaskText = s.SubtaskText,
                    CorrectSolution = s.CorrectSolution,
                    DeviationInterval = s.DeviationInterval,
                    Points = s.Points,
                    FinalSolution = s.FinalSolution
                }).OrderBy(s => s.SubtaskRank).ToList(),
                STEMTestingActivityId = stemTestingActivityId,
                ActivityId = activityId,
                CourseId = courseId,
                LearningModuleId = learningModuleId,
                SourceController = sourceController
            };

            ViewBag.SourceController = sourceController;

            return View(model);
        }

        [HttpGet]
        public IActionResult Create(string sourceController, int taskId, int stemTestingActivityId, int activityId, int courseId, int learningModuleId)
        {
            var model = new SubtaskCreateViewModel
            {
                TaskId = taskId,
                STEMTestingActivityId = stemTestingActivityId,
                ActivityId = activityId,
                CourseId = courseId,
                LearningModuleId = learningModuleId,
                SourceController = sourceController
            };

            ViewBag.SourceController = sourceController;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SubtaskCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Console.WriteLine($"Received: CorrectSolution={model.CorrectSolution}, DeviationInterval={model.DeviationInterval}, Points={model.Points}");

            // Convert explicitly to ensure correct parsing
            decimal correctSolution = decimal.Parse(model.CorrectSolution.ToString(), CultureInfo.InvariantCulture);
            decimal deviationInterval = decimal.Parse(model.DeviationInterval.ToString(), CultureInfo.InvariantCulture);
            decimal points = decimal.Parse(model.Points.ToString(), CultureInfo.InvariantCulture);

            var subtask = new Subtask
            {
                TaskID = model.TaskId,
                SubtaskRank = model.SubtaskRank,
                SubtaskText = model.SubtaskText,
                CorrectSolution = Convert.ToDecimal(model.CorrectSolution, CultureInfo.InvariantCulture),
                DeviationInterval = Convert.ToDecimal(model.DeviationInterval, CultureInfo.InvariantCulture),
                Points = Convert.ToDecimal(model.Points, CultureInfo.InvariantCulture),
                FinalSolution = model.FinalSolution,
                Unit = model.Unit
            };

            _context.Subtasks.Add(subtask);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new
            {
                taskId = model.TaskId,
                stemTestingActivityId = model.STEMTestingActivityId,
                activityId = model.ActivityId,
                courseId = model.CourseId,
                learningModuleId = model.LearningModuleId,
                sourceController = model.SourceController
            });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string sourceController, int id, int taskId, int stemTestingActivityId, int activityId, int courseId, int learningModuleId)
        {
            var subtask = await _context.Subtasks.FirstOrDefaultAsync(s => s.IDSubtask == id && s.TaskID == taskId);

            if (subtask == null)
            {
                return NotFound("The specified subtask could not be found.");
            }

            var model = new SubtaskEditViewModel
            {
                IDSubtask = subtask.IDSubtask,
                TaskId = subtask.TaskID,
                STEMTestingActivityId = stemTestingActivityId,
                ActivityId = activityId,
                CourseId = courseId,
                SourceController = sourceController,
                LearningModuleId = learningModuleId,
                SubtaskRank = subtask.SubtaskRank,
                SubtaskText = subtask.SubtaskText,
                CorrectSolution = subtask.CorrectSolution,
                DeviationInterval = subtask.DeviationInterval,
                Points = subtask.Points,
                FinalSolution = subtask.FinalSolution,
                Unit = subtask.Unit
            };

            ViewBag.SourceController = sourceController;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SubtaskEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Debug: pogledaj zašto nije validan
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                foreach (var err in errors)
                {
                    Console.WriteLine("ModelState Error: " + err);
                }
                return View(model);
            }

            var subtask = await _context.Subtasks.FirstOrDefaultAsync(s => s.IDSubtask == model.IDSubtask);

            if (subtask == null)
            {
                return NotFound("The specified subtask could not be found.");
            }

            Console.WriteLine($"Received: CorrectSolution={model.CorrectSolution}, DeviationInterval={model.DeviationInterval}, Points={model.Points}");

            // Convert explicitly to ensure correct parsing
            decimal correctSolution = decimal.Parse(model.CorrectSolution.ToString(), CultureInfo.InvariantCulture);
            decimal deviationInterval = decimal.Parse(model.DeviationInterval.ToString(), CultureInfo.InvariantCulture);
            decimal points = decimal.Parse(model.Points.ToString(), CultureInfo.InvariantCulture);

            // Update the subtask properties
            subtask.SubtaskRank = model.SubtaskRank;
            subtask.SubtaskText = model.SubtaskText;
            subtask.CorrectSolution = Convert.ToDecimal(model.CorrectSolution, CultureInfo.InvariantCulture);
            subtask.DeviationInterval = Convert.ToDecimal(model.DeviationInterval, CultureInfo.InvariantCulture);
            subtask.Points = Convert.ToDecimal(model.Points, CultureInfo.InvariantCulture);
            subtask.FinalSolution = model.FinalSolution;
            subtask.Unit = model.Unit;

            // Save changes
            _context.Subtasks.Update(subtask);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new
            {
                taskId = model.TaskId,
                stemTestingActivityId = model.STEMTestingActivityId,
                activityId = model.ActivityId,
                courseId = model.CourseId,
                learningModuleId = model.LearningModuleId,
                sourceController = model.SourceController
            });
        }

        [HttpGet]
        public async Task<IActionResult> Details(string sourceController, int id, int taskId, int stemTestingActivityId, int activityId, int courseId, int learningModuleId)
        {
            var subtask = await _context.Subtasks
                .Include(s => s.Task)
                .FirstOrDefaultAsync(s => s.IDSubtask == id && s.TaskID == taskId);

            if (subtask == null)
            {
                return NotFound("Podzadatak nije pronađen.");
            }

            ViewBag.SourceController = sourceController;
            ViewBag.STEMTestingActivityId = stemTestingActivityId;
            ViewBag.ActivityId = activityId;
            ViewBag.CourseId = courseId;
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.TaskId = taskId;

            return View(subtask);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(string sourceController, int id, int taskId, int stemTestingActivityId, int activityId, int courseId, int learningModuleId)
        {
            var subtask = await _context.Subtasks.FirstOrDefaultAsync(s => s.IDSubtask == id && s.TaskID == taskId);

            if (subtask == null)
            {
                return NotFound("The specified subtask could not be found.");
            }

            var model = new SubtaskDeleteViewModel
            {
                IDSubtask = subtask.IDSubtask,
                TaskId = subtask.TaskID,
                STEMTestingActivityId = stemTestingActivityId,
                ActivityId = activityId,
                CourseId = courseId,
                LearningModuleId = learningModuleId,
                SourceController = sourceController,
                SubtaskRank = subtask.SubtaskRank,
                SubtaskText = subtask.SubtaskText
            };

            ViewBag.SourceController = sourceController;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(SubtaskDeleteViewModel model)
        {
            var subtask = await _context.Subtasks.FirstOrDefaultAsync(s => s.IDSubtask == model.IDSubtask);

            if (subtask == null)
            {
                return NotFound("The specified subtask could not be found.");
            }

            _context.Subtasks.Remove(subtask);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new
            {
                taskId = model.TaskId,
                stemTestingActivityId = model.STEMTestingActivityId,
                activityId = model.ActivityId,
                courseId = model.CourseId,
                learningModuleId = model.LearningModuleId,
                sourceController = model.SourceController
            });
        }
    }

}
