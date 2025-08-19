namespace BlazorApp3.ViewModels
{
    public class TaskDeleteViewModel
    {
        public int IDTATask { get; set; }

        public string TaskName { get; set; }

        public string TaskText { get; set; }

        public string? ImagePath { get; set; } // For displaying the image if necessary

        public int STEMTestingActivityId { get; set; }
        public int ActivityId { get; set; }
        public int CourseId { get; set; }
        public int LearningModuleId { get; set; }
        public string SourceController { get; set; }
    }

}
