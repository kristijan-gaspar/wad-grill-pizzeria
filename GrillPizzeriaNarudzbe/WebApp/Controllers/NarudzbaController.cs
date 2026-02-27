using AutoMapper;
using BL.DTOs;
using BL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApp.ViewModels;

namespace WebApp.Controllers
{
    [Authorize(Roles = "Admin,Korisnik")]
    public class NarudzbaController : Controller
    {
        private readonly INarudzbaService _service;
        private readonly IMapper _mapper;
        public NarudzbaController(INarudzbaService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        private int GetKorisnikId()
        {
            return int.Parse(User.FindFirstValue("KorisnikId") 
                ?? throw new InvalidOperationException("KorisnikId nije pronađen u korisničkim podacima."));
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var korisnikId = GetKorisnikId();
                var dto = await _service.GetByUserId(korisnikId);
                var model = _mapper.Map<NarudzbaViewModel>(dto);

                return View(model);

            }
            catch (Exception)
            {
                return View(new NarudzbaViewModel());
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int hranaId, int kolicina)
        {
            if(kolicina <= 0)
            {
                TempData["ErrorMessage"] = "Količina mora biti veća od nule.";
                return RedirectToAction("UserDetails", new {id=hranaId});
            }

            try
            {
                var dto = new NarudzbaCreateUpdateStavkaDto
                {
                    HranaId = hranaId,
                    Kolicina = kolicina
                };

                var korisnikId = GetKorisnikId();
                await _service.AddStavka(korisnikId, dto);
                TempData["SuccessMessage"] = "Stavka je uspješno dodana u narudžbu.";
                return RedirectToAction("Index", "Hrana");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction("UserDetails", new { id = hranaId });
            }

        }


        [HttpPost]
        public async Task<IActionResult> Edit(int hranaId, int kolicina)
        {
            if (kolicina <= 0)
            {
                TempData["ErrorMessage"] = "Količina mora biti veća od nule.";
                return RedirectToAction(nameof(Index));
            }
            try
            {
                var dto = new NarudzbaCreateUpdateStavkaDto
                {
                    HranaId = hranaId,
                    Kolicina = kolicina
                };
                var korisnikId = GetKorisnikId();
                await _service.Update(korisnikId, dto);
                TempData["SuccessMessage"] = "Stavka je uspješno ažurirana.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }

        }


        [HttpPost]
        public async Task<IActionResult> Remove(int hranaId)
        {
            try
            {
                var korisnikId = GetKorisnikId();
                await _service.RemoveStavka(korisnikId, hranaId);
                TempData["SuccessMessage"] = "Stavka je uspješno uklonjena iz narudžbe.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }


        }
    }
}
