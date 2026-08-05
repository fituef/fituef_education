namespace DMSFITUEF.Models.ViewModels
{
    public class DangKyMonDayGiangVienIndexVM
    {
        public string MaGV { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string DanhSachMonHoc { get; set; } = string.Empty;
        public int SoMon { get; set; }
        public int SoDangKy { get; set; }
        public int MaHocKy { get; set; }
        public string? HocKyText { get; set; }
    }
}
