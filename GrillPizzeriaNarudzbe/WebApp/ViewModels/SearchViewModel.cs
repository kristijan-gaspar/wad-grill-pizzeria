using DAL.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.ViewModels
{
    public class SearchViewModel
    {
        public string? Naziv { get; set; }
        public int? KategorijaId { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int FromPager { get; set; }
        public int ToPager { get; set; }
        public int LastPage { get; set; }

        public IEnumerable<SelectListItem> Kategorije { get; set; } = new List<SelectListItem>();
        public IEnumerable<HranaDetailsViewModel> HranaList { get; set; } = new List<HranaDetailsViewModel>();


    }
}
