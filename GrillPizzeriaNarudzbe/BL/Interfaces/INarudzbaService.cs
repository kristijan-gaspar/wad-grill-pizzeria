using BL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Interfaces
{
    public interface INarudzbaService
    {
        Task<NarudzbaDto?> GetByUserId(int id);
        Task Update(int id, NarudzbaCreateUpdateStavkaDto dto); 
        Task Delete(int id);
        Task AddStavka(int korisnikId, NarudzbaCreateUpdateStavkaDto stavka); 
        Task RemoveStavka(int korisnikId, int hranaId);
    }
}
