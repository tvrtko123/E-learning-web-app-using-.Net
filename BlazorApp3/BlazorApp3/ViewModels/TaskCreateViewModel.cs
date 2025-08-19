using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace BlazorApp3.ViewModels
{
    public class TaskCreateViewModel
    {
        [Required(ErrorMessage = "Task Name is required.")]
        [StringLength(50, ErrorMessage = "Task Name cannot exceed 50 characters.")]
        public string TaskName { get; set; }

        [Required(ErrorMessage = "Task Text is required.")]
        public string TaskText { get; set; }

        [Display(Name = "Figure (Image)")]
        public IFormFile? Image { get; set; }

        //[Required(ErrorMessage = "Please specify if the task is active.")]
        public bool ActiveTask { get; set; }
    }
}
