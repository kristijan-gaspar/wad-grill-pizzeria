using System.ComponentModel.DataAnnotations;

namespace BL.DTOs
{
    public class KategorijaCreateUpdateDto
    {
        [Required(ErrorMessage = "Naziv je obavezan.")]
        [StringLength(100, ErrorMessage = "Naziv ne smije biti duži od 100 znakova.")]
        public string Naziv { get; set; } = null!;
   
    }
}
