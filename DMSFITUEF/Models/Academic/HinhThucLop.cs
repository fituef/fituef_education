using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Academic
{
    public class HinhThucLop : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string TenHinhThuc { get; set; } = null!; // Ví dụ: "Lý thuyết", "Thực hành"

        // Một hình thức có thể áp dụng cho nhiều lớp
        public virtual ICollection<ChiTietLop_HinhThuc> ChiTietLops { get; set; } = new List<ChiTietLop_HinhThuc>();
    }
}
