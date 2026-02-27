using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IHranaRepository
    {
        Task<IEnumerable<Hrana>> GetAll(int page,int count);
        Task<Hrana?> GetById(int id);
        Task<Hrana> Create(Hrana hrana);
        Task Update( Hrana hrana);
        Task Delete(Hrana hrana);
        Task <IEnumerable<Hrana>> Search(string? name,int? kategorijaId  ,int page, int count);
        Task<int> Count(string? name = null, int? kategorijaId = null);
        Task<bool> ExistsByName(string name, int? excludeId = null);
    }
}
