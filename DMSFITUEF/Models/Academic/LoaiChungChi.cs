using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Academic
{
    public class LoaiChungChi : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string TenLoai { get; set; } = null!; // Ví dụ: Tin học văn phòng

        public string? MoTa { get; set; }

        public virtual ICollection<ChungChi> ChungChis { get; set; } = new List<ChungChi>();
    }
}
