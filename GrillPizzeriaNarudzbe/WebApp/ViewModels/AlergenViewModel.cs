using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels
{
    public class AlergenViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Naziv je obavezan.")]
        [StringLength(100, ErrorMessage = "Naziv ne smije biti duži od 100 znakova.")]
        [Display(Name = "Naziv alergena")]
        public string Naziv { get; set; } = null!;

        [Display(Name = "Hrana koja sadrži alergen")]
        public List<HranaInfoViewModel> Hrana { get; set; } = new();


    }
}
