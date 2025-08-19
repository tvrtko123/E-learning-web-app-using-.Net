using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp3.Models;

[Table("ConceptsLMLearningOutcomes", Schema = "Activities")]
public partial class ConceptsLMLearningOutcome
{
    [Key]
    [Column("IDConceptsLMLearningOutcomes")]
    public int IdconceptsLMLearningOutcomes { get; set; }

    [Required(ErrorMessage = "Ponder je obavezan.")]
    [Column(TypeName = "decimal(5, 2)")]
    public decimal PonderLo { get; set; }

    [Column("LMConceptID")]
    public int LmConceptId { get; set; }

    [Column("LMLearningOutcomeID")]
    public int LmLearningOutcomeId { get; set; }

    [ForeignKey("LmConceptId")]
    [InverseProperty("ConceptsLMLearningOutcomes")]
    public virtual LearningModuleConcept LearningModuleConcept { get; set; } = null!;

    [ForeignKey("LmLearningOutcomeId")]
    [InverseProperty("ConceptsLMLearningOutcomes")]
    public virtual LMLearningOutcome LmLearningOutcome { get; set; } = null!;
}
