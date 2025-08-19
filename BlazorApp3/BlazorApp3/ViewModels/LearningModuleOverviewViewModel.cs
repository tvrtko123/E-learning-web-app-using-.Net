using BlazorApp3.Models;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp3.ViewModels
{
    public class LearningModuleOverviewViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = "";

        public List<LearningModuleDetailsViewModel> LearningModules { get; set; } = new();
    }

    public class LearningModuleDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }

        public List<Activity> Activities { get; set; } = new();
        public List<LearningModuleConcept> Concepts { get; set; } = new();
    }
}
