using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.DTOs
{
    public class KorisnikDto
    {
        public int Id { get; set; }
        public string KorisnickoIme { get; set; } = null!;
        public string Ime { get; set; } = null!;
        public string Prezime { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Telefon { get; set; }
        public string Uloga { get; set; } = null!;

        public List<NarudzbaDto> Narudzbe { get; set; } = new();

    }
}
