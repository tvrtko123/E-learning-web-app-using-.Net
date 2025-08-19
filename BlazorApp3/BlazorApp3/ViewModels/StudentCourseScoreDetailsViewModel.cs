namespace BlazorApp3.ViewModels
{
    public class StudentCourseScoreDetailsViewModel
    {
        public string StudentId { get; set; } = null!;
        public int CourseId { get; set; }
        public string CourseName { get; set; } = null!;
        public List<StudentActivityScoreViewModel> ActivityScores { get; set; } = new();
        public decimal TotalScore { get; set; }
    }
}
