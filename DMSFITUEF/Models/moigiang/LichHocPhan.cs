namespace DMSFITUEF.Models.moigiang
{
    public class LichHocPhan
    {
        public int Id { get; set; }

        public int LopHocPhanId { get; set; }

        public LopHocPhan LopHocPhan { get; set; }

        public string? ThuKieuSo { get; set; }

        public int? TietBD { get; set; }

        public int? SoTiet { get; set; }

        public string? GioHoc { get; set; }

        public string? MaPH { get; set; }

        public string? TenPH { get; set; }

        public string? DSTuanHoc { get; set; }

        public string? NgayBD { get; set; }

        public string? NgayKT { get; set; }

        public string? TuanBD { get; set; }

        public string? TuanKT { get; set; }

        public int? TongTietTKB { get; set; }
    }
}
