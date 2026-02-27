using System.ComponentModel.DataAnnotations;

namespace BL.DTOs
{
    public class KorisnikRegisterDto
    {
        [Required(ErrorMessage = "Korisničko ime je obavezno")]
        [StringLength(50, ErrorMessage = "Korisničko ime ne smije biti duže od 50 znakova")]
        public string? KorisnickoIme { get; set; }

        [Required(ErrorMessage = "Ime je obavezno")]
        [StringLength(256, ErrorMessage = "Ime ne smije biti duže od 256 znakova")]
        public string? Ime { get; set; }

        [Required(ErrorMessage = "Prezime je obavezno")]
        [StringLength(256, ErrorMessage = "Prezime ne smije biti duže od 256 znakova")]
        public string? Prezime { get; set; }

        [Required(ErrorMessage = "Email je obavezan")]
        [EmailAddress(ErrorMessage = "Neispravna email adresa")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Neispravan telefonski broj")]
        public string? Telefon { get; set; }

        [Required(ErrorMessage = "Lozinka je obavezna")]
        [MinLength(4, ErrorMessage = "Lozinka mora imati najmanje 4 znakova")] 
        [DataType(DataType.Password)]
        public string? Lozinka { get; set; }

        [Required(ErrorMessage = "Potvrda lozinke je obavezna")]
        [MinLength(4, ErrorMessage = "Lozinka mora imati najmanje 4 znakova")] 
        [Compare("Lozinka", ErrorMessage = "Lozinke se ne podudaraju")]
        [DataType(DataType.Password)]
        public string? PotvrdaLozinke { get; set; }

    }
}
