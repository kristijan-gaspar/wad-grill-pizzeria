using System.ComponentModel.DataAnnotations;

namespace BL.DTOs
{
    public class KorisnikChangePasswordDto
    {
        //[Required(ErrorMessage = "Korisničko ime je obavezno")]
        //[StringLength(50, ErrorMessage = "Korisničko ime ne smije biti duže od 50 znakova")]
        //public string? KorisnickoIme { get; set; }

        [Required(ErrorMessage = "Lozinka je obavezna")]
        [MinLength(4, ErrorMessage = "Lozinka mora imati najmanje 6 znakova")]
        public string? Lozinka { get; set; }

        [Required(ErrorMessage = "Nova lozinka je obavezna")]
        [MinLength(4, ErrorMessage = "Nova lozinka mora imati najmanje 6 znakova")]
        public string? NovaLozinka { get; set; }

        [Required]
        //[DataType(DataType.Password)]
        [Compare("NovaLozinka", ErrorMessage = "Lozinke se ne podudaraju.")]
        public string NovaLozinkaPotvrda { get; set; } = null!;
    }

}
