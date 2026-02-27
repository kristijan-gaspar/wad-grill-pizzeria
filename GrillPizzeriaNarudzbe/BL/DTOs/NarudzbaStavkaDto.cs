using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.DTOs
{
    public class NarudzbaStavkaDto
    {
        public int NarudzbaId { get; set; }
        public int HranaId { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public int Kolicina { get; set; }
        public decimal Cijena { get; set; }
        public decimal Ukupno => Kolicina * Cijena;

    }
}
