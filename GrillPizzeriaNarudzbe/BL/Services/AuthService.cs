using AutoMapper;
using BL.DTOs;
using BL.Interfaces;
using BL.Security;
using DAL.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace BL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IKorisnikRepository _repo;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;
        public AuthService(IKorisnikRepository repo, IConfiguration configuration, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _repo = repo;
            _configuration = configuration;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<int> Register(KorisnikRegisterDto dto)
        {

            if (await _repo.UsernameExists(dto.KorisnickoIme!))
            {
                throw new ArgumentException($"Korisničko ime {dto.KorisnickoIme} već postoji");
            }
            var salt = PasswordHashProvider.GetSalt();
            var hash = PasswordHashProvider.GetHash(dto.Lozinka!, salt);

            var newKorisnik = _mapper.Map<Korisnik>(dto);
            newKorisnik.LozinkaHash = hash;
            newKorisnik.LozinkaSalt = salt;

            int id = await _repo.Add(newKorisnik);
            return id;

        }


        public async Task<string> Login(KorisnikLoginDto dto)// for login, returns JWT token
        {
            var trimmedUsername = dto.KorisnickoIme!.Trim();
            var korisnik = await _repo.GetByUsername(trimmedUsername);
            if (korisnik == null)
            {
                throw new ArgumentException("Korisničko ime ili lozinka nisu ispravni.");
            }
            var targetHash = PasswordHashProvider.GetHash(dto.Lozinka!, korisnik.LozinkaSalt);
            var sourceHash = korisnik.LozinkaHash;
            if (targetHash != sourceHash)
            {
                throw new ArgumentException("Korisničko ime ili lozinka nisu ispravni.");
            }

            var token = GenerateToken(korisnik);
            return token;
        }

        public async Task<KorisnikDto> AuthenticateUser(KorisnikLoginDto dto) // for authentication, returns user details
        {
            var trimmedUsername = dto.KorisnickoIme!.Trim();
            var korisnik = await _repo.GetByUsername(trimmedUsername);
            if (korisnik == null)
                throw new ArgumentException("Korisničko ime ili lozinka nisu ispravni.");

            var targetHash = PasswordHashProvider.GetHash(dto.Lozinka!, korisnik.LozinkaSalt);
            var sourceHash = korisnik.LozinkaHash;
            if (targetHash != sourceHash)
                throw new ArgumentException("Korisničko ime ili lozinka nisu ispravni.");

            return _mapper.Map<KorisnikDto>(korisnik);
        }

        public async Task ChangePassword(KorisnikChangePasswordDto dto)
        {
            var username = _httpContextAccessor.HttpContext?.User?.Identity?.Name;
            if (username == null)
            {
                throw new ArgumentException("Korisničko ime nije pronađeno u kontekstu korisnika.");
            }

            var korisnik = await _repo.GetByUsername(username);
            if (korisnik == null)
            {
                throw new ArgumentException("Korisnik nije pronađen.");
            }
            var targetHash = PasswordHashProvider.GetHash(dto.Lozinka!, korisnik.LozinkaSalt);
            var sourceHash = korisnik.LozinkaHash;
            if (targetHash != sourceHash)
            {
                throw new ArgumentException("Stara lozinka nije ispravna.");
            }

            var newSalt = PasswordHashProvider.GetSalt();
            var newHash = PasswordHashProvider.GetHash(dto.NovaLozinka!, newSalt);

            korisnik.LozinkaSalt = newSalt;
            korisnik.LozinkaHash = newHash;
            await _repo.Update(korisnik);
        }

        private string GenerateToken(Korisnik korisnik)
        {
            try
            {
                var secureKey = _configuration["JWT:SecureKey"]!;
                var expiration = int.Parse(_configuration["JWT:Expiration"]!);

                var role = korisnik.UserRole.Naziv;
                // Generiranje JWT tokena
                var token = JwtTokenProvider.CreateToken(
                    secureKey,
                    expiration,
                    korisnik.KorisnickoIme,
                    role,
                    korisnik.Id
                );

                return token;
            }
            catch (Exception ex)
            {
                throw new Exception("Greška prilikom generiranja tokena: " + ex.Message);
            }
        }




    }
}
