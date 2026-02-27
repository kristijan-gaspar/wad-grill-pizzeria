using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;


namespace DAL.Repositories
{
    public class KategorijaRepository : IKategorijaRepository
    {
        private readonly GrillPizzeriaNarudzbeDbFinalContext _context;
        public KategorijaRepository(GrillPizzeriaNarudzbeDbFinalContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Kategorija>> GetAll()
            => await _context.Kategorijas.ToListAsync();


        public async Task<Kategorija?> GetById(int id)
        {
            return await _context.Kategorijas
                  .FirstOrDefaultAsync(k => k.Id == id);
        }
        public async Task<Kategorija> Create(Kategorija kategorija)
        {
            await _context.Kategorijas.AddAsync(kategorija);
            await _context.SaveChangesAsync();
            return kategorija;
        }

        public async Task Update(Kategorija kategorija)
        {
             _context.Kategorijas.Update(kategorija); 
            await _context.SaveChangesAsync(); 
        }

        public async Task Delete(Kategorija kategorija)
        {
            _context.Kategorijas.Remove(kategorija);
            await _context.SaveChangesAsync();


        }

        public async Task<bool> ExistsByName(string name, int? excludeId = null)
        {
            var query = _context.Kategorijas.AsQueryable();
            if (excludeId.HasValue)
            {
                query = query.Where(k => k.Id != excludeId.Value);
            }
            return await query.AnyAsync(k => k.Naziv.ToLower().Trim() == name.ToLower().Trim());
        }

    }
}
