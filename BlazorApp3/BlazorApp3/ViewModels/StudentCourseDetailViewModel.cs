namespace BlazorApp3.ViewModels
{
    public class StudentCourseDetailViewModel
    {
        public string CourseName { get; set; }
        public string StudentId { get; set; } = null!;
        public string StudentIme { get; set; } = null!;
        public string StudentPrezime { get; set; } = null!;
        public List<StudentActivityScoreViewModel> Activities { get; set; }
    }
}
