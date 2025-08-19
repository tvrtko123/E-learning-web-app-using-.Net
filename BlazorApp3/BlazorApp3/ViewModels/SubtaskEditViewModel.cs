namespace BlazorApp3.ViewModels
{
    public class SubtaskEditViewModel
    {
        public int IDSubtask { get; set; }
        public int TaskId { get; set; }
        public int STEMTestingActivityId { get; set; }
        public int ActivityId { get; set; }
        public int CourseId { get; set; }
        public int LearningModuleId { get; set; }
        public string SourceController { get; set; }

        public int SubtaskRank { get; set; }
        public string SubtaskText { get; set; }
        public decimal CorrectSolution { get; set; }
        public decimal DeviationInterval { get; set; }
        public decimal Points { get; set; }
        public bool FinalSolution { get; set; }
        public string? Unit { get; set; }
    }

}
