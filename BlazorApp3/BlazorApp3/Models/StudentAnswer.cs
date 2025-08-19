using BlazorApp3.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp3.Models
{
    [Table("StudentAnswers", Schema = "Activities")]
    public class StudentAnswer
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string StudentID { get; set; }

        [Required]
        public int STEMTestingActivityID { get; set; }

        [Required]
        public int SubtaskID { get; set; }

        public string? AnswerText { get; set; }

        public bool? IsCorrect { get; set; }  // Nullable so it can be graded later

        public decimal? PointsEarned { get; set; }  // Nullable initially

        public decimal? TeacherPointsOverride { get; set; }

        public bool? TeacherMarkCorrect { get; set; }

        [StringLength(255)]
        public string? TeacherComment { get; set; }


        [ForeignKey("AttemptID")]
        public int AttemptID { get; set; }

        // Navigation properties
        [ForeignKey("StudentID")]
        public User Student { get; set; }

        [ForeignKey("STEMTestingActivityID")]
        public STEMTestingActivity STEMTestingActivity { get; set; }

        [ForeignKey("SubtaskID")]
        public Subtask Subtask { get; set; }

        
        public StudentSTEMAttempt StudentSTEMAttempt { get; set; }

    }
}
