using BlazorApp3.Models;

namespace BlazorApp3.ViewModels
{
    public class SubtaskConceptIndexViewModel
    {
        public int SubtaskId { get; set; }
        public int TaskId { get; set; }
        public int STEMTestingActivityId { get; set; }
        public int ActivityId { get; set; }
        public int CourseId { get; set; }
        public int LearningModuleId { get; set; }
        public string SubtaskText { get; set; } = string.Empty;
        public List<SubtaskConcept> Concepts { get; set; } = new List<SubtaskConcept>();
    }

}
