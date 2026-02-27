using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Alergen")]
public partial class Alergen
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Naziv { get; set; } = null!;

    [ForeignKey("AlergenId")]
    [InverseProperty("Alergens")]
    public virtual ICollection<Hrana> Hranas { get; set; } = new List<Hrana>();
}
