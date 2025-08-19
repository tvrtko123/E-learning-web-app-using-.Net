namespace BlazorApp3.ViewModels
{
    public class SubtaskIndexViewModel
    {
        public int TaskId { get; set; }
        public string TaskText { get; set; }
        public string? TaskName { get; set; }
        public List<SubtaskViewModel> Subtasks { get; set; }
        public int STEMTestingActivityId { get; set; }
        public int ActivityId { get; set; }
        public int CourseId { get; set; }
        public int LearningModuleId { get; set; }
        public string SourceController { get; set; }
    }

    public class SubtaskViewModel
    {
        public int IDSubtask { get; set; }
        public int SubtaskRank { get; set; }
        public string SubtaskText { get; set; }
        public decimal CorrectSolution { get; set; }
        public decimal DeviationInterval { get; set; }
        public decimal Points { get; set; }
        public bool FinalSolution { get; set; }
    }

}
