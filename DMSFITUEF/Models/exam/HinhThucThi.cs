using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.exam
{
    public class HinhThucThi : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string MaHinhThuc { get; set; } = null!; // Ví dụ: TL, TN, TH, DATN

        [Required]
        [StringLength(100)]
        public string TenHinhThuc { get; set; } = null!; // Ví dụ: Tự luận, Trắc nghiệm, Thực hành

        public string? MoTa { get; set; } // Mô tả quy định (ví dụ: Thi tại phòng máy, thời gian 90p)

        // Liên kết tới các cấu hình đánh giá của môn học
        public virtual ICollection<HinhThucThiMonHoc> HinhThucThiMonHocs { get; set; } = new List<HinhThucThiMonHoc>();
    }
}
