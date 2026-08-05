namespace DMSFITUEF.Models.HomeDashboard
{
    public class HomeDashboardViewModel
    {
        public string? HoTenNguoiDung { get; set; }
        public string? VaiTro { get; set; }

        public int TongGiangVien { get; set; }
        public int TongMonHoc { get; set; }
        public int TongLopHocPhan { get; set; }
        public int TongLopDaPhanCong { get; set; }
        public int TongLopChuaPhanCong { get; set; }
        public int TongDangKyMonDay { get; set; }

        public string? HocKyHienTai { get; set; }
        public string? DotMoiGiangDangMo { get; set; }

        public List<DashboardClassItem> LopChuaPhanCongGanDay { get; set; } = new();
        public List<DashboardClassItem> LopDaPhanCongGanDay { get; set; } = new();

        public int TongDotMoiGiang { get; set; }
        public int TongLopTrongDotDangMo { get; set; }
        public int TongGiangVienDaDangKy { get; set; }
        public int TongGiangVienChuaDangKy { get; set; }
        public int TongMonCoSlide { get; set; }
        public int TongMonCoGiaoTrinh { get; set; }
        public int? maHK { get; set; }

        public decimal TyLePhanCong { get; set; }

        public List<HocPhanTheoHocKyChartItem> BieuDoHocPhanTheoHocKy { get; set; } = new();


        public List<DashboardMonDangKyItem> MonDaDangKy { get; set; } = new();
    }
}
