using Microsoft.AspNetCore.Mvc;
using BlazorApp3.Data;
using BlazorApp3.Models;
using BlazorApp3.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Globalization;
using Newtonsoft.Json;
using TaskModel = BlazorApp3.Models.Tasks;
using BlazorApp3.Models.Test;
using BlazorApp3.Services;

namespace BlazorApp3.Controllers
{
    public class StudentSTEMTestingActivityController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserService _userService;
        private readonly IStudentFuzzyStatService _studentFuzzyStatService;
        private readonly ConceptRecommendationService _conceptRecommendationService;

        public StudentSTEMTestingActivityController(ApplicationDbContext context,
            IUserService userService,
            IStudentFuzzyStatService studentFuzzyStatService,
            ConceptRecommendationService conceptRecommendationService)
        {
            _context = context;
            _userService = userService;
            _studentFuzzyStatService = studentFuzzyStatService;
            _conceptRecommendationService = conceptRecommendationService;
        }

        // Index action displays the STEM Testing Activity details
        public async Task<IActionResult> Index(int activityId, int courseId, int learningModuleId)
        {
            if (activityId == 0)
            {
                return RedirectToAction("Index", "StudentLearningModulesActivities", new { courseId, learningModuleId });
            }

            var stemTestingActivity = await _context.STEMTestingActivities
                .Include(s => s.Activity)
                .FirstOrDefaultAsync(s => s.ActivityID == activityId);

            if (stemTestingActivity == null)
            {
                ViewBag.NoTasksMessage = "This STEM Testing Activity is still not set up or has no tasks available.";
            }

            var studentId = _userService.GetDecryptedUserId(); // Fetch student ID from cookies
            int attemptsMade = 0;
            List<StudentSTEMAttempt> previousAttempts = new List<StudentSTEMAttempt>();

            if (!string.IsNullOrEmpty(studentId))
            {
                previousAttempts = await _context.StudentSTEMAttempts
                    .Where(a => a.StudentID == studentId && a.STEMTestingActivityID == stemTestingActivity.IDSTEMTestingActivity)
                    .OrderByDescending(a => a.AttemptNumber)
                    .ToListAsync();

                attemptsMade = previousAttempts.Count;
            }

            var tasks = await _context.TATasks
                .Where(tt => tt.STEMTA_ID == stemTestingActivity.IDSTEMTestingActivity && tt.Task.ActiveTask)
                .Include(tt => tt.Task)
                .ThenInclude(t => t.Subtasks)
                .ToListAsync();

            bool hasActiveAttempt = previousAttempts.Any(a =>
                !a.IsSubmitted && a.StartTime.HasValue &&
                DateTime.UtcNow < a.StartTime.Value.AddMinutes(stemTestingActivity.AttemptDuration));

            ViewBag.HasActiveAttempt = hasActiveAttempt;
            ViewBag.CourseId = courseId;
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.ActivityId = activityId;
            ViewBag.Tasks = tasks;
            ViewBag.AttemptsMade = attemptsMade;
            ViewBag.MaxAttempts = stemTestingActivity?.NumberOfAttempts ?? 3;
            ViewBag.PreviousAttempts = previousAttempts; // ✅ Pass attempt history to the view

            //if (!string.IsNullOrEmpty(studentId) && attemptsMade > 0)
            //{
            //    var yp = await _conceptRecommendationService.GetYPValueAsync(studentId, stemTestingActivity.IDSTEMTestingActivity);
            //    ViewBag.Yp = Math.Round(yp * 100, 1);
            //}
            //else
            //{
            //    ViewBag.ConceptRecommendations = null;
            //}

            return View(stemTestingActivity);
        }

        // StartTest action to display the test tasks
        public async Task<IActionResult> StartTest(int activityId, int courseId, int learningModuleId)
        {
            var stemTestingActivity = await _context.STEMTestingActivities
                .Include(s => s.Activity)
                .FirstOrDefaultAsync(s => s.ActivityID == activityId);

            if (stemTestingActivity == null)
            {
                return RedirectToAction("Index", new { courseId, learningModuleId, activityId });
            }

            var studentId = _userService.GetDecryptedUserId();
            if (string.IsNullOrEmpty(studentId))
            {
                return Unauthorized();
            }

            // ⏰ Auto-submit expired previous test if needed
            var previousAttempts = await _context.StudentSTEMAttempts
                .Where(a => a.StudentID == studentId && a.STEMTestingActivityID == stemTestingActivity.IDSTEMTestingActivity)
                .OrderByDescending(a => a.AttemptNumber)
                .ToListAsync();

            var latestAttempt = previousAttempts.FirstOrDefault();
            if (latestAttempt != null && !latestAttempt.IsSubmitted &&
                latestAttempt.StartTime.HasValue &&
                DateTime.UtcNow >= latestAttempt.StartTime.Value.AddMinutes(stemTestingActivity.AttemptDuration))
            {
                latestAttempt.IsSubmitted = true;
                latestAttempt.AttemptDate = DateTime.UtcNow;

                var studentAnswers = await _context.StudentAnswers
                .Where(a => a.AttemptID == latestAttempt.IDAttempt)
                .ToListAsync();

                decimal totalScore = 0;

                foreach (var answer in studentAnswers)
                {
                    var subtask = await _context.Subtasks.FirstOrDefaultAsync(s => s.IDSubtask == answer.SubtaskID);
                    if (subtask == null) continue;

                    var studentResponse = answer.AnswerText?.Trim(); // ✅ Replace with your real answer field
                    var correctText = subtask.CorrectSolution.ToString().Trim();

                    if (decimal.TryParse(correctText, out var correctVal) &&
                        decimal.TryParse(studentResponse, out var userVal))
                    {
                        var deviation = subtask.DeviationInterval / 100m;
                        var minAcceptable = correctVal * (1 - deviation);
                        var maxAcceptable = correctVal * (1 + deviation);

                        if (userVal >= minAcceptable && userVal <= maxAcceptable)
                        {
                            totalScore += subtask.Points;
                        }
                    }
                    else if (correctText == studentResponse)
                    {
                        totalScore += subtask.Points;
                    }
                }

                latestAttempt.Score = totalScore;


                var staleInstance = await _context.ActiveTestInstances
                    .FirstOrDefaultAsync(x => x.StudentID == studentId &&
                                              x.STEMTestingActivityID == stemTestingActivity.IDSTEMTestingActivity);
                if (staleInstance != null)
                    _context.ActiveTestInstances.Remove(staleInstance);

                await _context.SaveChangesAsync();
            }

            // 🧠 Check if password was validated
            var activeTest = await _context.ActiveTestInstances
                .FirstOrDefaultAsync(a => a.StudentID == studentId && a.STEMTestingActivityID == stemTestingActivity.IDSTEMTestingActivity);

            bool passwordValid = activeTest?.PasswordValidated ?? false;
            if (!passwordValid && TempData["PasswordValidated"] as bool? != true && !string.IsNullOrEmpty(stemTestingActivity.Password))
            {
                return RedirectToAction("CheckPassword", new { activityId, courseId, learningModuleId });
            }

            // 🔁 Create a new attempt if none ongoing
            bool isTestOngoing = latestAttempt != null &&
                latestAttempt.StartTime.HasValue &&
                !latestAttempt.IsSubmitted &&
                DateTime.UtcNow < latestAttempt.StartTime.Value.AddMinutes(stemTestingActivity.AttemptDuration);

            if (!isTestOngoing)
            {
                latestAttempt = new StudentSTEMAttempt
                {
                    StudentID = studentId,
                    STEMTestingActivityID = stemTestingActivity.IDSTEMTestingActivity,
                    AttemptNumber = (latestAttempt?.AttemptNumber ?? 0) + 1,
                    Score = 0m,
                    StartTime = DateTime.UtcNow
                };

                _context.StudentSTEMAttempts.Add(latestAttempt);
                await _context.SaveChangesAsync();
            }

            // 🧮 Calculate remaining time
            int timeElapsed = (int)(DateTime.UtcNow - latestAttempt.StartTime.Value).TotalSeconds;
            int remainingTime = Math.Max(0, stemTestingActivity.AttemptDuration * 60 - timeElapsed);

            // 🎯 Load or create tasks
            List<TaskModel> selectedTasks;
            if (activeTest != null && activeTest.PasswordValidated &&
                DateTime.UtcNow < activeTest.StartTime.AddMinutes(stemTestingActivity.AttemptDuration))
            {
                var testState = JsonConvert.DeserializeObject<TestState>(activeTest.TestStateJson);
                selectedTasks = testState?.SelectedTasks ?? new List<TaskModel>();
            }
            else
            {
                int numberOfTasksToSelect = stemTestingActivity.NumberOfTasks;

                var selectedTaskModels = await SelectLeastViewedTasksAsync(
                    studentId,
                    stemTestingActivity.IDSTEMTestingActivity,
                    stemTestingActivity.NumberOfTasks);

                selectedTasks = selectedTaskModels;

                var testState = new TestState { SelectedTasks = selectedTasks };

                var newActiveTest = new ActiveTestInstance
                {
                    StudentID = studentId,
                    STEMTestingActivityID = stemTestingActivity.IDSTEMTestingActivity,
                    StartTime = latestAttempt.StartTime.Value,
                    TestStateJson = JsonConvert.SerializeObject(testState, new JsonSerializerSettings
                    {
                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                    }),
                    PasswordValidated = true
                };

                if (activeTest != null)
                {
                    _context.ActiveTestInstances.Remove(activeTest);
                }

                _context.ActiveTestInstances.Add(newActiveTest);
                await _context.SaveChangesAsync();
            }

            var attemptsMade = await _context.StudentSTEMAttempts
                .Where(a => a.StudentID == studentId && a.STEMTestingActivityID == stemTestingActivity.IDSTEMTestingActivity)
                .OrderByDescending(a => a.AttemptNumber)
                .ToListAsync();

            // 🧾 Pass data to the view 
            ViewBag.CourseId = courseId;
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.ActivityId = activityId;
            ViewBag.Tasks = selectedTasks;
            ViewBag.AttemptsLeft = stemTestingActivity.NumberOfAttempts - previousAttempts.Count;
            ViewBag.AttemptsMade = attemptsMade.Count;
            ViewBag.MaxAttempts = stemTestingActivity.NumberOfAttempts;
            ViewBag.AttemptId = latestAttempt.IDAttempt;
            ViewBag.RemainingTime = remainingTime;

            return View(stemTestingActivity);
        }

        public async Task<List<Tasks>> SelectLeastViewedTasksAsync(
            string studentId,
            int stemActivityId,
            int numberOfTasks)
        {
            var taskIds = await _context.TATasks
                .Where(t => t.STEMTA_ID == stemActivityId)
                .Select(t => t.TaskID)
                .ToListAsync();

            var viewCounts = await _context.StudentTaskViewCounts
                .Where(vc => vc.Idstudent == studentId && taskIds.Contains(vc.TaskID))
                .ToDictionaryAsync(vc => vc.TaskID, vc => vc.ViewCount);

            var allTasks = await _context.Tasks
                .Where(t => taskIds.Contains(t.IDTask) && t.ActiveTask)
                .Include(t => t.Subtasks)
                .ToListAsync();

            var random = new Random();

            var selectedTasks = allTasks
                .OrderBy(t => viewCounts.TryGetValue(t.IDTask, out var count) ? count : 0)
                .ThenBy(t => random.Next())
                .Take(numberOfTasks)
                .ToList();

            foreach (var task in selectedTasks)
            {
                if (viewCounts.ContainsKey(task.IDTask))
                {
                    var record = await _context.StudentTaskViewCounts
                        .FirstAsync(vc => vc.Idstudent == studentId && vc.TaskID == task.IDTask);
                    record.ViewCount += 1;
                }
                else
                {
                    _context.StudentTaskViewCounts.Add(new StudentTaskViewCount
                    {
                        Idstudent = studentId,
                        TaskID = task.IDTask,
                        ViewCount = 1
                    });
                }
            }

            await _context.SaveChangesAsync();

            return selectedTasks;
        }


        [HttpPost]
        public async Task<IActionResult> SubmitTest(int activityId, int courseId, int learningModuleId, Dictionary<int, string> answers, string autoSubmit)
        {
            var stemTestingActivity = await _context.STEMTestingActivities
                .FirstOrDefaultAsync(s => s.ActivityID == activityId);

            if (stemTestingActivity == null)
            {
                return RedirectToAction("Index", new { courseId, learningModuleId, activityId });
            }

            var studentId = _userService.GetDecryptedUserId();
            if (string.IsNullOrEmpty(studentId))
            {
                return Unauthorized();
            }

            // Make sure we use the latest attempt
            var latestAttempt = await _context.StudentSTEMAttempts
                .Where(a => a.StudentID == studentId && a.STEMTestingActivityID == stemTestingActivity.IDSTEMTestingActivity)
                .OrderByDescending(a => a.AttemptNumber)
                .FirstOrDefaultAsync();

            if (latestAttempt == null)
            {
                TempData["ErrorMessage"] = "No active attempt found.";
                return RedirectToAction("StartTest", new { activityId, courseId, learningModuleId });
            }

            if (latestAttempt.StartTime.HasValue)
            {
                var expiryTime = latestAttempt.StartTime.Value.AddMinutes(stemTestingActivity.AttemptDuration);
                if (DateTime.UtcNow >= expiryTime)
                {
                    // Označi pokušaj kao predan ako već nije
                    if (!latestAttempt.IsSubmitted)
                    {
                        latestAttempt.IsSubmitted = true;
                        latestAttempt.AttemptDate = DateTime.UtcNow;
                        await _context.SaveChangesAsync();
                    }

                    TempData["ErrorMessage"] = "Vrijeme za ovaj pokušaj je isteklo. Nije moguće poslati odgovore.";
                    return RedirectToAction("Index", new { courseId, learningModuleId, activityId });
                }
            }

            decimal totalScore = 0m;
            int totalSubtasks = 0;

            if (answers != null)
            {
                foreach (var entry in answers)
                {
                    int subtaskId = entry.Key;
                    string submittedAnswer = entry.Value;

                    var subtask = await _context.Subtasks.FindAsync(subtaskId);
                    if (subtask == null) continue;

                    totalSubtasks++;

                    bool isCorrect = false;
                    decimal pointsEarned = 0m;

                    if (decimal.TryParse(submittedAnswer, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal studentAnswer))
                    {
                        decimal margin = Math.Round(subtask.DeviationInterval / 100m * subtask.CorrectSolution, 6);
                        decimal minAcceptable = Math.Round(subtask.CorrectSolution - margin, 6);
                        decimal maxAcceptable = Math.Round(subtask.CorrectSolution + margin, 6);
                        studentAnswer = Math.Round(studentAnswer, 6);

                        if (studentAnswer >= minAcceptable && studentAnswer <= maxAcceptable)
                        {
                            isCorrect = true;
                            pointsEarned = subtask.Points;
                            totalScore += pointsEarned;
                        }
                    }

                    _context.StudentAnswers.Add(new StudentAnswer
                    {
                        StudentID = studentId,
                        STEMTestingActivityID = stemTestingActivity.IDSTEMTestingActivity,
                        SubtaskID = subtaskId,
                        AnswerText = submittedAnswer,
                        IsCorrect = isCorrect,
                        PointsEarned = pointsEarned,
                        AttemptID = latestAttempt.IDAttempt
                    });
                }
            }

            latestAttempt.Score = totalSubtasks > 0 ? totalScore : 0m;
            latestAttempt.IsSubmitted = true;
            latestAttempt.AttemptDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            await _studentFuzzyStatService.UpdateFuzzyStatsAsync(studentId, stemTestingActivity.IDSTEMTestingActivity);

            var conceptIds = await _context.LearningModuleConcepts
                .Where(c => c.Lmid == learningModuleId)
                .Select(c => c.IdlearningModuleConcepts)
                .ToListAsync();

            foreach (var conceptId in conceptIds)
            {
                await _studentFuzzyStatService.UpdateFuzzyConceptStatsAsync(studentId, stemTestingActivity.IDSTEMTestingActivity, conceptId);
            }

            // Cleanup: Remove any draft answers for this attempt
            var oldDrafts = await _context.StudentDraftAnswers
                .Where(d => d.AttemptID == latestAttempt.IDAttempt)
                .ToListAsync();

            if (oldDrafts.Any())
            {
                _context.StudentDraftAnswers.RemoveRange(oldDrafts);
                await _context.SaveChangesAsync(); // Optional: Save again just for clarity
            }

            // ✅ Always reset PasswordValidated flag regardless of how the test was submitted
            var activeTest = await _context.ActiveTestInstances
                .FirstOrDefaultAsync(a => a.StudentID == studentId && a.STEMTestingActivityID == stemTestingActivity.IDSTEMTestingActivity);

            if (activeTest != null)
            {
                activeTest.PasswordValidated = false;
                _context.Update(activeTest);
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "Your test attempt has been recorded.";

            if (stemTestingActivity.AllowViewResults)
            {
                return RedirectToAction("ViewResults", new { activityId, attemptId = latestAttempt.IDAttempt, courseId, learningModuleId });
            }
            else
            {
                return RedirectToAction("Index", new { courseId, learningModuleId, activityId });
            }
        }

        public async Task<IActionResult> ViewResults(int activityId, int courseId, int learningModuleId, int attemptId)
        {
            var studentId = _userService.GetDecryptedUserId();
            var stemTestingActivity = await _context.STEMTestingActivities
                .FirstOrDefaultAsync(s => s.ActivityID == activityId);

            if (string.IsNullOrEmpty(studentId))
            {
                return Unauthorized(); // No student ID, return unauthorized
            }

            if (!stemTestingActivity.AllowViewResults)
            {
                return RedirectToAction("Index", new { courseId, learningModuleId, activityId });
            }


            var attempt = await _context.StudentSTEMAttempts
            .Include(a => a.StudentAnswers)                // Includes StudentAnswers
            .ThenInclude(sa => sa.Subtask)
            .ThenInclude(s => s.Task)                       // Includes Subtask for each StudentAnswer
            .Include(a => a.STEMTestingActivity)           // Include the associated STEMTestingActivity
            .FirstOrDefaultAsync(a => a.IDAttempt == attemptId && a.StudentID == studentId);


            if (attempt == null)
            {
                TempData["ErrorMessage"] = "No attempt found for this activity.";
                return RedirectToAction("Index", new { activityId, courseId, learningModuleId });
            }

            // Ensure StudentAnswers is not null
            if (attempt.StudentAnswers == null)
            {
                attempt.StudentAnswers = new List<StudentAnswer>(); // Initialize empty if null
            }

            // Prepare the ViewModel with attempt and answers
            var viewModel = new ViewResultsViewModel
            {
                Attempt = attempt,
                StudentAnswers = attempt.StudentAnswers,
                CourseId = courseId,
                LearningModuleId = learningModuleId,
                ActivityId = attempt.STEMTestingActivity.ActivityID  // Ensure correct ActivityID is passed
            };

            // Return the view with the ViewModel
            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> CheckPassword(int activityId, int courseId, int learningModuleId)
        {
            var studentId = _userService.GetDecryptedUserId();
            var activity = await _context.STEMTestingActivities
                .FirstOrDefaultAsync(a => a.ActivityID == activityId);

            if (activity == null)
            {
                return RedirectToAction("Index", new { courseId, learningModuleId });
            }

            // Check if already validated
            var existingInstance = await _context.ActiveTestInstances
                .FirstOrDefaultAsync(a => a.StudentID == studentId && a.STEMTestingActivityID == activity.IDSTEMTestingActivity);

            if (string.IsNullOrEmpty(activity.Password) ||
                (existingInstance != null && existingInstance.PasswordValidated))
            {
                return RedirectToAction("StartTest", new { activityId, courseId, learningModuleId });
            }

            ViewBag.ActivityId = activityId;
            ViewBag.CourseId = courseId;
            ViewBag.LearningModuleId = learningModuleId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CheckPassword(int activityId, int courseId, int learningModuleId, string inputPassword)
        {
            var activity = await _context.STEMTestingActivities
                .FirstOrDefaultAsync(a => a.ActivityID == activityId);

            if (activity == null)
            {
                return RedirectToAction("Index", new { courseId, learningModuleId });
            }

            if (activity.Password == inputPassword)
            {
                var studentId = _userService.GetDecryptedUserId();
                if (string.IsNullOrEmpty(studentId))
                    return Unauthorized();

                // ✅ Provjera broja pokušaja
                var attempts = await _context.StudentSTEMAttempts
                    .Where(a => a.StudentID == studentId && a.STEMTestingActivityID == activity.IDSTEMTestingActivity)
                    .ToListAsync();

                if (attempts.Count >= (activity.NumberOfAttempts))
                {
                    ViewBag.ErrorMessage = "Iskoristili ste maksimalan broj pokušaja za ovu aktivnost.";
                    ViewBag.ActivityId = activityId;
                    ViewBag.CourseId = courseId;
                    ViewBag.LearningModuleId = learningModuleId;
                    return View(); // ⛔ Vrati se na formu s porukom
                }

                // ✅ Ako sve u redu – lozinka je dobra, i još ima pokušaja
                TempData["PasswordValidated"] = true;

                return RedirectToAction("StartTest", new { activityId, courseId, learningModuleId });
            }

            // ❌ Kriva lozinka
            ViewBag.ErrorMessage = "Pogrešna lozinka. Pokušajte ponovno.";
            ViewBag.ActivityId = activityId;
            ViewBag.CourseId = courseId;
            ViewBag.LearningModuleId = learningModuleId;
            return View();
        }

        public async Task<IActionResult> ShowConceptRecommendations(int activityId, int courseId, int learningModuleId)
        {
            var stemTestingActivity = await _context.STEMTestingActivities
                .Include(s => s.Activity)
                .FirstOrDefaultAsync(s => s.ActivityID == activityId);

            if (stemTestingActivity == null)
            {
                TempData["ErrorMessage"] = "STEM testing aktivnost nije pronađena.";
                return RedirectToAction("Index", new { courseId, learningModuleId, activityId });
            }

            var studentId = _userService.GetDecryptedUserId();
            if (string.IsNullOrEmpty(studentId))
            {
                return Unauthorized();
            }

            var recommendation = await _conceptRecommendationService.GetConceptRecommendationsAsync(studentId, stemTestingActivity.IDSTEMTestingActivity);
            var ypValue = await _conceptRecommendationService.GetYPValueAsync(studentId, stemTestingActivity.IDSTEMTestingActivity);

            ViewBag.ConceptRecommendations = recommendation;
            ViewBag.Yp = ypValue;

            ViewBag.CourseId = courseId;
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.ActivityId = activityId;

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveDraftAnswers([FromBody] DraftAnswerDto data)
        {
            var studentId = _userService.GetDecryptedUserId();
            if (string.IsNullOrEmpty(studentId))
            {
                return Unauthorized("Missing student ID");
            }

            if (data == null || data.AttemptId == 0 || data.Answers == null)
            {
                return BadRequest("Invalid data.");
            }

            foreach (var entry in data.Answers)
            {
                int subtaskId = entry.Key;

                var existingDraft = await _context.StudentDraftAnswers.FirstOrDefaultAsync(d =>
                    d.AttemptID == data.AttemptId && d.SubtaskID == subtaskId);

                if (existingDraft != null)
                {
                    existingDraft.AnswerText = entry.Value;
                    existingDraft.LastUpdated = DateTime.UtcNow;
                }
                else
                {
                    _context.StudentDraftAnswers.Add(new StudentDraftAnswer
                    {
                        AttemptID = data.AttemptId,
                        SubtaskID = subtaskId,
                        AnswerText = entry.Value,
                        LastUpdated = DateTime.UtcNow
                    });
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Draft saved successfully" });
        }

        public class DraftAnswersDto
        {
            public int AttemptId { get; set; }
            public Dictionary<string, string> Answers { get; set; }
        }

    }
}
