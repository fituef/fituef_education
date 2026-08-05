using DMSFITUEF.Models.Academic;
using DMSFITUEF.Models.Profile;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using DMSFITUEF.Models.moigiang;

namespace DMSFITUEF.Models.GiangVienClient
{
    public class DeXuatGiangVien
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Giảng viên")]
        public string MaGV { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn học kỳ")]
        [Display(Name = "Học kỳ")]
        public int HocKyId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục đề xuất")]
        [Display(Name = "Danh mục")]
        public int DanhMucDeXuatId { get; set; }

        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        [StringLength(250)]
        [Display(Name = "Tiêu đề")]
        public string TieuDe { get; set; }

        [Required(ErrorMessage = "Nội dung không được để trống")]
        [Display(Name = "Nội dung đề xuất")]
        public string NoiDung { get; set; }

        [Display(Name = "Phản hồi")]
        public string? PhanHoi { get; set; }

        [Display(Name = "Ngày gửi")]
        public DateTime NgayGui { get; set; } = DateTime.Now;

        [Display(Name = "Ngày phản hồi")]
        public DateTime? NgayPhanHoi { get; set; }

        [StringLength(100)]
        public string? NguoiPhanHoi { get; set; }

        /// <summary>
        /// 1-Chờ phản hồi
        /// 2-Đã phản hồi
        /// 3-Đã đóng
        /// </summary>
        public int TrangThai { get; set; } = 1;

        #region Navigation

        [ForeignKey(nameof(MaGV))]
        public virtual GiangVien GiangVien { get; set; }

        [ForeignKey(nameof(HocKyId))]
        public virtual HocKy HocKy { get; set; }

        [ForeignKey(nameof(DanhMucDeXuatId))]
        public virtual DanhMucDeXuat DanhMucDeXuat { get; set; }
        public int? DotMoiGiangId { get; set; }

        public string? MaNganh { get; set; }

        public int CapXuLy { get; set; } = 1;

        public string? MaGVPhuTrachXuLy { get; set; }

        public DateTime? NgayChuyenAdmin { get; set; }

        [StringLength(500)]
        public string? LyDoChuyenAdmin { get; set; }

        [ForeignKey(nameof(DotMoiGiangId))]
        public virtual DotMoiGiang? DotMoiGiang { get; set; }

        [ForeignKey(nameof(MaNganh))]
        public virtual Nganh? Nganh { get; set; }

        [ForeignKey(nameof(MaGVPhuTrachXuLy))]
        public virtual GiangVien? GiangVienPhuTrachXuLy { get; set; }
        #endregion
    }
}
