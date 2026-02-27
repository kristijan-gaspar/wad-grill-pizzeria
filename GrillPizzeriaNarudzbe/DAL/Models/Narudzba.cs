using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Narudzba")]
public partial class Narudzba
{
    [Key]
    public int Id { get; set; } 

    public int KorisnikId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Datum { get; set; }

    [ForeignKey("KorisnikId")]
    [InverseProperty("Narudzbas")]
    public virtual Korisnik Korisnik { get; set; } = null!;

    [InverseProperty("Narudzba")]
    public virtual ICollection<NarudzbaStavka> NarudzbaStavkas { get; set; } = new List<NarudzbaStavka>();
}
