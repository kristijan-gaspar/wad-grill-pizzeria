using AutoMapper;
using BL.DTOs;
using BL.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using WebApp.Helpers;
using WebApp.ViewModels;

namespace WebApp.Controllers
{
    [Authorize(Roles = "Admin,Korisnik")]
    public class KorisnikController : Controller
    {
        private readonly IKorisnikService _service;
        private readonly IMapper _mapper;
        public KorisnikController(IKorisnikService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        private int GetKorisnikId() 
            => int.Parse(User.FindFirstValue("KorisnikId") 
            ?? throw new InvalidOperationException("KorisnikId nije pronađen u korisničkim podacima."));


        public async Task<IActionResult> Index()
        {
            try
            {
                var korisnikId = GetKorisnikId();
                var dto = await _service.GetById(korisnikId);
                var viewModel = _mapper.Map<KorisnikProfilViewModel>(dto);

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View(new KorisnikProfilViewModel());
            }
        }

        [HttpPut]
        public async Task<JsonResult> Update(KorisnikProfilViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = GetErrors();
                return Json(new { success = false, errors });
            }

            try
            {

                var dto = _mapper.Map<KorisnikUpdateDto>(model);
                KorisnikDto updatedKorisnikDto = await _service.Update(dto);

                var currentUserName = User.Identity?.Name?.ToLower().Trim() ?? string.Empty;
                var newUserName = updatedKorisnikDto.KorisnickoIme.ToLower().Trim();

                if (currentUserName != newUserName)
                {
                    await AuthHelper.RefreshSignIn(HttpContext, updatedKorisnikDto);
                }

                var viewModel = _mapper.Map<KorisnikProfilViewModel>(updatedKorisnikDto);


                return Json(new { success = true, data = viewModel });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("KorisnickoIme", "Korisničko ime već postoji.");
                var errors = GetErrors();
                return Json(new { success = false, errors, message = ex.Message });
            }
        }

        private Dictionary<string, string[]?> GetErrors()
        {
            var errors = ModelState
                .ToDictionary(
                         e => e.Key, // Ime, Prezime, Email, Telefon
                         e => e.Value?.Errors.Select(e => e.ErrorMessage).ToArray() // Greške 
                            );
            return errors;
        }
    }
}
