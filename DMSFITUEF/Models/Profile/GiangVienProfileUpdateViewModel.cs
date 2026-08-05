using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Profile
{
    public class GiangVienProfileUpdateViewModel
    {
        public string MaGV { get; set; } = "";
        public string HoTen { get; set; } = "";

        public string? HinhAnh { get; set; }

        public string? CCCD { get; set; }
        public string? SoTaiKhoan { get; set; }
        public string? TenNganHang { get; set; }
        public string? ChiNhanh { get; set; }

        public int? MaHocVi { get; set; }
        public string? ChuyenNganhHocVi { get; set; }
        public string? NoiDaoTao { get; set; }
        public int? NamNhan { get; set; }
        public string? FileMinhChungHocVi { get; set; }

        public string? NganhId { get; set; }
        public string? SoHopDong { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NgayKyHopDong { get; set; }
    }
}
