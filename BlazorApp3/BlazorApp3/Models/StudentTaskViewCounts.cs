using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp3.Models
{
    [Table("StudentTaskViewCounts", Schema = "Activities")]
    public class StudentTaskViewCount
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(15)]
        public string Idstudent { get; set; }

        [Required]
        public int TaskID { get; set; }

        public int ViewCount { get; set; } = 0;

        [ForeignKey("Idstudent")]
        public Student Student { get; set; }

        [ForeignKey("TaskID")]
        public Tasks Task { get; set; }
    }
}
