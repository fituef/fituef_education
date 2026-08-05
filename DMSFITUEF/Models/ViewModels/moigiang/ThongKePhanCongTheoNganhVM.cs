namespace DMSFITUEF.Models.ViewModels.moigiang
{
    public class ThongKePhanCongTheoNganhVM
    {
        public string? SheetName { get; set; }
        public string? TenNganh { get; set; }
        public int TongLop { get; set; }
        public int DaPhanCong { get; set; }
        public int ChuaPhanCong { get; set; }

        public double TyLe =>
            TongLop == 0 ? 0 : Math.Round((double)DaPhanCong / TongLop * 100, 1);
    }
}
