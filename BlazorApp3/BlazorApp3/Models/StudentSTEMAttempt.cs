using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp3.Models
{
    [Table("StudentSTEMAttempts", Schema = "Activities")]
    public class StudentSTEMAttempt
    {
        [Key]
        public int IDAttempt { get; set; }

        [Required]
        [ForeignKey("User")]
        public string StudentID { get; set; }

        [Required]
        [ForeignKey("STEMTestingActivity")]
        public int STEMTestingActivityID { get; set; }

        [Required]
        public int AttemptNumber { get; set; }

        [Required]
        public decimal? Score { get; set; } = 0;

        [Required]
        public DateTime AttemptDate { get; set; } = DateTime.Now;

        public DateTime? StartTime { get; set; }

        public bool IsSubmitted { get; set; } = false;

        public decimal? TeacherScoreOverride { get; set; }

        [StringLength(255)]
        public string? TeacherComment { get; set; }

        // Navigation properties
        public User Student { get; set; }

        public STEMTestingActivity STEMTestingActivity { get; set; }

        public List<StudentAnswer> StudentAnswers { get; set; }
    }
}
