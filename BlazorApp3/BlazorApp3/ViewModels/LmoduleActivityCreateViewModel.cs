using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp3.ViewModels
{
    public class LmoduleActivityCreateViewModel
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Activity Type")]
        public int ActivityTypeId { get; set; }

        [Required]
        [Display(Name = "Learning Environment")]
        public int LearningEnvironmentId { get; set; }

        // Fields for LmoduleActivity table
        [Required]
        [Display(Name = "Learning Module")]
        public int LearningModuleId { get; set; } // FK to LearningModule table

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Begin Date")]
        public DateTime BeginDate { get; set; } = DateTime.Today;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "End Date")] 
        public DateTime EndDate { get; set; } = DateTime.Today;

        [Range(0, 100)]
        [DisplayFormat(DataFormatString = "{0:0.##}", ApplyFormatInEditMode = true)]
        public decimal? Points { get; set; }

        [Required]
        [Range(1, 10)]
        public int Rank { get; set; }

        // Dropdowns to list activity types and learning environments
        [ValidateNever]
        public List<BlazorApp3.Models.ActivityType> ActivityTypes { get; set; }
        [ValidateNever]
        public List<BlazorApp3.Models.LearningEnvironment> LearningEnvironments { get; set; }
    }
}
