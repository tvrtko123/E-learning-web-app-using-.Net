using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Models;

[Table("LModuleActivity", Schema = "Activities")]
public partial class LmoduleActivity
{
    [Key]
    [Column("IDLModuleActivity")]
    public int IdlmoduleActivity { get; set; }

    [Column("LearningModuleID")]
    public int LearningModuleId { get; set; }

    [Column("ActivityID")]
    public int ActivityId { get; set; }

    public int Rank { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime BeginDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EndDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Points { get; set; }

    [Column("WeightForLM", TypeName = "decimal(18, 4)")]
    public decimal? WeightForLm { get; set; }

    [StringLength(30)]
    public string? DisplayName { get; set; }

    [ForeignKey("ActivityId")]
    [InverseProperty("LmoduleActivities")]
    public virtual Activity Activity { get; set; } = null!; 
   
    [ForeignKey("LearningModuleId")]
    [InverseProperty("LmoduleActivities")]
    public virtual LearningModule LearningModule { get; set; } = null!;
}
