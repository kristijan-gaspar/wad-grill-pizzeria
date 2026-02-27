using BL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Interfaces
{
    public interface IAlergenService
    {
        Task<IEnumerable<AlergenReadDto>> GetAll();
        Task<AlergenReadDto?> GetById(int id);
        Task<AlergenReadDto> Create(AlergenCreateUpdateDto dto);
        Task Update(int id, AlergenCreateUpdateDto dto);
        Task Delete(int id);
        Task RemoveFromFood(int foodId, int alergenId);

    }
}
