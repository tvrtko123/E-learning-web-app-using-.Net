using System.ComponentModel.DataAnnotations;

namespace BlazorApp3.ViewModels
{
    public class StudentEditViewModel
    {
        [Required(ErrorMessage = "ID korisnika je obavezan.")]
        [StringLength(15, ErrorMessage = "User ID može sadržavati maksimalno 15 znakova.")]
        public string Iduser { get; set; } = null!;

        [Required(ErrorMessage = "Ime je obavezno.")]
        [StringLength(25, ErrorMessage = "Ime može sadržavati maksimalno 25 znakova.")]
        public string Ime { get; set; } = null!;

        [Required(ErrorMessage = "Prezime je obavezno.")]
        [StringLength(30, ErrorMessage = "Prezime može sadržavati maksimalno 30 znakova.")]
        public string Prezime { get; set; } = null!;

        [Required(ErrorMessage = "Spol je obavezan.")]
        public int SexId { get; set; }

        [Required(ErrorMessage = "Studijski program je obavezan.")]
        public int StudyProgrammeId { get; set; }

        [EmailAddress(ErrorMessage = "Neispravan format.")]
        public string Email { get; set; } = null!;

        [StringLength(20, ErrorMessage = "Lozinka može sadržavati maksimalno 20 znakova.")]
        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Lozinke se ne podudaraju.")]
        public string? ConfirmPassword { get; set; }
    }
}
