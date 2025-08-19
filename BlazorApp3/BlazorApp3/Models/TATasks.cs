using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp3.Models
{
    [Table("TATasks", Schema = "Activities")]
    public class TATasks
    {
        [Key]
        public int IDTATask { get; set; }

        [Required]
        public int STEMTA_ID { get; set; }

        [Required]
        public int TaskID { get; set; }

        // Navigation properties
        [ForeignKey("STEMTA_ID")]
        public STEMTestingActivity STEMTestingActivity { get; set; }

        [ForeignKey("TaskID")]
        public Tasks Task { get; set; }
    }
}
