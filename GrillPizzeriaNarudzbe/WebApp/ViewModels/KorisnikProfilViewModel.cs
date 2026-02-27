using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels
{
    public class KorisnikProfilViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Korisničko ime je obavezno")]
        public string KorisnickoIme { get; set; } = null!;

        [Required(ErrorMessage = "Ime je obavezno")]
        public string Ime { get; set; } = null!;

        [Required (ErrorMessage = "Prezime je obavezno")]
        public string Prezime { get; set; } = null!;

        [Required(ErrorMessage = "Email je obavezan")]
        [EmailAddress(ErrorMessage = "Neispravan email")]
        public string Email { get; set; } = null!;

        [Phone(ErrorMessage = "Neispravan broj")]
        [StringLength(15, ErrorMessage = "Broj telefona ne smije biti duži od 15 znakova")]
        public string? Telefon { get; set; }
    }
}