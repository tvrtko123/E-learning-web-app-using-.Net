using BlazorApp3.Data;
using BlazorApp3.Models;
using BlazorApp3.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Services
{
    public class ConceptRecommendationService
    {
        private readonly ApplicationDbContext _context;

        public ConceptRecommendationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> GetYPValueAsync(string studentId, int stemTestingActivityId)
        {
            var stat = await _context.STEMStudentFuzzyStats
                .FirstOrDefaultAsync(s => s.StudentId == studentId && s.StemTestingActivityId == stemTestingActivityId);

            //if (stat == null) return null;

            // X1 = broj točnih, X1max = ukupno odgovorenih
            var x1 = stat.X1CorrectCount;
            var x1max = stat.X1TotalCount;

            // X2 = broj prikazanih taskova
            var x2 = stat.X2TaskCount;

            // X2max = broj taskova koji pripadaju toj aktivnosti
            var x2max = await _context.TATasks
                .Where(t => t.STEMTA_ID == stemTestingActivityId)
                .Select(t => t.TaskID)
                .Distinct()
                .CountAsync();

            // Izračun fuzzy vrijednosti i labela
            var (muX1, labelX1) = CalculateFuzzyAccuracy(x1, x1max);
            var (muX2, labelX2) = CalculateFuzzyOutputUlaz2(x2, x2max);
            var ypLabel = GetYpFuzzyLabel(labelX1, labelX2);

            // Fuzzy izlaz i membership
            var yp1 = GetMuYp(muX1, ypLabel) / 100m;
            var yp2 = GetMuYp(muX2, ypLabel) / 100m;

            var yp = CalculateYP(muX1, yp1, muX2, yp2);
            return yp;
        }

        public async Task<List<ConceptRecommendationViewModel>> GetConceptRecommendationsAsync(string studentId, int stemTestingActivityId)
        {
            var concepts = await _context.LearningModuleConcepts
                .Where(c => c.SubtaskConcepts.Any(sc => sc.Subtask.Task.TATasks.Any(ta => ta.STEMTA_ID == stemTestingActivityId)))
                .ToListAsync();

            var recommendations = new List<ConceptRecommendationViewModel>();

            foreach (var concept in concepts)
            {
                var stat = await _context.STEMStudentFuzzyConceptStats
                    .FirstOrDefaultAsync(s => s.StudentId == studentId
                                           && s.StemTestingActivityId == stemTestingActivityId
                                           && s.ConceptId == concept.IdlearningModuleConcepts);

                if (stat == null)
                    continue;

                var x2max = await _context.TATasks
                    .Where(ta => ta.STEMTA_ID == stemTestingActivityId)
                    .Where(ta => ta.Task.Subtasks.Any(st => st.SubtaskConcepts.Any(sc => sc.LMConceptID == concept.IdlearningModuleConcepts)))
                    .Select(ta => ta.TaskID)
                    .Distinct()
                    .CountAsync();

                var (muX1, labelX1) = CalculateFuzzyAccuracy(stat.X1CorrectCount, stat.X1TotalCount);
                var (muX2, labelX2) = CalculateFuzzyOutputUlaz2(stat.X2TaskCount, x2max);
                var ypLabel = GetYpFuzzyLabel(labelX1, labelX2);
                var yp1 = GetMuYp(muX1, ypLabel) / 100m;
                var yp2 = GetMuYp(muX2, ypLabel) / 100m;
                var yp = CalculateYP(muX1, yp1, muX2, yp2);

                var masteryPercentage = Math.Round(yp * 100, 1);
                var barColor = GetColor(yp);
                var recommendationText = GetRecommendationText(yp);

                recommendations.Add(new ConceptRecommendationViewModel
                {
                    ConceptId = concept.IdlearningModuleConcepts,
                    ConceptName = concept.ConceptName,
                    MasteryPercentage = masteryPercentage,
                    BarColor = barColor,
                    RecommendationText = recommendationText,
                    FileName = concept.FileName
                });
            }

            return recommendations;
        }

        // ULAZ 1 - Fuzzy točnost rješavanja
        public (decimal muX1, string label) CalculateFuzzyAccuracy(int correct, int total)
        {
            if (total == 0) return (0m, "Mx");

            decimal x = correct;
            decimal max = total;

            decimal X1 = 0.4m * max;
            decimal X2 = 0.5m * max;
            decimal X3 = 0.6m * max;
            decimal X4 = 0.7m * max;
            decimal X5 = 0.9m * max;

            decimal muX1 = 0;
            decimal Y11, Y21;
            string label = "";

            if (x <= X1)
            {
                muX1 = 1m;
                label = "Mx";
            }
            else if (x > X1 && x <= X2)
            {
                Y11 = (-x / (0.1m * max)) + 5;
                Y21 = (x / (0.2m * max)) - 2;
                muX1 = (Y21 >= Y11) ? Y11 : Y21;
                label = (Y21 >= Y11) ? "Mx" : "Sx";
            }
            else if (x > X2 && x < X3)
            {
                muX1 = (x / (0.2m * max)) - 2;
                label = "Sx";
            }
            else if (x >= X3 && x <= X4)
            {
                muX1 = 1m;
                label = "Sx";
            }
            else if (x > X4 && x < X5)
            {
                Y11 = (-x / (0.2m * max)) + 4.5m;
                Y21 = (x / (0.2m * max)) - 3.5m;
                muX1 = (Y21 >= Y11) ? Y11 : Y21;
                label = (Y21 >= Y11) ? "Sx" : "Vx";
            }
            else if (x >= X5)
            {
                muX1 = 1m;
                label = "Vx";
            }

            return (muX1, label);
        }

        // ULAZ 2 - Broj prikazanih različitih taskova (x2)
        private (decimal muX2, string label) CalculateFuzzyOutputUlaz2(int x2, int x2max)
        {
            if (x2max == 0) return (0m, "Mx");

            decimal x = x2;
            decimal max = x2max;

            decimal X1 = 0.2m * max;
            decimal X2 = 0.4m * max;
            decimal X3 = 0.7m * max;
            decimal X4 = 0.9m * max;

            decimal muX2= 0;
            decimal Y11, Y21;
            string label = "Mx";

            if (x <= X1)
            {
                muX2 = 1m;
                label = "Mx";
            }
            else if (x > X1 && x < X2)
            {
                Y11 = (-x / (0.2m * max)) + 2;
                Y21 = (x / (0.2m * max)) - 1;
                muX2 = (Y21 >= Y11) ? Y11 : Y21;
                label = (Y21 >= Y11) ? "Mx" : "Sx";
            }
            else if (x >= X2 && x <= X3)
            {
                muX2 = 1m;
                label = "Sx";
            }
            else if (x > X3 && x < X4)
            {
                Y11 = (-x / (0.2m * max)) + 4.5m;
                Y21 = (x / (0.2m * max)) - 3.5m;
                muX2 = (Y21 >= Y11) ? Y11 : Y21;
                label = (Y21 >= Y11) ? "Sx" : "Vx";
            }
            else if (x >= X4)
            {
                muX2 = 1m;
                label = "Vx";
            }

            return (muX2, label);
        }

        private string GetYpFuzzyLabel(string x1Label, string x2Label)
        {
            return (x1Label, x2Label) switch
            {
                ("Mx", "Mx") => "NyP",
                ("Sx", "Mx") => "PyP",
                ("Vx", "Mx") => "DyP",
                ("Mx", "Sx") => "PyP",
                ("Sx", "Sx") => "PyP",
                ("Vx", "Sx") => "DyP",
                ("Mx", "Vx") => "DyP",
                ("Sx", "Vx") => "DyP",
                ("Vx", "Vx") => "IyP",
                _ => "PyP" // default fallback
            };
        }
        private decimal GetMuYp(decimal muYp, string ypLabel)
        {
            switch (ypLabel)
            {
                case "NyP":
                    if (muYp <= 0.4m)
                        return 1;
                    else if (muYp <= 0.5m)
                        return (-muYp* 10m) + 50;
                    break;

                case "PyP":
                    if (muYp > 0.4m && muYp <= 0.55m)
                        return (muYp*15m) + 40.05m;
                    else if (muYp == 0.55m)
                        return 1;
                    else if (muYp > 0.55m && muYp <= 0.7m)
                        return (-muYp*15m) + 70.05m;
                    break;

                case "DyP":
                    if (muYp > 0.6m && muYp <= 0.75m)
                        return (muYp*15m) + 60m;
                    else if (muYp == 0.75m)
                        return 1;
                    else if (muYp > 0.75m && muYp <= 0.9m)
                        return (-muYp*15m) + 90m;
                    break;

                case "IyP":
                    if (muYp > 0.8m && muYp <= 0.9m)
                        return (muYp*10m) + 80m;
                    else if (muYp > 0.9m && muYp <= 1.0m)
                        return 1;
                    break;
            }

            return 0;
        }

        private decimal CalculateYP(decimal muYp1, decimal p1, decimal muYp2, decimal p2)
        {
            if ((muYp1 + muYp2) == 0)
                return 0;

            return ((muYp1 * p1) + (muYp2 * p2)) / (muYp1 + muYp2);
        }


        private string GetColor(decimal y)
        {
            if (y < 0.5m) return "red";
            if (y < 0.7m) return "yellow";
            if (y < 0.9m) return "blue";
            return "green";
        }

        private string GetRecommendationText(decimal y)
        {
            if (y < 0.5m)
            {
                return "Vaši dosadašnji rezultati ukazuju da niste na dovoljnoj razini usvojili koncepte... Predlažemo rad u paru i ponavljanje uz PDF materijale.";
            }
            else if (y < 0.7m)
            {
                return "Rezultati ukazuju da je potreban dodatni rad. Preporučujemo ponavljanje materijala i rješavanje dodatnih zadataka.";
            }
            else if (y < 0.9m)
            {
                return "Na prihvatljivoj ste razini. Možete dodatno vježbati ili prijeći na drugi skup zadataka.";
            }
            else
            {
                return "Čestitamo! Odlično ste savladali ovaj koncept. Nastavite tako!";
            }
        }
    }
}
