using BL.DTOs;
using BL.Interfaces;
using BL.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApp.ViewModels;
using AutoMapper;
using WebApp.Helpers;

namespace WebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _service;
        private readonly IMapper _mapper;
        public AccountController(IAuthService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }
        public IActionResult Login(string? returnUrl)
        {
            var model = new LoginViewModel
            {
                ReturnUrl = returnUrl ?? string.Empty
            };
            return View(model);

        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var dto = _mapper.Map<KorisnikLoginDto>(model);
                var korisnik = await _service.AuthenticateUser(dto);

                // Autentikacija pomoću cookie-a
                await AuthHelper.SignInUserAsync(HttpContext, korisnik);

                return !string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl)
                            ? LocalRedirect(model.ReturnUrl)
                            : RedirectToAction("Index", "Hrana");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }

        }

        public async Task<IActionResult> Logout()
        {
            await AuthHelper.SignOutUserAsync(HttpContext);
            return RedirectToAction("Landing", "Home");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            try
            {
                var dto = _mapper.Map<KorisnikRegisterDto>(model);
                var korisnik = await _service.Register(dto);
                return RedirectToAction("Confirmation", "Account");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        public IActionResult Confirmation()
        {
            return View();
        }
    }


}
