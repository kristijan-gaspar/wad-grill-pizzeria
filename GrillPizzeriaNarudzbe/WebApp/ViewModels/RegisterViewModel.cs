using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Korisničko ime je obavezno")]
        [StringLength(50, ErrorMessage = "Korisničko ime ne smije biti duže od 50 znakova")]
        [Display(Name = "Korisničko ime")]
        public string KorisnickoIme { get; set; } = null!;

        [Required(ErrorMessage = "Ime je obavezno")]
        [StringLength(256, ErrorMessage = "Ime ne smije biti duže od 256 znakova")]
        public string Ime { get; set; } = null!;

        [Required(ErrorMessage = "Prezime je obavezno")]
        [StringLength(256, ErrorMessage = "Prezime ne smije biti duže od 256 znakova")]
        public string Prezime { get; set; } = null!;

        [Required(ErrorMessage = "Email je obavezan")]
        [EmailAddress(ErrorMessage = "Neispravan email")]
        public string Email { get; set; } = null!;

        [Phone(ErrorMessage = "Neispravan broj")]
        public string? Telefon { get; set; } = null;

        [Required(ErrorMessage = "Lozinka je obavezna")]
        [MinLength(4, ErrorMessage = "Lozinka mora imati najmanje 4 znaka")] 
        [DataType(DataType.Password)]
        public string Lozinka { get; set; } = null!;

        [Required(ErrorMessage = "Potvrda lozinke je obavezna")]
        [DataType(DataType.Password)]
        [Compare("Lozinka", ErrorMessage = "Lozinke se ne podudaraju")]
        [MinLength(4, ErrorMessage = "Lozinka mora imati najmanje 4 znaka")]
        [Display(Name = "Ponovi lozinku")]
        public string PotvrdaLozinke { get; set; } = null!;
    }
}
