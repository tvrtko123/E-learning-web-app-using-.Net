using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Models;

[Table("UserRoles", Schema = "Activities")]
public partial class UserRole
{
    [Key]
    [Column("IDRole")]
    public int Idrole { get; set; }

    [StringLength(15)]
    public string Name { get; set; } = null!;

    [InverseProperty("Role")]
    public virtual ICollection<UserInRole> UserInRoles { get; set; } = new List<UserInRole>();
}
