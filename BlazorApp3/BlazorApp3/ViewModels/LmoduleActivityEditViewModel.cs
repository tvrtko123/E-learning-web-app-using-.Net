using BlazorApp3.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp3.ViewModels
{
    public class LmoduleActivityEditViewModel
    {
        public int IdlmoduleActivity { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        public int ActivityTypeId { get; set; }

        public int? LearningEnvironmentId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime BeginDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Range(0, 100)]
        [DisplayFormat(DataFormatString = "{0:0.##}", ApplyFormatInEditMode = true)]
        public decimal? Points { get; set; }

        [Range(1, 10)]
        public int Rank { get; set; }

        [ValidateNever]
        public List<ActivityType> ActivityTypes { get; set; }
        [ValidateNever]
        public List<LearningEnvironment> LearningEnvironments { get; set; }
    }
}
