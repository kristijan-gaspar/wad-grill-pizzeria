using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BL.DTOs;

namespace BL.Interfaces
{
    public interface IKategorijaService
    {
        Task<IEnumerable<KategorijaReadDto>> GetAll();
        Task<KategorijaReadDto?> GetById(int id);
        Task<KategorijaReadDto> Create(KategorijaCreateUpdateDto dto);
        Task Update(int id, KategorijaCreateUpdateDto dto);
        Task Delete(int id);


    }
}
