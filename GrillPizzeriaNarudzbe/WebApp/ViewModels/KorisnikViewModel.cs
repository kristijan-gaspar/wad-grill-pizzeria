using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels
{
    public class KorisnikViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Korisničko ime")]
        public string KorisnickoIme { get; set; } = null!;
        public string Ime { get; set; } = null!;
        public string Prezime { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Telefon { get; set; }
        public string Uloga { get; set; } = null!;

        public List<NarudzbaViewModel> Narudzbe { get; set; } = new();

        [Display(Name = "Broj stavki")]
        public int BrojStavkiNarudzbe => Narudzbe?.Sum(n => n.Stavke.Count) ?? 0;

    }
}
