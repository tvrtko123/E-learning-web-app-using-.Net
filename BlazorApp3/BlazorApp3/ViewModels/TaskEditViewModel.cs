using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp3.ViewModels
{
    public class TaskEditViewModel
    {
        public int IDTATask { get; set; } // Primary key for TATasks

        public int STEMTestingActivityId { get; set; }
        public int ActivityId { get; set; }
        public int CourseId { get; set; }
        public int LearningModuleId { get; set; }
        public string SourceController { get; set; }

        [Required]
        [Display(Name = "Task Name")]
        public string TaskName { get; set; }

        [Required]
        [Display(Name = "Task Text")]
        public string TaskText { get; set; }

        [Display(Name = "Current Image")]
        public string? ImagePath { get; set; } // Path to the existing image

        [Display(Name = "New Image")]
        public IFormFile? Image { get; set; } // For uploading a new image
        public bool ActiveTask { get; set; }  // <--- Dodaj ovo
    }
}
