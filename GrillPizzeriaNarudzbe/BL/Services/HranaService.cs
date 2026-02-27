using AutoMapper;
using BL.DTOs;
using BL.Interfaces;
using DAL.Interfaces;
using DAL.Models;


namespace BL.Services
{
    public class HranaService : IHranaService
    {
        private readonly IHranaRepository _repo;
        private readonly IAlergenRepository _alergenRepo;
        private readonly ILogService _logService;
        private readonly IMapper _mapper;
        public HranaService(IHranaRepository repo, ILogService logService, IMapper mapper, IAlergenRepository alergenRepo)
        {
            _repo = repo;
            _logService = logService;
            _mapper = mapper;
            _alergenRepo = alergenRepo;
        }
        public async Task<IEnumerable<HranaReadDto>> GetAll(int page, int count)
        {
            var hrana = await _repo.GetAll(page, count);
            if (hrana == null || !hrana.Any())
            {
                await _logService.AddLog("Warning", $"Nema pronađenih zapisa hrane za stranicu {page} sa {count} zapisa po stranici.");
                throw new KeyNotFoundException("Nema dostupne hrane.");
            }
            await _logService.AddLog("Info", $"Prikazani podaci hrane za stranicu {page} sa {count} zapisa po stranici.");
            return _mapper.Map<IEnumerable<HranaReadDto>>(hrana);

        }

        public async Task<HranaReadDto?> GetById(int id)
        {
            var hrana = await _repo.GetById(id);
            if (hrana == null)
            {
                await _logService.AddLog("Warning", $"Hrana sa ID {id} nije pronađena.");
                throw new KeyNotFoundException($"Hrana sa ID {id} nije pronađena.");
            }
            await _logService.AddLog("Info", $"Dohvaćena hrana sa ID {id}.");

            return _mapper.Map<HranaReadDto>(hrana); // is the same as var hranaDto = _mapper.Map<HranaReadDto>(hrana); return hranaReadDto; but more concise
        }


        public async Task<HranaReadDto> Create(HranaCreateUpdateDto dto)
        {
            if (await _repo.ExistsByName(dto.Naziv))
            {
                await _logService.AddLog("Warning", $"Hrana sa nazivom '{dto.Naziv}' već postoji.");
                throw new ArgumentException($"Hrana sa nazivom '{dto.Naziv}' već postoji.");
            }
            var newHrana = _mapper.Map<Hrana>(dto);

            if (dto.AlergeniIds != null && dto.AlergeniIds.Any())
            {
                var alergens = await _alergenRepo.GetByIds(dto.AlergeniIds);
                if (alergens == null || !alergens.Any())
                {
                    await _logService.AddLog("Warning", $"Nema pronađenih alergena za ID-eve: {string.Join(", ", dto.AlergeniIds)}.");
                }
                newHrana.Alergens = alergens!.ToList();
            }
            else
            {
                throw new ArgumentException("Morate odabrati barem jedan alergen za hranu.");
            }

            newHrana.SlikaUrl = await HandleImage(dto, newHrana);

            var createdHrana = await _repo.Create(newHrana);
            await _logService.AddLog("Info", $"Hrana s ID-om {createdHrana.Id} uspješno stvorena.");
            return _mapper.Map<HranaReadDto>(createdHrana);
        }

        public async Task Update(int id, HranaCreateUpdateDto dto)
        {
            Hrana? existingHrana = await _repo.GetById(id);
            if (existingHrana == null)
            {
                await _logService.AddLog("Warning", $"Hrana sa ID {id} nije pronađena.");
                throw new KeyNotFoundException($"Hrana sa ID {id} nije pronađena.");
            }

            if (await _repo.ExistsByName(dto.Naziv, id))
            {
                await _logService.AddLog("Warning", $"Hrana sa nazivom '{dto.Naziv}' već postoji.");
                throw new ArgumentException($"Hrana sa nazivom '{dto.Naziv}' već postoji.");
            }

            _mapper.Map(dto, existingHrana);
            existingHrana.Alergens.Clear();
            if (dto.AlergeniIds != null && dto.AlergeniIds.Count != 0)
            {
                var newAlergens = await _alergenRepo.GetByIds(dto.AlergeniIds);
                if (newAlergens == null || !newAlergens.Any())
                {
                    await _logService.AddLog("Warning", $"Nema pronađenih alergena za ID-eve: {string.Join(", ", dto.AlergeniIds)}.");
                    throw new KeyNotFoundException($"Nema pronađenih alergena za ID-eve: {string.Join(", ", dto.AlergeniIds)}.");
                }
                newAlergens.ToList().ForEach(existingHrana.Alergens.Add);
            }

            string? nazivSlike = await HandleImage(dto, existingHrana);

            existingHrana.SlikaUrl = nazivSlike;


            await _logService.AddLog("Info", $"Hrana s ID-om {id} uspješno ažurirana.");
            await _repo.Update(existingHrana);
        }

        private static async Task<string?> HandleImage(HranaCreateUpdateDto dto, Hrana hrana)
        {
            string? nazivSlike = dto.SlikaUrl;

            if (dto.NovaSlika != null && dto.NovaSlika.Length > 0)
            {
                if (hrana.SlikaUrl != null)
                {
                    DeleteExistingImage(hrana.SlikaUrl);
                }

                var fileName = Guid.NewGuid() + Path.GetExtension(dto.NovaSlika.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await dto.NovaSlika.CopyToAsync(stream);
                }

                nazivSlike = fileName;
            }

            return nazivSlike;
        }

        private static void DeleteExistingImage(string fileName)
        {
            var existingImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName!);
            if (File.Exists(existingImagePath))
            {
                File.Delete(existingImagePath);
            }
        }

        public async Task Delete(int id)
        {
            var existingHrana = await _repo.GetById(id);
            if (existingHrana == null)
            {
                await _logService.AddLog("Warning", $"Hrana sa ID {id} nije pronađena.");
                throw new KeyNotFoundException($"Hrana sa ID {id} nije pronađena.");
            }

            if (existingHrana.SlikaUrl != null)
            {
                DeleteExistingImage(existingHrana.SlikaUrl);

            }

            await _logService.AddLog("Info", $"Hrana s ID-om {id} uspješno obrisana.");
            await _repo.Delete(existingHrana);
        }

        public async Task<IEnumerable<HranaReadDto>> Search(string? name, int? kategorijaId, int page, int count)
        {
            if (page < 1 || count < 1)
            {
                throw new ArgumentException("Neispravna paginacija.");
            }

            if (kategorijaId.HasValue && kategorijaId < 0)
            {
                throw new ArgumentException("Neispravan ID kategorije.");
            }

            var hrana = await _repo.Search(name, kategorijaId, page, count);
            if (hrana == null || !hrana.Any())
            {
                await _logService.AddLog(
                    "Warning",
                    $"Nema pronađenih zapisa hrane za pretragu '{(string.IsNullOrWhiteSpace(name) ? "EMPTY" : name)}'" +
                    $"   i kategoriju ID {(kategorijaId.HasValue ? "EMPTY" : kategorijaId)}.");
                return Enumerable.Empty<HranaReadDto>();
            }
            await _logService.AddLog(
                "Info",
                $"Prikazani podaci hrane za pretragu '{(string.IsNullOrWhiteSpace(name) ? "EMPTY" : name)}' " +
                $"i kategoriju ID {(kategorijaId.HasValue ? kategorijaId.Value.ToString() : "EMPTY")} je {count}.");
            return _mapper.Map<IEnumerable<HranaReadDto>>(hrana);
        }

        public async Task<int> Count(string? name = null, int? kategorijaId = null)
        {
            var count = await _repo.Count(name, kategorijaId);
            await _logService.AddLog(
                             "Info",
                              $"Broj hrane za pretragu '{(string.IsNullOrWhiteSpace(name) ? "EMPTY" : name)}' " +
                              $"i kategoriju ID {(kategorijaId.HasValue ? kategorijaId.Value.ToString() : "EMPTY")} je {count}."
                            );
            return count;
        }
    }
}
