using DMSFITUEF.Models.Profile;

namespace DMSFITUEF.Models.Academic
{
    public class GV_ChuyenMon : BaseEntity
    {
        public string MaGV { get; set; } = null!;
        public int MaChuyenMon { get; set; }
        public string? FileMinhChung { get; set; } // Minh chứng năng lực chuyên môn

        public virtual GiangVien GiangVien { get; set; } = null!;
        public virtual ChuyenMon ChuyenMon { get; set; } = null!;
    }
}
