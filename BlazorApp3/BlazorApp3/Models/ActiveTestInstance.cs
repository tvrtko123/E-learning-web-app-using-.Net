using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp3.Models
{
    [Table("ActiveTestInstances", Schema = "Activities")]
    public class ActiveTestInstance
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string StudentID { get; set; } // Student who started the test

        [Required]
        public int STEMTestingActivityID { get; set; } // Associated Testing Activity

        [Required]
        public DateTime StartTime { get; set; } // When the test started

        [Required]
        public string TestStateJson { get; set; } // Stores the entire test state in JSON format

        public bool PasswordValidated { get; set; }
    }
}
