using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Models;

[Table("CourseLModule", Schema = "Activities")]
public partial class CourseLmodule
{
    [Key]
    [Column("IDCourseLModule")]
    public int IdcourseLmodule { get; set; }

    [Column("CourseID")]
    public int CourseId { get; set; }

    [Column("LearningModuleID")]
    public int LearningModuleId { get; set; }

    public int Rank { get; set; }

    public bool ActiveLink { get; set; }

    [ForeignKey("CourseId")]
    [InverseProperty("CourseLmodules")]
    public virtual Course Course { get; set; } = null!;

    [ForeignKey("LearningModuleId")]
    [InverseProperty("CourseLmodules")]
    public virtual LearningModule LearningModule { get; set; } = null!;
}
