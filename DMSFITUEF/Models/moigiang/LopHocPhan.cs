using DMSFITUEF.Models.Academic;

namespace DMSFITUEF.Models.moigiang
{
    public class LopHocPhan
    {
        public int Id { get; set; }

        public int? MaHocKy { get; set; }

        public string? MaMH { get; set; }

        public string? TenMH { get; set; }

        public string? NhomTo { get; set; }

        public string? TenLop { get; set; }

        public int? SiSoDangKy { get; set; }

        public int? TongSoSinhVien { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;
        public MonHoc? MonHoc { get; set; }
        public HocKy? HocKy { get; set; }
        public string? MaDotPhuLuc { get; set; }

        public ICollection<LichHocPhan> LichHocPhans { get; set; } = new List<LichHocPhan>();

        public ICollection<PhanCongGiangVien> PhanCongGiangViens { get; set; } = new List<PhanCongGiangVien>();
    }
}
