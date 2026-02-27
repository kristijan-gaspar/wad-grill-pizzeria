using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IKategorijaRepository
    {
        Task<IEnumerable<Kategorija>> GetAll();
        Task<Kategorija?> GetById(int id);
        Task<Kategorija> Create(Kategorija kategorija);
        Task Update(Kategorija kategorija);
        Task Delete(Kategorija kategorija);
        Task<bool> ExistsByName(string name, int? excludeId = null );
    }
}
