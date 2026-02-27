using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("UserRole")]
public partial class UserRole
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Naziv { get; set; } = null!;

    [InverseProperty("UserRole")]
    public virtual ICollection<Korisnik> Korisniks { get; set; } = new List<Korisnik>();
}
