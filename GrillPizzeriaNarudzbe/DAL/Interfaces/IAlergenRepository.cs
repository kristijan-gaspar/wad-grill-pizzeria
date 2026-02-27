using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IAlergenRepository
    {
        Task<IEnumerable<Alergen>> GetAll();
        Task<Alergen?> GetById(int id);
        Task<IEnumerable<Alergen>> GetByIds(IEnumerable<int> ids);
        Task<Alergen> Create(Alergen alergen);
        Task Update(Alergen alergen);
        Task Delete(Alergen alergen);
        Task<bool> ExistsByName(string name, int? excludeId = null);
    }
}
