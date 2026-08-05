using DMSFITUEF.Models.Profile;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Academic
{
    public class PhanCongGiangDay : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public string MaGV { get; set; } = null!;
        [ForeignKey("MaGV")]
        public virtual GiangVien GiangVien { get; set; } = null!;

        public string MaLop { get; set; } = null!;
        [ForeignKey("MaLop")]
        public virtual LopHoc LopHoc { get; set; } = null!;

        // Vai trò cụ thể trong lớp (GV chính, GV thực hành) 
        public string? VaiTro { get; set; }

        public DateTime? NgayPhanCong { get; set; }
        public string? TrangThai { get; set; } // Ví dụ: Đã xác nhận mời giảng
    }
}
