using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Models;

[Table("Users", Schema = "Activities")]
public partial class User
{
    [Key]
    [Column("IDUser")]
    [StringLength(15)]
    public string Iduser { get; set; } = null!;

    [Column(TypeName = "nvarchar(256)")]
    public string Password { get; set; } = null!;

    [Column("EMail")]
    [StringLength(35)]
    public string? Email { get; set; }

    [StringLength(25)]
    public string Ime { get; set; } = null!;

    [StringLength(30)]
    public string Prezime { get; set; } = null!;

    public bool? IsAdmin { get; set; }

    public bool? IsTeacher { get; set; }

    [InverseProperty("IdstudentNavigation")]
    public virtual Student? Student { get; set; }

    [InverseProperty("IdteacherNavigation")]
    public virtual Teacher? Teacher { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<UserInRole> UserInRoles { get; set; } = new List<UserInRole>();
}
