namespace DMSFITUEF.Models.phuluchopdong
{
    public class PlhdGiangVienExportVm
    {
        public int MaHocKy { get; set; }
        public string TenHocKy { get; set; } = "";

        public string MaGV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public string HocHamHocVi { get; set; } = "";

        public int SoLopPhanCong { get; set; }
        public int TongSoTiet { get; set; }
    }
}
