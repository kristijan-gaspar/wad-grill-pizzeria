namespace BL.DTOs
{
    public class AlergenReadDto
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = null!;

        public List<HranaInfoDto> Hrana { get; set; } = new();
    }
}
