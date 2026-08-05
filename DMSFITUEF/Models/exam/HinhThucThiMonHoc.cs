using DMSFITUEF.Models.Academic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.exam
{
    public class HinhThucThiMonHoc: BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public string MaMon { get; set; } = null!;
        [ForeignKey("MaMon")]
        public virtual MonHoc MonHoc { get; set; } = null!;

        [Required]
        public string TenHinhThuc { get; set; } = null!; // "Giữa kỳ", "Cuối kỳ"

        public int TrongSo { get; set; } // 30%, 50%, 60%

        // --- LIÊN KẾT HÌNH THỨC THI ---
        public int? MaHinhThucThi { get; set; }
        [ForeignKey("MaHinhThucThi")]
        public virtual HinhThucThi? HinhThucThi { get; set; }
    }
}
