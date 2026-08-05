using DMSFITUEF.Models.Academic;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.moigiang
{
    public class CapThu
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string MaCapThu { get; set; } = null!;
        // T2_T5

        [Required]
        public string TenCapThu { get; set; } = null!;
        // Thứ 2-5

        public virtual ICollection<DangKyLichDay> DangKyLichDays { get; set; } = new List<DangKyLichDay>();

        public virtual ICollection<LichLopHocPhan> LichLopHocPhans { get; set; } = new List<LichLopHocPhan>();
    }

}
