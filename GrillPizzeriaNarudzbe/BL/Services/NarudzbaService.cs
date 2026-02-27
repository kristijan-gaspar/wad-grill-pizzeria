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
    public class NarudzbaService : INarudzbaService
    {
        private readonly INarudzbaRepository _repo;
        private readonly IMapper _mapper;
        public NarudzbaService(INarudzbaRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }


        public async Task<NarudzbaDto?> GetByUserId(int id)
        {
            var narudzba = await _repo.GetByUserId(id);
            return narudzba == null
                 ? throw new KeyNotFoundException("Korisnik trenutno nema aktivnu narudžbu.")
                 : _mapper.Map<NarudzbaDto>(narudzba);
        }

        public async Task AddStavka(int korisnikId, NarudzbaCreateUpdateStavkaDto dto)
        {

            if (dto.Kolicina <= 0)
                throw new ArgumentException("Količina mora biti veća od nule.");

            var narudzba = await GetOrCreateOrder(korisnikId);

            AddOrUpdateStavka(narudzba, dto);

            if (narudzba.Id == 0)
                await _repo.Create(narudzba);
            else
                await _repo.Update(narudzba);
        }

        private void AddOrUpdateStavka(Narudzba narudzba, NarudzbaCreateUpdateStavkaDto dto)
        {
            var postojecaStavka = narudzba.NarudzbaStavkas.FirstOrDefault(s => s.HranaId == dto.HranaId);
            if (postojecaStavka != null)
            {
                postojecaStavka.Kolicina += dto.Kolicina;
            }
            else
            {
                var novaStavka = _mapper.Map<NarudzbaStavka>(dto);
                narudzba.NarudzbaStavkas.Add(novaStavka);
            }
        }

        private async Task<Narudzba> GetOrCreateOrder(int korisnikId)
        {
            var narudzba = await _repo.GetByUserId(korisnikId);
            if (narudzba == null)
            {
                narudzba = new Narudzba { KorisnikId = korisnikId };
            }
            return narudzba;
        }

        public async Task Update(int korisnikId, NarudzbaCreateUpdateStavkaDto dto)
        {
            if (dto.Kolicina <= 0)
                throw new ArgumentException("Količina mora biti veća od nule.");
            var narudzba = await _repo.GetByUserId(korisnikId);
            if (narudzba == null)
                throw new KeyNotFoundException("Narudžba nije pronađena.");

            var stavka = narudzba.NarudzbaStavkas.FirstOrDefault(s => s.HranaId == dto.HranaId);
            if (stavka == null)
                throw new KeyNotFoundException("Stavka nije pronađena u narudžbi.");

            stavka.Kolicina = dto.Kolicina;
            await _repo.Update(narudzba);
        }


        public async Task RemoveStavka(int korisnikId, int hranaId)
        {
            var narudzba = await _repo.GetByUserId(korisnikId);
            if (narudzba == null)
                throw new KeyNotFoundException("Narudžba nije pronađena.");

            var stavka = narudzba.NarudzbaStavkas.FirstOrDefault(s => s.HranaId == hranaId);

            if (stavka == null)
                throw new KeyNotFoundException("Stavka nije pronađena u narudžbi.");

            narudzba.NarudzbaStavkas.Remove(stavka);
            if (narudzba.NarudzbaStavkas.Count == 0)
            {
                await _repo.Delete(narudzba);
            }
            else
            {
                await _repo.Update(narudzba);
            }

        }

        public async Task Delete(int id)
        {
            var narudzba = await _repo.GetByUserId(id);
            if (narudzba == null)
                throw new KeyNotFoundException("Narudžba nije pronađena.");
            await _repo.Delete(narudzba);
        }
    }
}
