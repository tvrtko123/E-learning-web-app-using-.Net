namespace BlazorApp3.ViewModels
{
    public class SubtaskDeleteViewModel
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
    }

}
