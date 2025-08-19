using BlazorApp3.Data;
using BlazorApp3.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Services
{
    public interface IStudentFuzzyStatService
    {
        Task UpdateFuzzyStatsAsync(string studentId, int activityId);
        Task UpdateFuzzyConceptStatsAsync(string studentId, int activityId, int conceptId);
    }

    public class StudentFuzzyStatService : IStudentFuzzyStatService
    {
        private readonly ApplicationDbContext _context;

        public StudentFuzzyStatService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task UpdateFuzzyStatsAsync(string studentId, int activityId)
        {
            try
            {
                var answers = await _context.StudentAnswers
                    .Include(a => a.Subtask)
                    .Include(a => a.StudentSTEMAttempt)
                    .Where(a => a.StudentID == studentId &&
                                a.StudentSTEMAttempt.STEMTestingActivityID == activityId &&
                                a.StudentSTEMAttempt.IsSubmitted &&
                                a.Subtask != null)
                    .ToListAsync();

                if (!answers.Any()) return;

                int x1Correct = answers.Count(a => !a.Subtask.FinalSolution && (a.IsCorrect ?? false));
                int x1Total = answers.Count(a => !a.Subtask.FinalSolution);
                int x2TaskCount = answers
                    .Select(a => a.Subtask.TaskID)
                    .Distinct()
                    .Count();

                var existing = await _context.STEMStudentFuzzyStats
                    .FirstOrDefaultAsync(s => s.StudentId == studentId && s.StemTestingActivityId == activityId);

                if (existing != null)
                {
                    existing.X1CorrectCount = x1Correct;
                    existing.X1TotalCount = x1Total;
                    existing.X2TaskCount = x2TaskCount;
                    existing.LastUpdated = DateTime.UtcNow;
                    _context.Update(existing);
                }
                else
                {
                    var stat = new STEMStudentFuzzyStat
                    {
                        StudentId = studentId,
                        StemTestingActivityId = activityId,
                        X1CorrectCount = x1Correct,
                        X1TotalCount = x1Total,
                        X2TaskCount = x2TaskCount,
                        LastUpdated = DateTime.UtcNow
                    };
                    await _context.STEMStudentFuzzyStats.AddAsync(stat);
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"[DEBUG] FuzzyStats error for student: {studentId}, activity: {activityId}", ex);
            }
        }

        public async Task UpdateFuzzyConceptStatsAsync(string studentId, int stemTestingActivityId, int conceptId)
        {
            try
            {
                // Dohvat svih odgovora studenta za određeni koncept u toj aktivnosti
                var answers = await _context.StudentAnswers
                    .Include(a => a.Subtask)
                    .Include(a => a.StudentSTEMAttempt)
                    .Where(a => a.StudentID == studentId &&
                                a.StudentSTEMAttempt.STEMTestingActivityID == stemTestingActivityId &&
                                a.StudentSTEMAttempt.IsSubmitted &&
                                a.Subtask != null &&
                                !a.Subtask.FinalSolution &&
                                a.Subtask.SubtaskConcepts.Any(sc => sc.LMConceptID == conceptId))
                    .ToListAsync();

                if (!answers.Any()) return;

                int x1Correct = answers.Count(a => a.IsCorrect ?? false);
                int x1Total = answers.Count();
                int x2TaskCount = x1Total; // broj rješenih podzadataka za koncept = x1Total

                // x2max = broj dostupnih podzadataka u aktivnosti koji pripadaju tom konceptu
                int x2Total = await _context.Subtasks
                    .Where(st =>
                        !st.FinalSolution &&
                        st.SubtaskConcepts.Any(sc => sc.LMConceptID == conceptId) &&
                        _context.TATasks.Any(ta => ta.STEMTA_ID == stemTestingActivityId && ta.TaskID == st.TaskID))
                    .CountAsync();

                var existing = await _context.STEMStudentFuzzyConceptStats
                    .FirstOrDefaultAsync(s => s.StudentId == studentId &&
                                              s.StemTestingActivityId == stemTestingActivityId &&
                                              s.ConceptId == conceptId);

                if (existing != null)
                {
                    existing.X1CorrectCount = x1Correct;
                    existing.X1TotalCount = x1Total;
                    existing.X2TaskCount = x2TaskCount;
                    existing.X2TotalCount = x2Total;
                    existing.LastUpdated = DateTime.UtcNow;
                    _context.Update(existing);
                }
                else
                {
                    var stat = new STEMStudentFuzzyConceptStat
                    {
                        StudentId = studentId,
                        StemTestingActivityId = stemTestingActivityId,
                        ConceptId = conceptId,
                        X1CorrectCount = x1Correct,
                        X1TotalCount = x1Total,
                        X2TaskCount = x2TaskCount,
                        X2TotalCount = x2Total,
                        LastUpdated = DateTime.UtcNow
                    };
                    await _context.STEMStudentFuzzyConceptStats.AddAsync(stat);
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"[DEBUG] FuzzyConceptStats error for student: {studentId}, activity: {stemTestingActivityId}, concept: {conceptId}", ex);
            }
        }
    }
}
