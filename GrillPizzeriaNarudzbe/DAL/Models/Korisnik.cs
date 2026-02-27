using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Korisnik")]
public partial class Korisnik
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string KorisnickoIme { get; set; } = null!;

    [StringLength(256)]
    public string LozinkaHash { get; set; } = null!;

    [StringLength(256)]
    public string LozinkaSalt { get; set; } = null!;

    [StringLength(256)]
    public string Ime { get; set; } = null!;

    [StringLength(256)]
    public string Prezime { get; set; } = null!;

    [StringLength(256)]
    public string Email { get; set; } = null!;

    [StringLength(256)]
    public string? Telefon { get; set; }

    public int UserRoleId { get; set; }

    [InverseProperty("Korisnik")]
    public virtual ICollection<Narudzba> Narudzbas { get; set; } = new List<Narudzba>();

    [ForeignKey("UserRoleId")]
    [InverseProperty("Korisniks")]
    public virtual UserRole UserRole { get; set; } = null!;
}
