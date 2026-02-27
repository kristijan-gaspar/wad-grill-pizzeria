using System.ComponentModel.DataAnnotations;
namespace WebApp.ViewModels
{
    public class HranaDetailsViewModel
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public string Opis { get; set; } = string.Empty;
        public decimal Cijena { get; set; }

        [Display(Name = "Kategorija")]
        public string KategorijaNaziv { get; set; } = string.Empty;

        public List<string> Alergeni { get; set; } = new();

        public string? SlikaUrl { get; set; } = null!;


    }
}
