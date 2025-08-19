using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Models;

[Table("Courses", Schema = "Activities")]
public partial class Course
{
    [Key]
    [Column("IDCourse")]
    public int Idcourse { get; set; }

    [Required(ErrorMessage = "Naziv kolegija je obavezan.")]
    public string CourseName { get; set; } = null!;

    [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy. HH:mm}", ApplyFormatInEditMode = true)]
    [DataType(DataType.Text)] // Or DateTime
    public DateTime? BeginDate { get; set; }

    [Column(TypeName = "text")]
    public string? Description { get; set; }

    [Column(TypeName = "text")]
    public string? Shema { get; set; }

    [Column(TypeName = "text")]
    public string? LearningOutcomes { get; set; }

    [StringLength(10)]
    public string? CourseShortName { get; set; }

    [InverseProperty("Course")]
    public virtual ICollection<CourseLmodule> CourseLmodules { get; set; } = [];

    [InverseProperty("Course")]
    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = [];

    [InverseProperty("Course")]
    public virtual ICollection<TeachersCourse> TeachersCourses { get; set; } = [];
}
