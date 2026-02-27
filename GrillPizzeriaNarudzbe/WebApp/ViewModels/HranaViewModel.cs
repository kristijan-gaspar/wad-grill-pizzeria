using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using WebApp.Models;

namespace WebApp.ViewModels
{
    public class HranaViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Naziv je obavezan.")]
        [StringLength(100, ErrorMessage = "Naziv ne smije biti duži od 100 znakova.")]
        [Display(Name = "Naziv hrane")]
        public string Naziv { get; set; } = string.Empty;

        [Required(ErrorMessage = "Opis je obavezan.")]
        [StringLength(1000, ErrorMessage = "Opis ne smije biti duži od 1000 znakova.")]
        [Display(Name = "Opis hrane")]
        public string Opis { get; set; } = string.Empty;


        [Range(0.01, double.MaxValue, ErrorMessage = "Cijena mora biti veća od 0")]
        [Required(ErrorMessage = "Cijena je obavezna.")]
        public decimal Cijena { get; set; }

        [Required(ErrorMessage = "Kategorija je obavezna.")]
        [Range(1, int.MaxValue, ErrorMessage = "Kategorija mora biti valjana.")]
        [Display(Name = "Kategorija")]
        public int KategorijaId { get; set; }

        [Required(ErrorMessage = "Alergeni su obavezni.")]
        [MinLength(1, ErrorMessage = "Morate odabrati barem jedan alergen.")]
        [Display(Name = "Alergeni")]
        public List<int> OdabraniAlergeniIds { get; set; } = new();

        public List<SelectListItem> Kategorije { get; set; } = new();
        public List<CheckBoxItem> AlergenOpcije { get; set; } = new();

        [Display(Name = "Nova slika(opcionalno)")]
        [DataType(DataType.Upload)]
        public IFormFile? NovaSlika { get; set; }
        public string? SlikaUrl { get; set; } = null!;

    }
}
