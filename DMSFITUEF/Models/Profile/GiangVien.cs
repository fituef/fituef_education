using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using DMSFITUEF.Models.Academic;

namespace DMSFITUEF.Models.Profile
{
    public class GiangVien : BaseEntity
    {
        [Key]
        [StringLength(20)]
        public string MaGV { get; set; } = null!;

        [Required]
        public string HoTen { get; set; } = null!;
        public string? HinhAnh { get; set; } // Hình ảnh cá nhân

        // --- Thông tin cá nhân & Ngân hàng ---
        public string? CCCD { get; set; }
        public string? SoTaiKhoan { get; set; }
        public string? TenNganHang { get; set; }
        public string? ChiNhanh { get; set; }

        // --- Thông tin Học vị duy nhất ---
        public int? MaHocVi { get; set; } // Liên kết tới danh mục HocVi
        [ForeignKey("MaHocVi")]
        public virtual HocVi? HocVi { get; set; }

        public string? ChuyenNganhHocVi { get; set; }
        public string? NoiDaoTao { get; set; }
        public int? NamNhan { get; set; }
        public string? FileMinhChungHocVi { get; set; } // Minh chứng học vị (PDF/Ảnh)

        // --- Liên kết Identity ---
        public string? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }

        public string? NganhId { get; set; }
        [ForeignKey("NganhId")]
        public virtual Nganh? Nganh { get; set; }

        public string? SoHopDong { get; set; }
        public DateTime? NgayKyHopDong { get; set; }

        // --- Các quan hệ khác ---
        public virtual ICollection<ChungChi> ChungChis { get; set; } = new List<ChungChi>();
        public virtual ICollection<GV_ChuyenMon> GV_ChuyenMons { get; set; } = new List<GV_ChuyenMon>();
        public virtual ICollection<KinhNghiemGiangDay> KinhNghiems { get; set; } = new List<KinhNghiemGiangDay>();
    }
}
