using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp3.Models
{
    [Table("StudentDraftAnswers", Schema = "Activities")]
    public class StudentDraftAnswer
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public int AttemptID { get; set; }

        [Required]
        public int SubtaskID { get; set; }

        public string? AnswerText { get; set; }

        [Required]
        public DateTime LastUpdated { get; set; }

        // Navigation properties (optional)
        [ForeignKey(nameof(AttemptID))]
        public StudentSTEMAttempt Attempt { get; set; }

        [ForeignKey(nameof(SubtaskID))]
        public Subtask Subtask { get; set; }
    }
}
