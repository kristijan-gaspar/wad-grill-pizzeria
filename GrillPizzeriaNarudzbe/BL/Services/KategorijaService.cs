using AutoMapper;
using BL.DTOs;
using BL.Interfaces;
using DAL.Interfaces;
using DAL.Models;


namespace BL.Services
{
    public class KategorijaService : IKategorijaService
    {
        private readonly IKategorijaRepository _repo;
        private readonly IMapper _mapper;
        public KategorijaService(IKategorijaRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<KategorijaReadDto>> GetAll()
        {
            var kategorije = await _repo.GetAll();

            return kategorije == null || !kategorije.Any()
                ? throw new KeyNotFoundException("Nema dostupnih kategorija.")
                : _mapper.Map<IEnumerable<KategorijaReadDto>>(kategorije);
        }

        public async Task<KategorijaReadDto?> GetById(int id)
        {
            var kategorija = await _repo.GetById(id);

            return kategorija == null
                ? throw new KeyNotFoundException($"Kategorija sa ID {id} nije pronađena.")
                : _mapper.Map<KategorijaReadDto>(kategorija); ;
        }

        public async Task<KategorijaReadDto> Create(KategorijaCreateUpdateDto dto)
        {
            if (await _repo.ExistsByName(dto.Naziv))
            {
                throw new ArgumentException($"Kategorija sa nazivom '{dto.Naziv}' već postoji.");
            }

            var novaKategorija = _mapper.Map<Kategorija>(dto);
            var createdKategorija = await _repo.Create(novaKategorija);
            return _mapper.Map<KategorijaReadDto>(createdKategorija);

        }

        public async Task Update(int id, KategorijaCreateUpdateDto dto)
        {
            var existingKategorija = await _repo.GetById(id);
            if (existingKategorija == null)
            {
                throw new KeyNotFoundException($"Kategorija sa ID {id} nije pronađena.");
            }

            if (await _repo.ExistsByName(dto.Naziv, id))
            {
                throw new ArgumentException($"Kategorija sa nazivom '{dto.Naziv}' već postoji.");
            }

            _mapper.Map(dto, existingKategorija); 
            await _repo.Update(existingKategorija);

        }

        public async Task Delete(int id)
        {
            var existingKategorija = await _repo.GetById(id);
            if (existingKategorija == null)
            {
                throw new KeyNotFoundException($"Kategorija sa ID {id} nije pronađena.");
            }
            await _repo.Delete(existingKategorija);
        }



    }
}
