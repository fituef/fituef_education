namespace DMSFITUEF.Models.ViewModels
{
    public class KetQuaImportMoiGiangVM
    {
        public int Id { get; set; }

        public int? MaHocKy { get; set; }
        public string? TenHocKy { get; set; }

        public string? MaMH { get; set; }
        public string? TenMH { get; set; }
        public string? NhomTo { get; set; }
        public string? TenLop { get; set; }
        public string? SheetName { get; set; }
        public string? TenNganh { get; set; }

        public DateTime NgayImport { get; set; }
        public bool DaXuLy { get; set; }

        public string? CapThu { get; set; }
        public string? TietBatDau { get; set; }

        public string? GiangVienPhanCong { get; set; }

        public List<string> MaGiangVienPhanCongList { get; set; } = new();
    }
}
