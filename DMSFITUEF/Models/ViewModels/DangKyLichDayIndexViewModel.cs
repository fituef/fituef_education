namespace DMSFITUEF.Models.ViewModels
{
    public class DangKyLichDayIndexViewModel
    {
        public string MaGV { get; set; } = null!;
        public string HoTenGV { get; set; } = "";
        public int MaHocKy { get; set; }
        public string TenHocKy { get; set; } = "";
        public int CapThuId { get; set; }
        public string TenThu { get; set; } = "";
        public int SoCa { get; set; }
    }
    public class CaHocItemViewModel
    {
        public int Id { get; set; }
        public string TenCa { get; set; } = "";
        public string GioHoc { get; set; } = "";
        public string GhiChu { get; set; } = "";
    }
}
