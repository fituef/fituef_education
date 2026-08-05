using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMSFITUEF.Models.Academic
{
    public class KhoaHoc : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string TenKhoa { get; set; } = null!; // Ví dụ: "Khóa 2022"

        public string? MoTa { get; set; }

        public string? IdNganh { get; set; }
        [ForeignKey(nameof(IdNganh))]
        public virtual Nganh? Nganh { get; set; } 

        public string? FileMoTaCTDT { get; set; }

        public int SoLuongSinhVienDauVao { get; set; }

        public int SoLuongHienTai { get; set; }

        public string? KeHoachHocTap { get; set; }

        // --- Thông tin bổ sung về học liệu ---
        public int SoLuongMonCoSlide { get; set; } // Số lượng môn đã có bài giảng điện tử

        public int SoLuongMonCoGiaoTrinh { get; set; } // Số lượng môn đã có giáo trình/tài liệu học tập

        // Một Khóa có nhiều môn học trong chương trình đào tạo
        public virtual ICollection<MonHoc> MonHocs { get; set; } = new List<MonHoc>();
    }
}
