using DMSFITUEF.Models.Academic;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.moigiang
{
    public class CaHoc
    {
        [Key]
        public int Id { get; set; }

        public int SoCa { get; set; }
        // 1 2 3 4
        public string TenCa { get; set; }
        public int TietBatDau { get; set; }
        public string GioBatDau { get; set; } = "";
        public string GioKetThuc { get; set; } = "";

        public virtual ICollection<DangKyLichDay> DangKyLichDays { get; set; } = new List<DangKyLichDay>();

        public virtual ICollection<LichLopHocPhan> LichLopHocPhans { get; set; } = new List<LichLopHocPhan>();
    }

}
