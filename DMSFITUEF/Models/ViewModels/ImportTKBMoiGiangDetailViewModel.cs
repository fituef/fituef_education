using DMSFITUEF.Data;
using DMSFITUEF.Models.moigiang;

namespace DMSFITUEF.Models.ViewModels
{
    public class ImportTKBMoiGiangDetailViewModel
    {
        public ImportTKBMoiGiang Import { get; set; }

        public List<GiangVienImportDto> DanhSachGiangVien { get; set; } = new();

        public List<LichHocImportDto> DanhSachLichHoc { get; set; } = new();

        public List<Dictionary<string, string?>> DuLieuGoc { get; set; } = new();
        public List<GiangVienPhanCongDto> DanhSachGiangVienDaPhanCong { get; set; } = new();
    }
}
