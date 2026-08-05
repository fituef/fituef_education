using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Academic
{
    public class ChuyenNganh : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string TenChuyenNganh { get; set; } = null!;

        [StringLength(50)]
        public string? MaChuyenNganh { get; set; } // Ví dụ: KTPM

        public string? MoTa { get; set; } // Mô tả đặc thù của chuyên ngành

        public int SoLuongSinhVien { get; set; } // Tổng số lượng sinh viên hiện tại của chuyên ngành

        // Khóa ngoại liên kết tới Ngành [cite: 96]
        public string MaNganh { get; set; } = null!;
        [ForeignKey("MaNganh")]
        public virtual Nganh Nganh { get; set; } = null!;

        // Một chuyên ngành có nhiều Khóa học (Cohort) [cite: 80]
        public virtual ICollection<KhoaHoc> KhoaHocs { get; set; } = new List<KhoaHoc>();
    }
}
