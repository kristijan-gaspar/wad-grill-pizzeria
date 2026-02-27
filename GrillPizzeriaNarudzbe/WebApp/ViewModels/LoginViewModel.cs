using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Korisničko ime je obavezno")]
        [Display(Name ="Korisničko ime")]
        public string KorisnickoIme { get; set; } = null!;

        [Required(ErrorMessage = "Lozinka je obavezna")]
        [DataType(DataType.Password)]
        public string Lozinka { get; set; } = null!;

        public string? ReturnUrl { get; set; }
    }
}
