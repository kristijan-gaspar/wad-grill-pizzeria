using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;


namespace DAL.Repositories
{

    public class HranaRepository : IHranaRepository
    {
        private readonly GrillPizzeriaNarudzbeDbFinalContext _context;
        public HranaRepository(GrillPizzeriaNarudzbeDbFinalContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Hrana>> GetAll(int page, int count)
        {
            return await _context.Hranas
                    .OrderBy(h => h.Id)
                    .Skip((page - 1) * count)
                    .Take(count)
                    .Include(h => h.Kategorija)
                    .Include(h => h.Alergens)
                    .ToListAsync();
        }

        public async Task<Hrana?> GetById(int id)
        {
            return await _context.Hranas
                .Include(h => h.Kategorija)
                .Include(h => h.Alergens)
                .FirstOrDefaultAsync(h => h.Id == id);
        }

        public async Task<Hrana> Create(Hrana hrana)
        {
            await _context.Hranas.AddAsync(hrana);
            await _context.SaveChangesAsync();
            return hrana;
        }
        public Task Update(Hrana hrana)
        {
            _context.Hranas.Update(hrana);
            return _context.SaveChangesAsync();
        }

        public Task Delete(Hrana hrana)
        {
            _context.Hranas.Remove(hrana);
            return _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Hrana>> Search(string? name, int? kategorijaId, int page, int count)
        {
            var query = _context.Hranas
                .Include(h => h.Kategorija)
                .Include(h => h.Alergens)
                .AsQueryable();
            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(h => h.Naziv.ToLower().Contains(name.ToLower().Trim()));
            }
            if (kategorijaId.HasValue)
            {
                query = query.Where(h => h.KategorijaId == kategorijaId.Value);
            }
            return await query
                .OrderBy(h => h.Id)
                .Skip((page - 1) * count)
                .Take(count)
                .ToListAsync();

        }

        public async Task<bool> ExistsByName(string name, int? excludeId = null)
        {
            var query = _context.Hranas.AsQueryable();
            if (excludeId.HasValue)
            {
                query = query.Where(h => h.Id != excludeId.Value);
            }
            return await query.AnyAsync(h => h.Naziv.ToLower().Trim() == name.ToLower().Trim());
        }

        public async Task<int> Count(string? name = null, int? kategorijaId = null)
        {
            var query = _context.Hranas.AsQueryable();
            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(h => h.Naziv.ToLower().Contains(name.ToLower().Trim()));
            }
            if (kategorijaId.HasValue)
            {
                query = query.Where(h => h.KategorijaId == kategorijaId.Value);
            }
            return await query.CountAsync();
        }
    }
}
