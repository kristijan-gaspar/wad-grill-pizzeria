namespace BL.DTOs
{
    public class HranaReadDto
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = null!;
        public string Opis { get; set; } = null!;
        public decimal Cijena { get; set; }
        public string? SlikaUrl { get; set; } = null!;
        public int KategorijaId { get; set; }
        public string KategorijaNaziv { get; set; } = null!;

        public List<string> Alergeni { get; set; } = new();
        public List<int> AlergeniIds { get; set; } = new();
    }
}
