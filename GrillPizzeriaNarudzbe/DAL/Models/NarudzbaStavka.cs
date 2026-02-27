using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[PrimaryKey("NarudzbaId", "HranaId")]
[Table("NarudzbaStavka")]
public partial class NarudzbaStavka
{
    [Key]
    public int NarudzbaId { get; set; }

    [Key]
    public int HranaId { get; set; }

    public int Kolicina { get; set; }

    [ForeignKey("HranaId")]
    [InverseProperty("NarudzbaStavkas")]
    public virtual Hrana Hrana { get; set; } = null!;

    [ForeignKey("NarudzbaId")]
    [InverseProperty("NarudzbaStavkas")]
    public virtual Narudzba Narudzba { get; set; } = null!;
}
