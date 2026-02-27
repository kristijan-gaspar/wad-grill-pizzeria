using BL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Interfaces
{
    public interface IKorisnikService
    {
        Task<IEnumerable<KorisnikDto>> GetAll();
        Task<KorisnikDto?> GetById(int id);
        Task<KorisnikDto> Update(KorisnikUpdateDto dto);
        Task Delete(int id);
    }
}
