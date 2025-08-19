using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Models;

[Table("StudentCourse", Schema = "Activities")]
public partial class StudentCourse
{
    [Key]
    [Column("IDStudentCourse")]
    public int IdstudentCourse { get; set; }

    [Column("StudentID")]
    [StringLength(15)]
    public string StudentId { get; set; } = null!;

    [Column("CourseID")]
    public int CourseId { get; set; }

    [ForeignKey("CourseId")]
    [InverseProperty("StudentCourses")]
    public virtual Course Course { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("StudentCourses")]
    public virtual Student Student { get; set; } = null!;
}
