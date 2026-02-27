using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels
{
    public class KategorijaViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Naziv je obavezan.")]
        [StringLength(100, ErrorMessage = "Naziv ne smije biti duži od 100 znakova.")]
        [Display(Name = "Naziv kategorije")]
        public string Naziv { get; set; } = null!;
    }
}
