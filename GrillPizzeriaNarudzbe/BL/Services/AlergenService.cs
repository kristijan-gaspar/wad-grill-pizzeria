using AutoMapper;
using BL.DTOs;
using BL.Interfaces;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class AlergenService : IAlergenService
    {
        private readonly IAlergenRepository _repo;
        private readonly IMapper _mapper;
        public AlergenService(IAlergenRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AlergenReadDto>> GetAll()
        {
            var alergens = await _repo.GetAll();
            return alergens == null || !alergens.Any()
                ? throw new KeyNotFoundException("Nema dostupnih alergena.")
                : _mapper.Map<IEnumerable<AlergenReadDto>>(alergens);
        }

        public async Task<AlergenReadDto?> GetById(int id)
        {
            var alergen = await _repo.GetById(id);
            return alergen == null
                 ? throw new KeyNotFoundException($"Alergen sa ID {id} nije pronađen.")
                 : _mapper.Map<AlergenReadDto>(alergen);
        }

        public async Task<AlergenReadDto> Create(AlergenCreateUpdateDto dto)
        {
            if (await _repo.ExistsByName(dto.Naziv))
            {
                throw new ArgumentException($"Alergen sa nazivom '{dto.Naziv}' već postoji.");
            }
            var newAlergen = _mapper.Map<Alergen>(dto);
            var createdAlergen = await _repo.Create(newAlergen);
            return _mapper.Map<AlergenReadDto>(createdAlergen);
        }

        public async Task Update(int id, AlergenCreateUpdateDto dto)
        {
            var existingAlergen = await _repo.GetById(id);
            if (existingAlergen == null)
            {
                throw new KeyNotFoundException($"Alergen sa ID {id} nije pronađen.");
            }

            if (await _repo.ExistsByName(dto.Naziv, id))
            {
                throw new ArgumentException($"Alergen sa nazivom '{dto.Naziv}' već postoji.");
            }
            _mapper.Map(dto, existingAlergen);
            await _repo.Update(existingAlergen);
        }

        public async Task Delete(int id)
        {
            var existingAlergen = await _repo.GetById(id);
            if (existingAlergen == null)
            {
                throw new KeyNotFoundException($"Alergen sa ID {id} nije pronađen.");
            }
            await _repo.Delete(existingAlergen);
        }

        public async Task RemoveFromFood(int foodId, int alergenId)
        {
            var alergen = await _repo.GetById(alergenId);
            if (alergen == null)
            {
                throw new KeyNotFoundException($"Alergen sa ID {alergenId} nije pronađen.");
            }

            var hrana = alergen.Hranas.FirstOrDefault(h => h.Id == foodId);
            if (hrana == null)
            {
                throw new KeyNotFoundException("Veza između alergena i hrane ne postoji.");
            }

            if (hrana.Alergens.Count == 1)
            {
                throw new InvalidOperationException(hrana.Naziv + " mora imati barem jedan alergen.");
            }

            alergen.Hranas.Remove(hrana);
            await _repo.Update(alergen);
        }
    }
}
