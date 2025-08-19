namespace BlazorApp3.ViewModels
{
    public class StudentDetailsViewModel
    {
        public string Iduser { get; set; } = null!;
        public string Ime { get; set; } = null!;
        public string Prezime { get; set; } = null!;
        public string Sex { get; set; } = null!;
        public string StudyProgramme { get; set; } = null!;
        public string Email { get; set; } = null!;
        public List<string> EnrolledCourseNames { get; set; } = [];
    }
}
