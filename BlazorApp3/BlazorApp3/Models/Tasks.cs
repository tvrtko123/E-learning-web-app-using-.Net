using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp3.Models
{
    [Table("Tasks", Schema = "Activities")]
    public class Tasks
    {
        [Key]
        public int IDTask { get; set; }

        [StringLength(50)]
        public string? TaskName { get; set; } // Nullable

        [Required]
        public string TaskText { get; set; } // Required

        [StringLength(50)]
        public string? FigureName { get; set; } // Nullable

        [Required]
        public bool ActiveTask { get; set; } = false; // Default false

        // Navigation property for TATasks
        public ICollection<TATasks> TATasks { get; set; }

        public ICollection<Subtask> Subtasks { get; set; } = new List<Subtask>();
    }
}
