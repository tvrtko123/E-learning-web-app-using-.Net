using System.ComponentModel.DataAnnotations;

namespace BlazorApp3.ViewModels
{
    public class LearningModuleEditViewModel
    {
        public int IdlearningModule { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public string? LearningOutcomes { get; set; }

        public string? ShemaLm { get; set; }

        public int CourseId { get; set; }
        public string SourceController { get; set; } = null!;

        public int Rank { get; set; }

        public bool ActiveLink { get; set; }
    }
}
