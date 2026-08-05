using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Academic
{
    public class ChuyenMon : BaseEntity
    {
        [Key]
        public int MaChuyenMon { get; set; }
        public string TenChuyenMon { get; set; } = null!; 
        
        public virtual ICollection<GV_ChuyenMon> GV_ChuyenMons { get; set; } = new List<GV_ChuyenMon>();
    }
}
