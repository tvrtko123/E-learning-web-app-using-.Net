using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlazorApp3.Data;
using BlazorApp3.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace BlazorApp3.Controllers
{
    public class TeacherSTEMReviewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TeacherSTEMReviewController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Step 1: Show list of students who participated in the given testing activity
        public IActionResult Students(
            int id,
            int activityId,
            int courseId,
            int learningModuleId,
            string sourceController,
            string sourceAction,
            string returnTo = null,
            string searchString = "",
            int page = 1,
            int pageSize = 15,
            string sortOrder = "id_asc")
        {
            var query = _context.StudentSTEMAttempts
                .Where(a => a.STEMTestingActivityID == id)
                .Select(a => a.Student)
                .Distinct()
                .AsQueryable();

            // Search po ID, imenu ili prezimenu
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(s =>
                    s.Iduser.Contains(searchString) ||
                    s.Ime.Contains(searchString) ||
                    s.Prezime.Contains(searchString));
            }

            // Sortiranje po imenu i prezimenu
            query = sortOrder switch
            {
                "prezime_desc" => query.OrderByDescending(s => s.Prezime),
                "id_asc" => query.OrderBy(s => s.Iduser),
                "id_desc" => query.OrderByDescending(s => s.Iduser),
                _ => query.OrderBy(s => s.Iduser)
            };

            // Ukupan broj elemenata
            var totalCount = query.Count();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            page = Math.Max(1, Math.Min(page, totalPages));

            // Paginacija
            var studentList = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // ViewBag za linkove i formu
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentSortOrder = sortOrder;
            ViewBag.SearchString = searchString;
            ViewBag.SourceController = sourceController;
            ViewBag.SourceAction = sourceAction;
            ViewBag.ReturnTo = returnTo;
            ViewBag.STEMTestingActivityId = id;
            ViewBag.CourseId = courseId;
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.ActivityId = activityId;

            return View(studentList);
        }

        public IActionResult Attempts(
            string studentId,
            int stemTestingActivityId,
            int activityId,
            int courseId,
            int learningModuleId,
            string sourceController,
            string returnTo = null)  // <-- novi parametar
        {
            var attempts = _context.StudentSTEMAttempts
                .Where(a => a.StudentID == studentId && a.STEMTestingActivityID == stemTestingActivityId)
                .OrderByDescending(a => a.AttemptDate)
                .ToList();

            ViewBag.StudentId = studentId;
            ViewBag.ActivityId = activityId;
            ViewBag.CourseId = courseId;
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.SourceController = sourceController;
            ViewBag.STEMTestingActivityId = stemTestingActivityId;
            ViewBag.ReturnTo = returnTo; // <-- pohrani u ViewBag

            return View(attempts);
        }

        public IActionResult ReviewAttempt(
            int id,
            int activityId,
            int courseId,
            int learningModuleId,
            string sourceController,
            string sourceAction,
            string returnTo = null,
            string searchString = "",
            string sortOrder = "")  // <-- novi parametar
        {
            var attempt = _context.StudentSTEMAttempts
                .Include(a => a.Student)
                .Include(a => a.STEMTestingActivity)
                .Include(a => a.StudentAnswers)
                    .ThenInclude(sa => sa.Subtask)
                    .ThenInclude(st => st.Task)
                .FirstOrDefault(a => a.IDAttempt == id);

            if (attempt == null)
            {
                return NotFound();
            }

            ViewBag.ActivityId = activityId;
            ViewBag.CourseId = courseId;
            ViewBag.LearningModuleId = learningModuleId;
            ViewBag.SourceController = sourceController;
            ViewBag.SourceAction = sourceAction;
            ViewBag.ReturnTo = returnTo; // <-- pohrani u ViewBag

            return View(attempt);
        }

        [HttpPost]
        public IActionResult SubmitTeacherReview(StudentReviewPostModel review)
        {
            var attempt = _context.StudentSTEMAttempts
                .Include(a => a.StudentAnswers)
                .FirstOrDefault(a => a.IDAttempt == review.AttemptID);

            if (attempt == null)
                return NotFound();

            attempt.TeacherComment = review.TeacherComment;

            foreach (var updated in review.Answers)
            {
                var answer = attempt.StudentAnswers.FirstOrDefault(a => a.ID == updated.ID);
                if (answer != null)
                {
                    answer.TeacherMarkCorrect = updated.TeacherMarkCorrect;
                    answer.TeacherPointsOverride = updated.TeacherPointsOverride;
                    answer.TeacherComment = updated.TeacherComment;
                }
            }

            decimal newTotalScore = attempt.StudentAnswers
                .Sum(a => a.TeacherPointsOverride ?? a.PointsEarned ?? 0);

            attempt.TeacherScoreOverride = newTotalScore;

            _context.SaveChanges();

            return RedirectToAction("Attempts", new
            {
                studentId = attempt.StudentID,
                stemTestingActivityId = attempt.STEMTestingActivityID,
                activityId = review.ActivityId,
                courseId = review.CourseId,
                learningModuleId = review.LearningModuleId,
                sourceController = review.SourceController,
                returnTo = review.ReturnTo  // <-- proslijedi returnTo
            });
        }
    }
}
