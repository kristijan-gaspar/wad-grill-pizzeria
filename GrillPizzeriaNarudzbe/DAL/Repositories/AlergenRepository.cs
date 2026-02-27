using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;


namespace DAL.Repositories
{
    public class AlergenRepository : IAlergenRepository
    {
        private readonly GrillPizzeriaNarudzbeDbFinalContext _context;
        public AlergenRepository(GrillPizzeriaNarudzbeDbFinalContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Alergen>> GetAll()
        => await _context.Alergens.ToListAsync();

        public async Task<Alergen?> GetById(int id)
        {
            return await _context.Alergens
                  .Include(a => a.Hranas) 
                  .FirstOrDefaultAsync(a=> a.Id == id);
        }
        public async Task<Alergen> Create(Alergen alergen)
        {
            await _context.Alergens.AddAsync(alergen);
            await _context.SaveChangesAsync();
            return alergen;
        }

        public async Task Update(Alergen alergen)
        {
            _context.Alergens.Update(alergen); 
            await _context.SaveChangesAsync(); 
        }

        public async Task Delete(Alergen alergen)
        {
            _context.Alergens.Remove(alergen);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByName(string name, int? excludeId = null)
        {
            var query = _context.Alergens.AsQueryable();
            if (excludeId.HasValue)
            {
                query = query.Where(a => a.Id != excludeId.Value);
            }
            return await query.AnyAsync(a => a.Naziv.ToLower().Trim() == name.ToLower().Trim());
        }

        public async Task<IEnumerable<Alergen>> GetByIds(IEnumerable<int> ids)
        {
            return await _context.Alergens
                .Where(a => ids.Contains(a.Id))
                .ToListAsync();
        }

       
           
    }
}
