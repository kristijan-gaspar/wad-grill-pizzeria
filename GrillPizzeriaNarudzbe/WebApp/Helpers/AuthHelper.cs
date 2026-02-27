using BL.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace WebApp.Helpers
{
    public static class AuthHelper
    {
        public static async Task SignInUserAsync(HttpContext context, KorisnikDto korisnik)
        {
            var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, korisnik.KorisnickoIme),
                    new Claim(ClaimTypes.Role, korisnik.Uloga),
                    new Claim("KorisnikId", korisnik.Id.ToString())
                };


            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        }

        public static async Task SignOutUserAsync(HttpContext context)
        {
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        public static async Task RefreshSignIn(HttpContext context, KorisnikDto korisnik)
        {
            await SignOutUserAsync(context);
            await SignInUserAsync(context, korisnik);
        }

    }
}
