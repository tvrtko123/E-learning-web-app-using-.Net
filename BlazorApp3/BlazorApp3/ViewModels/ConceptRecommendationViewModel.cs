namespace BlazorApp3.ViewModels
{
    public class ConceptRecommendationViewModel
    {
        public int ConceptId { get; set; }
        public string ConceptName { get; set; }
        public string? FileName { get; set; }
        public int AttemptsCorrect { get; set; }
        public int AttemptsTotal { get; set; }
        public decimal MasteryPercentage { get; set; }
        public string RecommendationText { get; set; }
        public string BarColor { get; set; } // red, yellow, blue, green
    }
}
