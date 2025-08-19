using System.ComponentModel.DataAnnotations;

namespace BlazorApp3.ViewModels
{
    public class StudentCreateViewModel
    {
        // Fields for the User model
        [Required(ErrorMessage = "ID korisnika je obavezan.")]
        [StringLength(15, ErrorMessage = "User ID može sadržavati maksimalno 15 znakova.")]
        public string Iduser { get; set; }

        [Required(ErrorMessage = "Lozinka je obavezna.")]
        [StringLength(20, ErrorMessage = "Lozinka može sadržavati maksimalno 20 znakova.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Potvrda lozinke je obavezna.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Lozinke se ne podudaraju.")]
        public string ConfirmPassword { get; set; } = null!;

        [EmailAddress(ErrorMessage = "Neispravan format.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Ime je obavezno.")]
        [StringLength(25, ErrorMessage = "Ime može sadržavati maksimalno 25 znakova.")]
        public string Ime { get; set; }

        [Required(ErrorMessage = "Prezime je obavezno.")]
        [StringLength(30, ErrorMessage = "Prezime može sadržavati maksimalno 30 znakova.")]
        public string Prezime { get; set; }

        // Fields for the Student model
        [Required(ErrorMessage = "Spol je obavezan.")]
        public int SexId { get; set; }

        [Required(ErrorMessage = "Studijski program je obavezan.")]
        public int StudyProgrammeId { get; set; }
    }
}
