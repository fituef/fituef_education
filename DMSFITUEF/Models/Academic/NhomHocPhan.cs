using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMSFITUEF.Models.Academic
{
    public class NhomHocPhan : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string TenNhom { get; set; } = null!; // Ví dụ: "Kiến thức chuyên ngành"

        // Liên kết theo khóa (Mỗi khóa có tập hợp nhóm riêng)
        [Required]
        public int MaKhoa { get; set; }
        [ForeignKey("MaKhoa")]
        public virtual KhoaHoc KhoaHoc { get; set; } = null!;

        public string? MoTa { get; set; }

        // Một nhóm có nhiều môn học
        public virtual ICollection<MonHoc> MonHocs { get; set; } = new List<MonHoc>();
    }
}