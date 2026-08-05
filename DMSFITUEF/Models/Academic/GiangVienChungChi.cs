using DMSFITUEF.Models.Profile;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Academic
{
    public class GiangVienChungChi : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        // Chuyển về kiểu string theo ý bạn
        [Required]
        public string MaGV { get; set; } = null!;

        [ForeignKey("MaGV")]
        public virtual GiangVien GiangVien { get; set; } = null!;

        [Required]
        public int ChungChiId { get; set; }
        [ForeignKey("ChungChiId")]
        public virtual ChungChi ChungChi { get; set; } = null!;

        // --- Các thuộc tính khác giữ nguyên ---
        public string? SoHieu { get; set; }
        public DateTime? NgayCap { get; set; }
        public DateTime? NgayHetHan { get; set; }
        public string? DiemSo { get; set; }
        public string? XepLoai { get; set; }
        public string? NoiCap { get; set; }
        public int TrangThaiXacMinh { get; set; }
        public string? DuongDanFile { get; set; }
        public string? GhiChu { get; set; }
    }
}
