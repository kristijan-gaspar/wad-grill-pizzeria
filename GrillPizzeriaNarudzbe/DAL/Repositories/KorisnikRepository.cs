using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;


namespace DAL.Repositories
{
    public class KorisnikRepository : IKorisnikRepository
    {
        private readonly GrillPizzeriaNarudzbeDbFinalContext _context;
        public KorisnikRepository(GrillPizzeriaNarudzbeDbFinalContext context)
        {
            _context = context;
        }

        public async Task<int> Add(Korisnik korisnik)
        {
            await _context.Korisniks.AddAsync(korisnik);
            await _context.SaveChangesAsync();
            return korisnik.Id;
        }

        public async Task Delete(Korisnik korisnik)
        {
            _context.Korisniks.Remove(korisnik);
            await _context.SaveChangesAsync();
        }

        public async Task<Korisnik> Update(Korisnik korisnik)
        {
            _context.Korisniks.Update(korisnik);
            await _context.SaveChangesAsync();
            return korisnik;
        }

        public async Task<IEnumerable<Korisnik>> GetAll() 
        {
            return await _context.Korisniks
                .Include(k => k.UserRole) 
                .Include(k => k.Narudzbas) 
                    .ThenInclude(ns => ns.NarudzbaStavkas) 
                        .ThenInclude(ns => ns.Hrana) 
                .ToListAsync();
        }

        public async Task<Korisnik?> GetById(int id) 
        {
            return await _context.Korisniks
                .Include(k => k.UserRole) 
                .Include(k => k.Narudzbas) 
                    .ThenInclude(ns => ns.NarudzbaStavkas)
                        .ThenInclude(ns => ns.Hrana) 
                .FirstOrDefaultAsync(k => k.Id == id);
        }

        public async Task<Korisnik?> GetByUsername(string username) // This method is used for login
        {
            return await _context.Korisniks
                .Include(k => k.UserRole) 
                .FirstOrDefaultAsync(k => k.KorisnickoIme == username);
        }

        public async Task<bool> UsernameExists(string username, int? excludeId = null)
        {
            var query = _context.Korisniks.AsQueryable();

            if (excludeId.HasValue)
            {
                query = query.Where(k => k.Id != excludeId.Value);
            }
            return await query.AnyAsync(k => k.KorisnickoIme.ToLower().Trim() == username.ToLower().Trim());
        }
    }
}
