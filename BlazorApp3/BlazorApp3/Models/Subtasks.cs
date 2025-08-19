using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp3.Models
{
    [Table("Subtasks", Schema = "Activities")]
    public class Subtask
    {
        public int IDSubtask { get; set; }

        public int TaskID { get; set; } // Foreign Key to Task

        public int SubtaskRank { get; set; }

        public string SubtaskText { get; set; }

        public decimal CorrectSolution { get; set; }

        public decimal DeviationInterval { get; set; }

        public decimal Points { get; set; }

        public bool FinalSolution { get; set; }

        public string? Unit { get; set; } // Optional

        // Navigation property to Task
        public Tasks Task { get; set; }

        public virtual ICollection<SubtaskConcept> SubtaskConcepts { get; set; } = new List<SubtaskConcept>();
    }

}
