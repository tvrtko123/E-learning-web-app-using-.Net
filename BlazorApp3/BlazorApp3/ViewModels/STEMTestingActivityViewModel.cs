using System.ComponentModel.DataAnnotations;

namespace BlazorApp3.ViewModels
{
    public class STEMTestingActivityViewModel
    {
        public int IDSTEMTestingActivity { get; set; } // Primary key for updates

        [Required]
        public int ActivityID { get; set; }  // This is the foreign key

        public int NumberOfTasks { get; set; }

        public int AttemptDuration { get; set; }

        public int NumberOfAttempts { get; set; }

        public string? Password { get; set; }

        public string? Description { get; set; }

        public bool AllowViewResults { get; set; }
    }

}
