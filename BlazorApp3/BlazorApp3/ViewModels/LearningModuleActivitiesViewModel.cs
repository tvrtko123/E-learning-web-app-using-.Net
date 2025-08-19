using BlazorApp3.Models;

namespace BlazorApp3.ViewModels
{
    public class LearningModuleActivitiesViewModel
    {
        public string LearningModuleName { get; set; }
        public string LearningModuleDescription { get; set; }
        public int LearningModuleId { get; set; }
        public int? CourseId { get; set; } // Nullable if a Course is not found
        public ICollection<LmoduleActivity> Activities { get; set; } // Change List to ICollection
    }
}
