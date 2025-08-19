using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp3.Models;

[Table("SubtaskConcepts", Schema = "Activities")]
public class SubtaskConcept
{
    [Key]
    public int IDSubtaskConcept { get; set; }

    [ForeignKey("LearningModuleConcept")]
    public int LMConceptID { get; set; }

    [ForeignKey("Subtask")]
    public int SubtaskID { get; set; }

    public virtual LearningModuleConcept LearningModuleConcept { get; set; } = null!;
    public virtual Subtask Subtask { get; set; } = null!;
}
