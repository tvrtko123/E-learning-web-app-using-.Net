using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp3.Models;

[Table("Sex", Schema = "Activities")]
public partial class Sex
{
    [Key]
    [Column("IDSex")]
    public int Idsex { get; set; }

    [StringLength(15)]
    public string Spol { get; set; } = null!;

    [InverseProperty("Sex")]
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
