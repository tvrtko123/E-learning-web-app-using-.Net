using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp3.ViewModels
{
    public class CourseEditViewModel
    {
        public int IDCourse { get; set; }

        [Required(ErrorMessage = "Naziv kolegija je obavezan.")]
        public required string CourseName { get; set; }

        public string? Description { get; set; }

        public DateTime? BeginDate { get; set; }

        [Required(ErrorMessage = "Morate odabrati barem jednog nastavnika.")]
        public List<string>? SelectedTeacherIds { get; set; } // Stores selected teachers

        public List<SelectListItem>? AllTeachers { get; set; } // List of all available teachers
    }

}
