using System.ComponentModel.DataAnnotations;

namespace BL.DTOs
{
    public class KorisnikLoginDto
    {
        [Required(ErrorMessage = "Korisničko ime je obavezno")]
        [StringLength(50, ErrorMessage = "Korisničko ime ne smije biti duže od 50 znakova")]
        public string? KorisnickoIme { get; set; }

        [Required(ErrorMessage = "Lozinka je obavezna")]
        [MinLength(4, ErrorMessage = "Lozinka mora imati najmanje 4 znakova")]
        public string? Lozinka { get; set; }
    }
}