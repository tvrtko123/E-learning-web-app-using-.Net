namespace BlazorApp3.ViewModels
{
    public class StudentReviewPostModel
    {
        public int AttemptID { get; set; }
        public decimal? TeacherScoreOverride { get; set; }
        public string? TeacherComment { get; set; }

        public int ActivityId { get; set; }
        public int CourseId { get; set; }
        public int LearningModuleId { get; set; }
        public string SourceController { get; set; }
        public string ReturnTo { get; set; }

        public List<StudentAnswerReviewModel> Answers { get; set; } = new List<StudentAnswerReviewModel>();
    }

    public class StudentAnswerReviewModel
    {
        public int ID { get; set; }
        public bool? TeacherMarkCorrect { get; set; }
        public decimal? TeacherPointsOverride { get; set; }
        public string? TeacherComment { get; set; }
    }

}
