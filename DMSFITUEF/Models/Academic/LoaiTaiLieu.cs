using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Academic
{
    public class LoaiTaiLieu : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string TenLoai { get; set; } = null!; // Ví dụ: "Giáo trình", "Slide", "Tài liệu thực hành"

        public string? MoTa { get; set; } // Mô tả chi tiết về loại tài liệu này

        // Một loại tài liệu có thể được dùng cho nhiều tài liệu môn học khác nhau
        public virtual ICollection<TaiLieuMonHoc> TaiLieuMonHocs { get; set; } = new List<TaiLieuMonHoc>();
    }
}
