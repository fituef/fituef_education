using DMSFITUEF.Models.Profile;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Academic
{
    public class HocVi : BaseEntity
    {
        [Key]
        public int MaHocVi { get; set; }

        [Required]
        public string MaHV { get; set; } = null!; // Ví dụ: "TS, GS, PGS"
        [Required]
        public string TenHocVi { get; set; } = null!; // Ví dụ: "Tiến sĩ"
        public string Mota { get; set; } = null!; // Ví dụ: "Tiến sĩ"


        // Một loại học vị có thể thuộc về nhiều giảng viên
        public virtual ICollection<GiangVien> GiangViens { get; set; } = new List<GiangVien>();
    }
}
