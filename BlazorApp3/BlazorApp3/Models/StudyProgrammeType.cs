using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Models;

[Table("StudyProgrammeTypes", Schema = "Activities")]
public partial class StudyProgrammeType
{
    [Key]
    [Column("IDStudyProgrammeType")]
    public int IdstudyProgrammeType { get; set; }

    [StringLength(50)]
    public string TipStudijskogPrograma { get; set; } = null!;

    [InverseProperty("StudyProgrammeType")]
    public virtual ICollection<StudyProgramme> StudyProgrammes { get; set; } = new List<StudyProgramme>();
}
