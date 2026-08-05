using Microsoft.AspNetCore.Mvc.Rendering;

namespace DMSFITUEF.Models.ViewModels
{
    public class ImportTKBMoiGiangViewModel
    {
        public IFormFile? FileExcel { get; set; }

        public int? HocKyId { get; set; }

        public List<SelectListItem> HocKyList { get; set; } = new();
    }
}
