using AutoMapper;
using BL.DTOs;
using BL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.ViewModels;

namespace WebApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IKorisnikService _korisnikService;
        private readonly IMapper _mapper;
        public AdminController(IKorisnikService korisnikService, IMapper mapper)
        {
            _korisnikService = korisnikService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var korisniciDto = await _korisnikService.GetAll();
                var korisniciViewModel = _mapper.Map<IEnumerable<KorisnikViewModel>>(korisniciDto);
                return View(korisniciViewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View(new List<KorisnikViewModel>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var korisnikDto = await _korisnikService.GetById(id);
                var korisnikViewModel = _mapper.Map<KorisnikViewModel>(korisnikDto);
                return View(korisnikViewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var korisnikDto = await _korisnikService.GetById(id);

                await _korisnikService.Delete(id);
                TempData["SuccessMessage"] = "Korisnik uspješno obrisan.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }

}
