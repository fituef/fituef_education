using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Academic
{
    public class TaiLieuMonHoc : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public string MaMon { get; set; } = null!;
        [ForeignKey("MaMon")]
        public virtual MonHoc MonHoc { get; set; } = null!;

        [Required]
        public string TenTaiLieu { get; set; } = null!;

        // Liên kết đến bảng Loại tài liệu đã tạo trước đó
        public int MaLoaiTaiLieu { get; set; }
        [ForeignKey("MaLoaiTaiLieu")]
        public virtual LoaiTaiLieu LoaiTaiLieu { get; set; } = null!;

        // --- SỬ DỤNG KIỂU SỐ CHO NGUỒN GỐC ---
        public int NguonGoc { get; set; } // 0: UEF, 1: Ngoài, 2: Khác

        public string? DuongDan { get; set; } // Link URL hoặc Path file
        public string? MoTa { get; set; }
        public int SoLuotXem { get; set; }
    }
}
