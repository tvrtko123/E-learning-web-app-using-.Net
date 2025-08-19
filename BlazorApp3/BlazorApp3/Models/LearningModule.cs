using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Models;

[Table("LearningModule", Schema = "Activities")]
public partial class LearningModule
{
    [Key]
    [Column("IDLearningModule")]
    public int IdlearningModule { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "text")]
    public string? Description { get; set; }

    [Column(TypeName = "text")]
    public string? LearningOutcomes { get; set; }

    [Column("ShemaLM", TypeName = "text")]
    public string? ShemaLm { get; set; }

    [InverseProperty("LearningModule")]
    public virtual ICollection<CourseLmodule> CourseLmodules { get; set; } = new List<CourseLmodule>();

    [InverseProperty("LearningModule")]
    public virtual ICollection<LmoduleActivity> LmoduleActivities { get; set; } = new List<LmoduleActivity>();

    [InverseProperty("LearningModule")]
    public virtual ICollection<LMLearningOutcome> LMLearningOutcomes { get; set; } = new List<LMLearningOutcome>();

    [InverseProperty("LearningModule")]
    public virtual ICollection<LearningModuleConcept> LearningModuleConcepts { get; set; } = new List<LearningModuleConcept>();
}
