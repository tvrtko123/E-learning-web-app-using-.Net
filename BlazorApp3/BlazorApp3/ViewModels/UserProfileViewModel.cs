using System.ComponentModel.DataAnnotations;

namespace BlazorApp3.ViewModels
{
    public class UserProfileViewModel
    {
        // Display-only fields
        public string Username { get; set; }
        public string Email { get; set; }

        // Change password fields
        [DataType(DataType.Password)]
        [Required]
        public string CurrentPassword { get; set; }

        [DataType(DataType.Password)]
        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Required]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }
    }

}
