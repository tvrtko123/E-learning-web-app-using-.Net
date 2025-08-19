using BlazorApp3.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp3.Models;

[Table("LMLearningOutcomes", Schema = "Activities")]
public partial class LMLearningOutcome
{
    [Key]
    [Column("IDLMLearningOutcomes")]
    public int IdlmLearningOutcomes { get; set; }

    [StringLength(300)]
    public string LearningOutcome { get; set; } = null!;

    [Column("LMID")]
    public int Lmid { get; set; }

    public int RankLO { get; set; }

    [ForeignKey("Lmid")]
    [InverseProperty("LMLearningOutcomes")]
    public virtual LearningModule LearningModule { get; set; } = null!;

    [InverseProperty("LmLearningOutcome")]
    public virtual ICollection<ConceptsLMLearningOutcome> ConceptsLMLearningOutcomes { get; set; } = new List<ConceptsLMLearningOutcome>();
}
