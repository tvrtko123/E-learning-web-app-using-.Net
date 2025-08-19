using BlazorApp3.Data;
using BlazorApp3.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace BlazorApp3.Services
{
    public class ExpiredTestSubmissionService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ExpiredTestSubmissionService> _logger;
        private readonly IStudentFuzzyStatService _fuzzyStatService;

        public ExpiredTestSubmissionService(IServiceProvider serviceProvider, ILogger<ExpiredTestSubmissionService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var _context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                        var now = DateTime.UtcNow;
                        var _fuzzyStatService = scope.ServiceProvider.GetRequiredService<IStudentFuzzyStatService>();

                        var expiredAttempts = await _context.StudentSTEMAttempts
                            .Include(a => a.STEMTestingActivity)
                            .Where(a => !a.IsSubmitted && a.StartTime.HasValue &&
                                        a.STEMTestingActivity.AttemptDuration > 0 &&
                                        a.StartTime.Value.AddMinutes(a.STEMTestingActivity.AttemptDuration) < now)
                            .ToListAsync(stoppingToken);

                        foreach (var attempt in expiredAttempts)
                        {
                            var answers = await _context.StudentAnswers
                                .Include(sa => sa.Subtask)
                                .Where(sa => sa.AttemptID == attempt.IDAttempt)
                                .ToListAsync(stoppingToken);

                            // If no answers exist in StudentAnswers, check if there are any draft answers
                            if (!answers.Any())
                            {
                                var draftAnswers = await _context.StudentDraftAnswers
                                    .Where(d => d.AttemptID == attempt.IDAttempt)
                                    .ToListAsync(stoppingToken);

                                foreach (var draft in draftAnswers)
                                {
                                    var subtask = await _context.Subtasks.FindAsync(draft.SubtaskID);
                                    if (subtask == null) continue;

                                    string submittedAnswer = draft.AnswerText;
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
                                        }
                                    }

                                    var newAnswer = new StudentAnswer
                                    {
                                        StudentID = attempt.StudentID,
                                        STEMTestingActivityID = attempt.STEMTestingActivityID,
                                        SubtaskID = subtask.IDSubtask,
                                        AnswerText = submittedAnswer,
                                        IsCorrect = isCorrect,
                                        PointsEarned = pointsEarned,
                                        AttemptID = attempt.IDAttempt
                                    };

                                    _context.StudentAnswers.Add(newAnswer);
                                    answers.Add(newAnswer); // Add to local list for scoring below
                                }

                                // Optionally clean up draft answers
                                _context.StudentDraftAnswers.RemoveRange(draftAnswers);
                            }

                            // Score all answers
                            decimal totalScore = 0m;
                            int totalSubtasks = answers.Count;

                            foreach (var answer in answers)
                            {
                                if (answer.AnswerText == null || answer.Subtask == null)
                                    continue;

                                // Only re-score if PointsEarned hasn't been calculated already
                                if (answer.PointsEarned == 0)
                                {
                                    bool isCorrect = false;
                                    decimal pointsEarned = 0m;

                                    if (decimal.TryParse(answer.AnswerText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal studentAnswer))
                                    {
                                        decimal margin = Math.Round((answer.Subtask.DeviationInterval / 100m) * answer.Subtask.CorrectSolution, 6);
                                        decimal minAcceptable = Math.Round(answer.Subtask.CorrectSolution - margin, 6);
                                        decimal maxAcceptable = Math.Round(answer.Subtask.CorrectSolution + margin, 6);
                                        studentAnswer = Math.Round(studentAnswer, 6);

                                        if (studentAnswer >= minAcceptable && studentAnswer <= maxAcceptable)
                                        {
                                            isCorrect = true;
                                            pointsEarned = answer.Subtask.Points;
                                        }
                                    }

                                    answer.IsCorrect = isCorrect;
                                    answer.PointsEarned = pointsEarned;
                                }

                                totalScore += answer.PointsEarned ?? 0m;
                            }

                            attempt.Score = totalSubtasks > 0 ? totalScore : 0m;
                            attempt.IsSubmitted = true;

                            // Reset password validation
                            var activeTest = await _context.ActiveTestInstances
                                .FirstOrDefaultAsync(a => a.StudentID == attempt.StudentID &&
                                                          a.STEMTestingActivityID == attempt.STEMTestingActivityID, stoppingToken);

                            if (activeTest != null)
                            {
                                activeTest.PasswordValidated = false;
                                _context.Update(activeTest);
                            }

                            await _fuzzyStatService.UpdateFuzzyStatsAsync(attempt.StudentID, attempt.STEMTestingActivityID);
                        }

                        await _context.SaveChangesAsync(stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while processing expired test submissions.");
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); // Runs every minute
            }
        }
    }
}
