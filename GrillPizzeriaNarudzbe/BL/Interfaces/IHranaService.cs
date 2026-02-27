using BL.DTOs;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Interfaces
{
    public interface IHranaService
    {
        Task<IEnumerable<HranaReadDto>> GetAll(int page, int count);
        Task<HranaReadDto?> GetById(int id);
        Task<HranaReadDto> Create(HranaCreateUpdateDto dto);
        Task Update(int id, HranaCreateUpdateDto dto);
        Task Delete(int id);
        Task<IEnumerable<HranaReadDto>> Search(string? name, int? kategorijaId, int page, int count);
        Task<int> Count(string? name = null, int? kategorijaId = null);
    }
}
