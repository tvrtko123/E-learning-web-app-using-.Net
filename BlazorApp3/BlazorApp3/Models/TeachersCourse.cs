using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Models;

[Table("TeachersCourses", Schema = "Activities")]
public partial class TeachersCourse
{
    [Key]
    [Column("IDTeacherCourse")]
    public int IdteacherCourse { get; set; }

    [Column("TeacherID")]
    [StringLength(15)]
    public string TeacherId { get; set; } = null!;

    [Column("CourseID")]
    public int CourseId { get; set; }

    [ForeignKey("CourseId")]
    [InverseProperty("TeachersCourses")]
    public virtual Course Course { get; set; } = null!;

    [ForeignKey("TeacherId")]
    [InverseProperty("TeachersCourses")]
    public virtual Teacher Teacher { get; set; } = null!;
}
