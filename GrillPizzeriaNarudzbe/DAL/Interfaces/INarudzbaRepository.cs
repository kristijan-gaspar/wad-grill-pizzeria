using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface INarudzbaRepository
    {
        Task<Narudzba?> GetByUserId(int id);
        Task<Narudzba> Create(Narudzba narudzba);
        Task Update(Narudzba narudzba);
        Task Delete(Narudzba narudzba);
        Task<bool> ExistsByKorisnikId(int korisnikId);
    }
}
