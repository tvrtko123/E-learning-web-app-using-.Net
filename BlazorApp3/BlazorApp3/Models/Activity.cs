using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Models;

/// <summary>
/// Aktivnost se klasificira u jednu od 5 skupina, ovisno o tome što joj pridružujemo:
/// 1. Učenje - modul sadržaja (ContentModule)
/// 2. Testiranje - provjera znanja
/// 3. Nastavna aktivnost (LearningActivity) - alati
/// 4. Pomoćna aktivnost - resurs (dokument, slika,...) 
/// 5. Aktivnost odluke (mogućnost odabira alata ili suradnika) - način grupiranja/rangiranja alata
/// </summary>
[Table("Activities", Schema = "Activities")]
public partial class Activity
{
    [Key]
    [Column("IDActivity")]
    public int Idactivity { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Column("ActivityTypeID")]
    public int ActivityTypeId { get; set; }

    [Column(TypeName = "text")]
    public string? Description { get; set; }

    [Column("LearningEnvironmentID")]
    public int? LearningEnvironmentId { get; set; }

    [ForeignKey("ActivityTypeId")]
    [InverseProperty("Activities")]
    [BindNever]
    public virtual ActivityType ActivityType { get; set; } = null!;

    [ForeignKey("LearningEnvironmentId")]
    [InverseProperty("Activities")]
    [BindNever]
    public virtual LearningEnvironment? LearningEnvironment { get; set; }

    [ForeignKey("ActivityID ")]
    [InverseProperty("Activity")]
    public STEMTestingActivity STEMTestingActivity { get; set; }

    [InverseProperty("Activity")]
    public virtual ICollection<LmoduleActivity> LmoduleActivities { get; set; } = new List<LmoduleActivity>();
}
