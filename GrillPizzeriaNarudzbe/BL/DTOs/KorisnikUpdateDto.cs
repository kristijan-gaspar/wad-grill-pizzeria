using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.DTOs
{
    public class KorisnikUpdateDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Korisničko ime je obavezno polje.")]
        [StringLength(50, ErrorMessage = "Korisničko ime ne smije biti duže od 50 znakova.")]
        public string KorisnickoIme { get; set; } = null!;

        [Required(ErrorMessage = "Ime je obavezno polje.")]
        public string Ime { get; set; } = null!;

        [Required(ErrorMessage = "Prezime je obavezno polje.")]
        public string Prezime { get; set; } = null!;

        [Required(ErrorMessage = "Email je obavezno polje.")]
        [EmailAddress(ErrorMessage = "Unesite ispravnu email adresu.")]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage = "Telefon je obavezan polje.")]
        [Phone(ErrorMessage = "Unesite ispravan broj telefona.")]
        public string? Telefon { get; set; }
    }
}
