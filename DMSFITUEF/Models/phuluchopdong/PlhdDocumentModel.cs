namespace DMSFITUEF.Models.phuluchopdong
{
    public sealed class PlhdDocumentModel
    {
        public string SoPhuLuc { get; set; } = "";
        public string VietTatDonVi { get; set; } = "";
        public string MaHocKy { get; set; } = "";
        public DateTime NgayLap { get; set; }

        public string SoHopDong { get; set; } = "";
        public string NgayHopDong { get; set; } = "";

        public string HoTenGiangVien { get; set; } = "";
        public string HocHamHocVi { get; set; } = "";

        public string HanNopDeThi { get; set; } = "";
        public string TruongDonViMoiGiang { get; set; } = "";
        public string HieuTruong { get; set; } = "";

        public List<PlhdCourseRow> Rows { get; set; } = new();
    }

}
