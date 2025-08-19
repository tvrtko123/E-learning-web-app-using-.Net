using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Models;

[Table("UserInRoles", Schema = "Activities")]
public partial class UserInRole
{
    [Key]
    [Column("IDUserInRoles")]
    public int IduserInRoles { get; set; }

    [Column("UserID")]
    [StringLength(15)]
    public string UserId { get; set; } = null!;

    [Column("RoleID")]
    public int RoleId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Created { get; set; }

    [ForeignKey("RoleId")]
    [InverseProperty("UserInRoles")]
    public virtual UserRole Role { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("UserInRoles")]
    public virtual User User { get; set; } = null!;
}
