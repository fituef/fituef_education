using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.ViewModels
{
    public class DangKyLichDayCreateVM
    {
        [Required]
        public string MaGV { get; set; } = null!;

        [Required]
        public int MaHocKy { get; set; }

        [Required]
        public int CapThuId { get; set; }

        [Required]
        public List<int> CaHocIds { get; set; } = new();

        public string GhiChu { get; set; } = "";
    }
}
