using AutoMapper;
using BL.DTOs;
using BL.Interfaces;
using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class KorisnikService : IKorisnikService
    {
        private readonly IKorisnikRepository _repo;
        private readonly IMapper _mapper;
        public KorisnikService(IKorisnikRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<KorisnikDto>> GetAll()
        {
            var korisnici = await _repo.GetAll();

            if (korisnici == null || !korisnici.Any())
            {
                throw new KeyNotFoundException("Nema dostupnih korisnika.");
            }
            return _mapper.Map<IEnumerable<KorisnikDto>>(korisnici);
        }

        public async Task<KorisnikDto?> GetById(int id)
        {
            var korisnik = await _repo.GetById(id);
            if (korisnik == null)
            {
                throw new KeyNotFoundException($"Korisnik sa ID {id} nije pronađen.");
            }
            return _mapper.Map<KorisnikDto>(korisnik);
        }

        public async Task<KorisnikDto> Update(KorisnikUpdateDto dto)
        {
            var korisnik = await _repo.GetById(dto.Id);
            if (korisnik == null)
            {
                throw new KeyNotFoundException("Korisnik nije pronađen.");
            }

            if (await _repo.UsernameExists(dto.KorisnickoIme, dto.Id))
            {
                throw new InvalidOperationException("Korisničko ime već postoji.");
            }

            _mapper.Map(dto, korisnik); // from dto to korisnik 
            var updatedKorisnik = await _repo.Update(korisnik);
            return _mapper.Map<KorisnikDto>(korisnik);

        }

        public async Task Delete(int id)
        {
            var korisnik = await _repo.GetById(id);
            if (korisnik == null)
            {
                throw new KeyNotFoundException("Korisnik nije pronađen.");
            }
            await _repo.Delete(korisnik);
        }





    }
}
