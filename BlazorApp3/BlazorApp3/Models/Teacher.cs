using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Models;

[Table("Teachers", Schema = "Activities")]
public partial class Teacher
{
    [Key]
    [Column("IDTeacher")]
    [StringLength(15)]
    public string Idteacher { get; set; } = null!;

    [StringLength(20)]
    public string Ime { get; set; } = null!;

    [StringLength(30)]
    public string Prezime { get; set; } = null!;

    [ForeignKey("Idteacher")]
    [InverseProperty("Teacher")]
    public virtual User IdteacherNavigation { get; set; } = null!;

    [InverseProperty("Teacher")]
    public virtual ICollection<TeachersCourse> TeachersCourses { get; set; } = new List<TeachersCourse>();
}
