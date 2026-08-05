namespace DMSFITUEF.Models.phuluchopdong
{
    public sealed class PlhdCourseRow
    {
        public int STT { get; set; }

        public string TenHocPhan { get; set; } = "";
        public string MaHocPhan { get; set; } = "";
        public string MaLopHocPhan { get; set; } = "";

        public int SoLuongSinhVien { get; set; }

        public int TietLT { get; set; }
        public int TietTH { get; set; }
        public int TietKhac { get; set; }

        public int TongTiet => TietLT + TietTH + TietKhac;

        public string ThoiGianGiangDay { get; set; } = "";
    }

}
