using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Models;

[Table("StudyProgramme", Schema = "Activities")]
public partial class StudyProgramme
{
    [Key]
    [Column("IDStudyProgramme")]
    public int IdstudyProgramme { get; set; }

    [StringLength(50)]
    public string StudijskiProgram { get; set; } = null!;

    [Column("StudyProgrammeTypeID")]
    public int StudyProgrammeTypeId { get; set; }

    [InverseProperty("StudyProgramme")]
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    [ForeignKey("StudyProgrammeTypeId")]
    [InverseProperty("StudyProgrammes")]
    public virtual StudyProgrammeType StudyProgrammeType { get; set; } = null!;
}
