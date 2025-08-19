using BlazorApp3.Models;

namespace BlazorApp3.ViewModels
{
    public class ViewResultsViewModel
    {
        public StudentSTEMAttempt Attempt { get; set; }
        public ICollection<StudentAnswer> StudentAnswers { get; set; }

        public int ActivityId { get; set; }
        public int CourseId { get; set; }
        public int LearningModuleId { get; set; }
    }

}
