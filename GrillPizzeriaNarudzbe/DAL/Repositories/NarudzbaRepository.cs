using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class NarudzbaRepository : INarudzbaRepository
    {
        private readonly GrillPizzeriaNarudzbeDbFinalContext _context;
        public NarudzbaRepository(GrillPizzeriaNarudzbeDbFinalContext context)
        {
            _context = context;
        }

        public async Task<Narudzba?> GetByUserId(int id)
        {
            return await _context.Narudzbas
                .Include(n=>n.NarudzbaStavkas)
                    .ThenInclude(ns => ns.Hrana) 
                .Include(n => n.Korisnik) 
                .FirstOrDefaultAsync(n => n.KorisnikId == id);
        }
        public async Task<Narudzba> Create(Narudzba narudzba)
        {
            await _context.Narudzbas.AddAsync(narudzba);
            await _context.SaveChangesAsync();
            return narudzba;
        }
        public async Task Update(Narudzba narudzba)
        {
             _context.Narudzbas.Update(narudzba); 
            await _context.SaveChangesAsync(); 
        }

        public async Task Delete(Narudzba narudzba)
        {
            _context.Narudzbas.Remove(narudzba);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByKorisnikId(int korisnikId)
        {
            return await _context.Narudzbas.AnyAsync(n => n.KorisnikId == korisnikId);
        }




    }
}
