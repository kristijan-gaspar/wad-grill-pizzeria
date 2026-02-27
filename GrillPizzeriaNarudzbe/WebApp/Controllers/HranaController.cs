using AutoMapper;
using BL.DTOs;
using BL.Interfaces;
using BL.Services;
using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NuGet.Protocol;
using System.Threading.Tasks;
using WebApp.Models;
using WebApp.ViewModels;

namespace WebApp.Controllers
{


    public class HranaController : Controller
    {
        private readonly IHranaService _service;
        private readonly IKategorijaService _kategorijaService;
        private readonly IAlergenService _alergenService;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public HranaController(IHranaService service, IMapper mapper, IKategorijaService kategorijaService, IAlergenService alergenService, IConfiguration configuration)
        {
            _service = service;
            _mapper = mapper;
            _kategorijaService = kategorijaService;
            _alergenService = alergenService;
            _configuration = configuration;
        }

        [Authorize(Roles = "Admin,Korisnik")]
        public async Task<IActionResult> Index()
        {
            try
            {
                var model = await SetSearchViewModel(new SearchViewModel());

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View(new SearchViewModel());

            }
        }

        [Authorize(Roles = "Admin,Korisnik")]
        public async Task<IActionResult> SearchPartial(SearchViewModel model)
        {

            try
            {
                model = await SetSearchViewModel(model);

                return PartialView(User.IsInRole("Admin")
                    ? "_HranaAdminListPartial"
                    : "_HranaUserListsPartial", model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return PartialView("_HranaUserListsPartial", new SearchViewModel());
            }
        }


        private async Task<SearchViewModel> SetSearchViewModel(SearchViewModel model)
        {
            model ??= new SearchViewModel();

            if (model.Kategorije == null || !model.Kategorije.Any())
            {
                var kategorije = await _kategorijaService.GetAll();
                model.Kategorije = kategorije.Select(k => new SelectListItem
                {
                    Value = k.Id.ToString(),
                    Text = k.Naziv
                }).ToList();
            }

            var hranaList = new List<HranaReadDto>();
            var totalCount = 0;

            hranaList = await _service.Search(model.Naziv, model.KategorijaId, model.Page, model.PageSize) as List<HranaReadDto>;
            totalCount = await _service.Count(model.Naziv, model.KategorijaId);

            model.HranaList = _mapper.Map<IEnumerable<HranaDetailsViewModel>>(hranaList);

            model.LastPage = (int)Math.Ceiling((double)totalCount / model.PageSize); 

            int expandPages = _configuration.GetValue<int>("Paging:ExpandPages", 2);
            model.FromPager = model.Page > expandPages ? model.Page - expandPages : 1;
            model.ToPager = (model.Page + expandPages) < model.LastPage
                ? model.Page + expandPages
                : model.LastPage;

            return model;

        }


        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            var model = new HranaViewModel();
            await PopulateSelects(model);
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(HranaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateSelects(model);
                return View(model);
            }
            try
            {
                var dto = _mapper.Map<HranaCreateUpdateDto>(model);
                var result = await _service.Create(dto);

                TempData["SuccessMessage"] = $"Hrana '{result.Naziv}' je uspješno dodana."; ;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                await PopulateSelects(model);
                return View(model);
            }
        }

        [Authorize(Roles = "Admin,Korisnik")]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var dto = await _service.GetById(id);
                var model = _mapper.Map<HranaDetailsViewModel>(dto);


                return User.IsInRole("Admin")
                     ? View(model)
                     : View("UserDetails", model);

            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var dto = await _service.GetById(id);
                var model = _mapper.Map<HranaViewModel>(dto);
                await PopulateSelects(model);
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(HranaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateSelects(model);
                return View(model);
            }
            try
            {
                var dto = _mapper.Map<HranaCreateUpdateDto>(model);
                await _service.Update(model.Id!.Value, dto);
                TempData["SuccessMessage"] = $"Hrana '{model.Naziv}' je uspješno ažurirana.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var dto = await _service.GetById(id);
                var model = _mapper.Map<HranaDetailsViewModel>(dto);
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _service.Delete(id);
                TempData["SuccessMessage"] = "Hrana je uspješno obrisana.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }

        }


        private async Task PopulateSelects(HranaViewModel vm)
        {
            var kategorijeItemsJson = HttpContext.Session.GetString("KategorijeListItems");
            if (kategorijeItemsJson == null)
            {
                var kategorije = await _kategorijaService.GetAll();
                vm.Kategorije = kategorije.Select(k => new SelectListItem
                {
                    Value = k.Id.ToString(),
                    Text = k.Naziv
                }).ToList();

                HttpContext.Session.SetString("KategorijeListItems", vm.Kategorije.ToJson());
            }
            else
            {
                vm.Kategorije = kategorijeItemsJson.FromJson<List<SelectListItem>>();
            }


            var alergeniItemsJson = HttpContext.Session.GetString("AlergeniListItems");
            if (alergeniItemsJson == null)
            {
                var alergeni = await _alergenService.GetAll();
                vm.AlergenOpcije = alergeni.Select(a => new CheckBoxItem
                {
                    Id = a.Id,
                    Naziv = a.Naziv,
                    IsChecked = vm.OdabraniAlergeniIds.Contains(a.Id)
                }).ToList();

                HttpContext.Session.SetString("AlergeniListItems", vm.AlergenOpcije.ToJson());
            }
            else
            {
                vm.AlergenOpcije = alergeniItemsJson.FromJson<List<CheckBoxItem>>();

                vm.AlergenOpcije.ForEach(a =>
                {
                    a.IsChecked = vm.OdabraniAlergeniIds.Contains(a.Id);
                });

            }


        }
    }
}

