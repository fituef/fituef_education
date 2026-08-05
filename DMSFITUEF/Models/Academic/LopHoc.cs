using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Academic
{
    public class LopHoc : BaseEntity
    {
        [Key]
        public string MaLop { get; set; } = null!;

        public string MaMon { get; set; } = null!;
        [ForeignKey("MaMon")]
        public virtual MonHoc MonHoc { get; set; } = null!;

        public int MaHocKy { get; set; }
        [ForeignKey("MaHocKy")]
        public virtual HocKy HocKy { get; set; } = null!;

        public int SiSo { get; set; }

        // --- Quản lý kết quả (3 điểm thành phần) ---
        public string? DiemQuaTrinh { get; set; }
        public string? DiemGiuaKy { get; set; }
        public string? DiemCuoiKy { get; set; }

        public string? FileKetQuaDiem { get; set; } // Đường dẫn file upload kết quả điểm
        public string? NhanXetGiangVien { get; set; } // Nhận xét theo tiêu chí

        // Danh sách phân công giảng viên
        public virtual ICollection<PhanCongGiangDay> PhanCongs { get; set; } = new List<PhanCongGiangDay>();
    }
}
