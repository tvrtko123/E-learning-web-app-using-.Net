using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp3.Models
{
    [Table("STEMStudentFuzzyConceptStats", Schema = "Activities")]
    public class STEMStudentFuzzyConceptStat
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(15)]
        public string StudentId { get; set; } = null!;

        [Required]
        public int StemTestingActivityId { get; set; }

        [Required]
        public int ConceptId { get; set; }

        [Required]
        public int X1CorrectCount { get; set; }

        [Required]
        public int X1TotalCount { get; set; }

        [Required]
        public int X2TaskCount { get; set; }

        [Required]
        public int X2TotalCount { get; set; }

        [Required]
        public DateTime LastUpdated { get; set; }

        [ForeignKey(nameof(StudentId))]
        public virtual Student Student { get; set; } = null!;

        [ForeignKey(nameof(StemTestingActivityId))]
        public virtual STEMTestingActivity StemTestingActivity { get; set; } = null!;

        [ForeignKey(nameof(ConceptId))]
        public virtual LearningModuleConcept Concept { get; set; } = null!;
    }
}
