using DMSFITUEF.Models.Profile;

namespace DMSFITUEF.Models.moigiang
{
    public class PhanCongGiangVien
    {
        public int Id { get; set; }

        public int LopHocPhanId { get; set; }

        public LopHocPhan LopHocPhan { get; set; }

        public string GiangVienId { get; set; }

        public GiangVien GiangVien { get; set; }
        public int? SoTietChuan { get; set; }
        public int? SoTietThucTe { get; set; }

        public string? VaiTro { get; set; }

        public DateTime NgayPhanCong { get; set; } = DateTime.Now;
    }
}
