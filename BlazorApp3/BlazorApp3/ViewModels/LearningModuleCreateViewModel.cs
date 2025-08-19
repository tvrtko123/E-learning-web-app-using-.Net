namespace BlazorApp3.ViewModels
{
    public class LearningModuleCreateViewModel
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? LearningOutcomes { get; set; }
        public string? ShemaLm { get; set; }

        // Additional fields for CourseLmodule
        public int Rank { get; set; } = 1;  // Default value
        public bool ActiveLink { get; set; } = true;

        public int CourseId { get; set; } // Needed to link the module to a course
    }
}
