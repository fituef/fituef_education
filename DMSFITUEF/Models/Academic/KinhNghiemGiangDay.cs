using DMSFITUEF.Models.Profile;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Academic
{
    public class KinhNghiemGiangDay : BaseEntity
    {
        [Key]
        public int MaKN { get; set; }

        [Required]
        public string MaGV { get; set; } = null!;

        [ForeignKey("MaGV")]
        public virtual GiangVien GiangVien { get; set; } = null!;

        [Required]
        [StringLength(255)]
        public string DonVi { get; set; } = null!; // Tên trường hoặc tổ chức từng công tác 

        [StringLength(100)]
        public string? ThoiGian { get; set; } // Ví dụ: "09/2020 - 06/2024"

        public string? ChucVu { get; set; } // Vị trí đảm nhiệm (Giảng viên, Trưởng bộ môn...)

        public string? MoTa { get; set; } // Chi tiết các học phần hoặc dự án đã đảm nhận
    }
}
