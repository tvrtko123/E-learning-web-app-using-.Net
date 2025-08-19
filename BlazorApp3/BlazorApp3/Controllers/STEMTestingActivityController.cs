using BlazorApp3.Data;
using BlazorApp3.Models;
using BlazorApp3.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class STEMTestingActivityController : Controller
{
    private readonly ApplicationDbContext _context;

    public STEMTestingActivityController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: STEMTestingActivity
    public async Task<IActionResult> Index(string sourceController, int activityId, int courseId, int learningModuleId)
    {
        // Try to fetch the stemTestingActivity for the given ActivityID
        var stemTestingActivity = await _context.STEMTestingActivities
            .Include(s => s.Activity)
            .FirstOrDefaultAsync(s => s.ActivityID == activityId);

        // If no data is found, initialize an empty object or return an empty model
        if (stemTestingActivity == null)
        {
            // Optionally, set a flag or message to indicate no data
            ViewBag.Message = "No STEM Testing Activity found for this Activity ID.";

            // If you want to pass an empty model to the view, you can return an empty instance:
            stemTestingActivity = new STEMTestingActivity();
        }

        // Pass the necessary data to the view
        ViewBag.ActivityId = activityId;
        ViewBag.CourseId = courseId;
        ViewBag.LearningModuleId = learningModuleId;
        ViewBag.SourceController = sourceController;

        return View(stemTestingActivity);
    }


    // GET: STEMTestingActivity/Create
    public IActionResult Create(string sourceController, int activityId, int courseId, int learningModuleId)
    {
        // Create a new ViewModel instance
        var model = new STEMTestingActivityViewModel
        {
            ActivityID = activityId,  // Set ActivityID from the query string
            NumberOfTasks = 0,        // Set default values for other fields
            AttemptDuration = 0,
            NumberOfAttempts = 0,
            Password = string.Empty,
            Description = string.Empty
        };

        ViewBag.CourseId = courseId;
        ViewBag.LearningModuleId = learningModuleId;
        ViewBag.SourceController = sourceController;
        ViewBag.ActivityId = activityId;

        return View(model);
    }

    [HttpPost]
    public IActionResult Create(string sourceController, STEMTestingActivityViewModel model, int activityId, int courseId, int learningModuleId)
    {
        if (ModelState.IsValid)
        {
            var stemTestingActivity = new STEMTestingActivity
            {
                ActivityID = model.ActivityID,
                NumberOfTasks = model.NumberOfTasks,
                AttemptDuration = model.AttemptDuration,
                NumberOfAttempts = model.NumberOfAttempts,
                Password = model.Password,
                Description = model.Description
            };

            _context.STEMTestingActivities.Add(stemTestingActivity);
            _context.SaveChanges();
            return RedirectToAction("Index", "STEMTestingActivity", new { activityId = model.ActivityID, courseId, learningModuleId, sourceController });
        }

        // Log any validation errors
        foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
        {
            Console.WriteLine("Validation error: " + error.ErrorMessage);
        }

        ViewBag.ActivityId = activityId;
        ViewBag.CourseId = courseId;
        ViewBag.LearningModuleId = learningModuleId;
        ViewBag.SourceController = sourceController;

        return View(model);
    }

    [HttpGet]
    public IActionResult Edit(string sourceController, int id, int activityId, int courseId, int learningModuleId)
    {
        var stemTestingActivity = _context.STEMTestingActivities.FirstOrDefault(a => a.IDSTEMTestingActivity == id);

        if (stemTestingActivity == null)
        {
            return NotFound();
        }

        var viewModel = new STEMTestingActivityViewModel
        {
            IDSTEMTestingActivity = stemTestingActivity.IDSTEMTestingActivity,
            ActivityID = stemTestingActivity.ActivityID,
            NumberOfTasks = stemTestingActivity.NumberOfTasks,
            AttemptDuration = stemTestingActivity.AttemptDuration,
            NumberOfAttempts = stemTestingActivity.NumberOfAttempts,
            Password = stemTestingActivity.Password,
            Description = stemTestingActivity.Description,
            AllowViewResults = stemTestingActivity.AllowViewResults
        };

        ViewBag.ActivityId = activityId;
        ViewBag.CourseId = courseId;
        ViewBag.LearningModuleId = learningModuleId;
        ViewBag.SourceController = sourceController;

        return View(viewModel);
    }

    [HttpPost]
    public IActionResult Edit(string sourceController, STEMTestingActivityViewModel model, int activityId, int courseId, int learningModuleId)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.ActivityId = activityId;
            ViewBag.CourseId = courseId;
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.SourceController = sourceController;

            return View(model);
        }

        var existingActivity = _context.STEMTestingActivities.FirstOrDefault(a => a.IDSTEMTestingActivity == model.IDSTEMTestingActivity);

        if (existingActivity == null)
        {
            return NotFound();
        }

        // Update properties
        existingActivity.NumberOfTasks = model.NumberOfTasks;
        existingActivity.AttemptDuration = model.AttemptDuration;
        existingActivity.NumberOfAttempts = model.NumberOfAttempts;
        existingActivity.Password = model.Password;
        existingActivity.Description = model.Description;
        existingActivity.AllowViewResults = model.AllowViewResults;

        _context.SaveChanges();

        return RedirectToAction("Index", new { activityId, courseId, learningModuleId, sourceController });
    }


    // GET: STEMTestingActivity/Delete
    public async Task<IActionResult> Delete(string sourceController, int id, int activityId, int courseId, int learningModuleId)
    {
        var stemTestingActivity = await _context.STEMTestingActivities
            .Include(s => s.Activity)
            .FirstOrDefaultAsync(m => m.IDSTEMTestingActivity == id);

        if (stemTestingActivity == null)
        {
            return NotFound();
        }

        ViewBag.ActivityId = activityId;
        ViewBag.CourseId = courseId;
        ViewBag.LearningModuleId = learningModuleId;
        ViewBag.SourceController = sourceController;

        return View(stemTestingActivity);
    }


    // POST: STEMTestingActivity/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string sourceController, int id, int activityId, int courseId, int learningModuleId)
    {
        var stemTestingActivity = await _context.STEMTestingActivities.FindAsync(id);
        if (stemTestingActivity != null)
        {
            _context.STEMTestingActivities.Remove(stemTestingActivity);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index", new { activityId, courseId, learningModuleId, sourceController });
    }

}
