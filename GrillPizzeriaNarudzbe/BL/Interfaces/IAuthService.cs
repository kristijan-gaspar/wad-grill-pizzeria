using BL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Interfaces
{
    public interface IAuthService
    {
        Task<int> Register(KorisnikRegisterDto dto);
        Task<string> Login(KorisnikLoginDto dto);
        Task<KorisnikDto> AuthenticateUser(KorisnikLoginDto dto);
        Task ChangePassword(KorisnikChangePasswordDto dto);
    }
}
