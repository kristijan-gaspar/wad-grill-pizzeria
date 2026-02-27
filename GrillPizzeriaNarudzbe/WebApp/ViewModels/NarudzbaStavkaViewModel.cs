namespace WebApp.ViewModels
{
    public class NarudzbaStavkaViewModel
    {
        public int NarudzbaId { get; set; }
        public int HranaId { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public decimal Cijena { get; set; }
        public int Kolicina { get; set; }
        public decimal Ukupno { get; set; }

    }
}