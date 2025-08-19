using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Models;

[Table("Students", Schema = "Activities")]
public partial class Student
{
    [Key]
    [Column("IDStudent")]
    [StringLength(15)]
    public string Idstudent { get; set; } = null!;

    [StringLength(25)]
    public string Ime { get; set; } = null!;

    [StringLength(30)]
    public string Prezime { get; set; } = null!;

    [Column("SexID")]
    public int SexId { get; set; }

    [Column("StudyProgrammeID")]
    public int StudyProgrammeId { get; set; }

    [ForeignKey("Idstudent")]
    [InverseProperty("Student")]
    public virtual User IdstudentNavigation { get; set; } = null!;

    [ForeignKey("SexId")]
    [InverseProperty("Students")]
    public virtual Sex Sex { get; set; } = null!;

    [InverseProperty("Student")]
    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

    [ForeignKey("StudyProgrammeId")]
    [InverseProperty("Students")]
    public virtual StudyProgramme StudyProgramme { get; set; } = null!;
}
