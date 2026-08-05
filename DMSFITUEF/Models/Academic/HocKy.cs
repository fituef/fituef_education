using DMSFITUEF.Models.moigiang;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Academic
{
    public class HocKy : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string TenHocKy { get; set; } = null!; // Ví dụ: "Học kỳ 1"
        public string NamHoc { get; set; } = null!;    // Ví dụ: "2025-2026"
        public string? Code { get; set; } = null!;    // Ví dụ: "2025-2026"
        public int ThuTu { get; set; }
        public bool HienTai { get; set; } = false;
        public bool HoanThanh { get; set; } = false;

        // Một học kỳ có nhiều lớp học được mở
        public virtual ICollection<LopHoc> LopHocs { get; set; } = new List<LopHoc>();

        public virtual ICollection<DangKyMonDay> DangKyMonDays { get; set; } = new List<DangKyMonDay>();

        public virtual ICollection<DangKyLichDay> DangKyLichDays { get; set; } = new List<DangKyLichDay>();

        public virtual ICollection<LopHocPhan> LopHocPhans { get; set; } = new List<LopHocPhan>();

    }
}
