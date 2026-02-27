using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.DTOs
{
    public class NarudzbaDto
    {
        public int Id { get; set; }
        public DateTime Datum { get; set; }
        public int KorisnikId { get; set; }
        public string KorisnickoIme { get; set; } = string.Empty;
        public List<NarudzbaStavkaDto> Stavke { get; set; } = new();
        public decimal UkupnaCijena => Stavke.Sum(s => s.Ukupno);
    }
}
