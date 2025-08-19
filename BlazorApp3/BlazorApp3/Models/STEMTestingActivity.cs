using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp3.Models
{
    [Table("STEMTestingActivity")]
    public class STEMTestingActivity
    {
        [Key]
        public int IDSTEMTestingActivity { get; set; }

        [ForeignKey("Activity")]
        public int ActivityID { get; set; } // Foreign key to Activity

        public int NumberOfTasks { get; set; }

        public int AttemptDuration { get; set; }

        public int NumberOfAttempts { get; set; }

        public string? Password { get; set; }

        public string? Description { get; set; }

        public bool AllowViewResults { get; set; }

        // Navigation property
        public Activity Activity { get; set; } // Navigation property to Activity

        public ICollection<TATasks> TATasks { get; set; }
    }
}
