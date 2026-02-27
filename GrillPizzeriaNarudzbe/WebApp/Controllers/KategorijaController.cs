using AutoMapper;
using BL.DTOs;
using BL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApp.ViewModels;

namespace WebApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class KategorijaController : Controller
    {
        private readonly IKategorijaService _service;
        private readonly IMapper _mapper;

        public KategorijaController(IMapper mapper, IKategorijaService service)
        {
            _mapper = mapper;
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var dto = await _service.GetAll();
                var model = _mapper.Map<IEnumerable<KategorijaViewModel>>(dto);
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View(new List<KategorijaViewModel>());

            }
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(KategorijaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            try
            {
                var dto = _mapper.Map<KategorijaCreateUpdateDto>(model);
                var result = await _service.Create(dto);

                TempData["SuccessMessage"] = $"Kategorija '{result.Naziv}' je uspješno dodana."; ;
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
                var model = _mapper.Map<KategorijaViewModel>(dto);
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
                var model = _mapper.Map<KategorijaViewModel>(dto);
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
        public async Task<IActionResult> Edit(KategorijaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            try
            {
                var dto = _mapper.Map<KategorijaCreateUpdateDto>(model);
                await _service.Update(model.Id!.Value, dto);
                TempData["SuccessMessage"] = $"Kategorija '{model.Naziv}' je uspješno ažurirana.";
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
                var model = _mapper.Map<KategorijaViewModel>(dto);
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
                TempData["SuccessMessage"] = "Kategorija je uspješno obrisana.";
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
