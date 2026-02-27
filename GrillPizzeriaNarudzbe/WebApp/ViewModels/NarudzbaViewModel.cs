namespace WebApp.ViewModels
{
    public class NarudzbaViewModel
    {
        public int Id { get; set; }
        public DateTime Datum { get; set; }
        public int KorisnikId { get; set; }
        public string KorisnickoIme { get; set; } = string.Empty;
        public List<NarudzbaStavkaViewModel> Stavke { get; set; } = new();
        public decimal UkupnaCijena { get; set; }

    }
}
