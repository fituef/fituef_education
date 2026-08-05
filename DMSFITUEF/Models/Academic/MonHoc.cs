using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using DMSFITUEF.Models.exam;

namespace DMSFITUEF.Models.Academic
{
    public class MonHoc : BaseEntity
    {
        [Key]
        public string Id { get; set; } = null!; // Khóa chính đơn giản
        public string MaMon { get; set; } = null!;
        public string TenMon { get; set; } = null!;
        //MonHocTQ là Môn học trước có thể có hoặc không
        public string? MonHocTQ { get; set; }

        public int Slide { get; set; }
        public int GiaoTrinhUEF { get; set; }
        public int SoTinChiLT { get; set; }
        public int SoTinChiTH { get; set; }

        // Liên kết: Môn học thuộc về 1 Khóa
        public int MaKhoa { get; set; }
        [ForeignKey("MaKhoa")]
        public virtual KhoaHoc KhoaHoc { get; set; } = null!;

        public string? MaNganh { get; set; }
        [ForeignKey("MaNganh")]
        public virtual Nganh Nganh { get; set; } = null!;
        public string MoTa { get; set; } = null!;
        public int? NhomHocPhanId { get; set; }
        [ForeignKey("NhomHocPhanId")]
        public virtual NhomHocPhan? NhomHocPhan { get; set; }
        public virtual ICollection<LopHoc> LopHocs { get; set; } = new List<LopHoc>();
        public virtual ICollection<DangKyMonDay> DangKyMonDays { get; set; } = new List<DangKyMonDay>();
        // 1 môn học có nhiều hình thức đánh giá (Giữa kỳ, Cuối kỳ...)
        public virtual ICollection<HinhThucThiMonHoc> HinhThucThiMonHocs { get; set; } = new List<HinhThucThiMonHoc>();

        // 1 môn học có nhiều tài liệu (Giáo trình, Slide, Link...)
        public virtual ICollection<TaiLieuMonHoc> TaiLieuMonHocs { get; set; } = new List<TaiLieuMonHoc>();
        public virtual ICollection<SlideMonHoc> SlideMonHocs { get; set; } = new List<SlideMonHoc>();
    }
}
