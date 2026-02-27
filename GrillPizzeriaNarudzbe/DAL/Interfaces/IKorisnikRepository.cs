using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IKorisnikRepository
    {
        Task<int> Add(Korisnik korisnik); // registracija korisnika
        Task<Korisnik> Update(Korisnik korisnik); // update korisnika
        Task Delete(Korisnik korisnik); // brisanje korisnika
        Task<Korisnik?> GetByUsername(string username); // login korisnika
        Task<Korisnik?> GetById(int id); 
        Task<IEnumerable<Korisnik>> GetAll();
        Task<bool> UsernameExists(string username, int? excludeId = null);


    }
}
