using Microsoft.AspNetCore.Mvc.Rendering;

namespace DMSFITUEF.Models.ViewModels
{
    public class PhanCongImportViewModel
    {
        public int ImportId { get; set; }

        public int? MaHocKy { get; set; }
        public string? MaMH { get; set; }
        public string? TenMH { get; set; }
        public string? NhomTo { get; set; }
        public string? TenLop { get; set; }
        public bool CoThucHanh { get; set; }

        public string GiangVienLyThuyetId { get; set; }
        public string GiangVienThucHanhId { get; set; }
        public string? GhiChuLocGiangVien { get; set; }

        public List<SelectListItem> GiangVienList { get; set; } = new();
    }
}
