using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMSFITUEF.Models.Academic
{
    public class SlideMonHoc : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string TenSlide { get; set; } = null!; // Ví dụ: "Chương 1: Tổng quan"

        public int SoChuong { get; set; } // Thứ tự chương

        [Required]
        public string DuongDanFile { get; set; } = null!; // Đường dẫn lưu trữ file

        // Khóa ngoại liên kết với Môn học
        [Required]
        public string MaMon { get; set; } = null!;
        [ForeignKey("MaMon")]
        public virtual MonHoc MonHoc { get; set; } = null!;

        public string? GhiChu { get; set; }
    }
}