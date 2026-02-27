using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace BL.DTOs
{
    public class HranaCreateUpdateDto
    {

        [Required(ErrorMessage = "Naziv je obavezan.")]
        [StringLength(100, ErrorMessage = "Naziv ne smije biti duži od 100 znakova.")]
        public string Naziv { get; set; } = null!;

        [Required(ErrorMessage = "Opis je obavezan.")]
        [StringLength(1000, ErrorMessage = "Opis ne smije biti duži od 1000 znakova.")]
        public string Opis { get; set; } = null!;

        [Required(ErrorMessage = "Cijena je obavezna.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Cijena mora biti veća od 0.")]
        public decimal Cijena { get; set; }

        [Required(ErrorMessage = "Kategorija je obavezna.")]
        [Range(1, int.MaxValue, ErrorMessage = "Kategorija mora biti valjana.")]
        public int KategorijaId { get; set; }

        [Required(ErrorMessage = "Alergeni su obavezni.")]
        [MinLength(1, ErrorMessage = "Morate odabrati barem jedan alergen.")]
        public List<int> AlergeniIds { get; set; } = new();


        [DataType(DataType.Upload)]
        [Display(Name = "Nova slika (opcionalno)")]
        public IFormFile? NovaSlika { get; set; }
        public string? SlikaUrl { get; set; }  



    }
}
