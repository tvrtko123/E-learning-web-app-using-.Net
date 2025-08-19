using BlazorApp3.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp3.Models;

[Table("LearningModuleConcepts", Schema = "Activities")]
public partial class LearningModuleConcept
{
    [Key]
    [Column("IDLearningModuleConcepts")]
    public int IdlearningModuleConcepts { get; set; }

    [StringLength(50)]
    public string ConceptName { get; set; } = null!;

    [Column("LMID")]
    public int Lmid { get; set; }

    [MaxLength(255)]
    public string? FileName { get; set; }

    [ForeignKey("Lmid")]
    [InverseProperty("LearningModuleConcepts")]
    public virtual LearningModule LearningModule { get; set; } = null!;

    [InverseProperty("LearningModuleConcept")]
    public virtual ICollection<ConceptsLMLearningOutcome> ConceptsLMLearningOutcomes { get; set; } = new List<ConceptsLMLearningOutcome>();

    [InverseProperty("LearningModuleConcept")]
    public virtual ICollection<SubtaskConcept> SubtaskConcepts { get; set; } = new List<SubtaskConcept>();

}
