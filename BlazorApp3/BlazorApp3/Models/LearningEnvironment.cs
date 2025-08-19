using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Models;

[Table("LearningEnvironment", Schema = "Activities")]
public partial class LearningEnvironment
{
    [Key]
    [Column("IDLearningEnvironment")]
    public int IdlearningEnvironment { get; set; }

    [StringLength(15)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "text")]
    public string? Logo { get; set; }

    [Column(TypeName = "text")]
    public string? Link { get; set; }

    [InverseProperty("LearningEnvironment")]
    public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();
}
