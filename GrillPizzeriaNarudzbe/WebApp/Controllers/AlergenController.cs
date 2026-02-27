using AutoMapper;
using BL.DTOs;
using BL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.ViewModels;

namespace WebApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AlergenController : Controller
    {
        private readonly IAlergenService _service;
        private readonly IMapper _mapper;

        public AlergenController(IAlergenService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var dto = await _service.GetAll();
                var model = _mapper.Map<IEnumerable<AlergenViewModel>>(dto);
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View(new List<AlergenViewModel>());

            }
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AlergenViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            try
            {
                var dto = _mapper.Map<AlergenCreateUpdateDto>(model);
                var result = await _service.Create(dto);

                TempData["SuccessMessage"] = $"Alergen '{result.Naziv}' je uspješno dodan."; ;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var dto = await _service.GetById(id);
                var model = _mapper.Map<AlergenViewModel>(dto);
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }


        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var dto = await _service.GetById(id);
                var model = _mapper.Map<AlergenViewModel>(dto);
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AlergenViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            try
            {
                var dto = _mapper.Map<AlergenCreateUpdateDto>(model);
                await _service.Update(model.Id!.Value, dto);
                TempData["SuccessMessage"] = $"Alergen '{model.Naziv}' je uspješno ažuriran.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var dto = await _service.GetById(id);
                var model = _mapper.Map<AlergenViewModel>(dto);
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _service.Delete(id);
                TempData["SuccessMessage"] = "Alergen je uspješno obrisan.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }

        }

        [HttpPost]
        public async Task<IActionResult> RemoveAlergenFromFood(int alergenId, int hranaId)
        {
            try
            {
                await _service.RemoveFromFood(hranaId, alergenId);
                TempData["SuccessMessage"] = "Veza s jelom je uspješno uklonjena.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Edit", new { id = alergenId });
        }
    }
}
