using DMSFITUEF.Models.Profile;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Academic
{
    public class LanhDaoNganh : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string NamHoc { get; set; } = null!; // Ví dụ: "2025-2026"

        // Liên kết tới Ngành
        [Required]
        public string MaNganh { get; set; } = null!;
        [ForeignKey("MaNganh")]
        public virtual Nganh Nganh { get; set; } = null!;

        // Liên kết tới Trưởng ngành (Giảng viên)
        [Required]
        public string MaGV_TruongNganh { get; set; } = null!;
        [ForeignKey("MaGV_TruongNganh")]
        public virtual GiangVien TruongNganh { get; set; } = null!;

        // Liên kết tới Trợ lý ngành (Giảng viên)
        public string? MaGV_TroLyNganh { get; set; }
        [ForeignKey("MaGV_TroLyNganh")]
        public virtual GiangVien? TroLyNganh { get; set; }

        public string? GhiChu { get; set; } // Ghi chú thêm về nhiệm kỳ
        public string? KetQuaDatDuoc { get; set; } // Ghi chú thêm về nhiệm kỳ
        public string? DiemHanChe { get; set; } // Ghi chú thêm về nhiệm kỳ
    }
}
