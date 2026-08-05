using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMSFITUEF.Models.Academic
{
    public class ChungChi : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string TenChungChi { get; set; } = null!; // IELTS, MOS...
        public int LoaiChungChiId { get; set; }
        [ForeignKey("LoaiChungChiId")]
        public virtual LoaiChungChi LoaiChungChi { get; set; } = null!;
    }
}
