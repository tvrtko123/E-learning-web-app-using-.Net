using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Models;

[Table("ActivityType", Schema = "Activities")]
public partial class ActivityType
{
    [Key]
    [Column("IDActivityType")]
    public int IdactivityType { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public bool Active { get; set; }

    [InverseProperty("ActivityType")]
    public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();
}
