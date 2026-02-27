using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models;

[Table("Hrana")]
public partial class Hrana
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Naziv { get; set; } = null!;

    [StringLength(1000)]
    public string Opis { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal Cijena { get; set; }

    public int KategorijaId { get; set; }

    [StringLength(500)]
    public string? SlikaUrl { get; set; }

    [ForeignKey("KategorijaId")]
    [InverseProperty("Hranas")]
    public virtual Kategorija Kategorija { get; set; } = null!;

    [InverseProperty("Hrana")]
    public virtual ICollection<NarudzbaStavka> NarudzbaStavkas { get; set; } = new List<NarudzbaStavka>();

    [ForeignKey("HranaId")]
    [InverseProperty("Hranas")]
    public virtual ICollection<Alergen> Alergens { get; set; } = new List<Alergen>();
}
