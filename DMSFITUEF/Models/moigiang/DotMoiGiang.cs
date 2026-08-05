using DMSFITUEF.Models.Academic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMSFITUEF.Models.moigiang
{
    public class DotMoiGiang : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn học kỳ.")]
        [Display(Name = "Học kỳ")]
        public int MaHocKy { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên đợt.")]
        [StringLength(255)]
        [Display(Name = "Tên đợt")]
        public string TenDot { get; set; } = null!; 

        [StringLength(255)]
        [Display(Name = "Trưởng đơn vị")]
        public string? TruongDonVi { get; set; } = "Nguyễn Hà Giang";

        [StringLength(255)]
        [Display(Name = "Hiệu trưởng")]
        public string? HieuTruong { get; set; } = "Nguyễn Thanh Giang";

        [DataType(DataType.Date)]
        [Display(Name = "Ngày ký phụ lục")]
        public DateTime? NgayKyPhuLuc { get; set; } = DateTime.Now;

        [DataType(DataType.Date)]
        [Display(Name = "Ngày nộp đề thi")]
        public DateTime? NgayNopDeThi { get; set; } = DateTime.Now;

        // File biểu mẫu PLHĐ gắn với đợt mời giảng
        [StringLength(255)]
        [Display(Name = "Tên file biểu mẫu")]
        public string? TemplateFileName { get; set; }

        [StringLength(500)]
        [Display(Name = "Đường dẫn biểu mẫu")]
        public string? TemplateFilePath { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Ngày upload biểu mẫu")]
        public DateTime? TemplateUploadedAt { get; set; }

        [Display(Name = "Đang sử dụng")]
        public bool IsActive { get; set; } = false;

        [Display(Name = "Đã hoàn thành")]
        public bool IsCompleted { get; set; } = false;

        [DataType(DataType.DateTime)]
        [Display(Name = "Ngày hoàn thành")]
        public DateTime? CompletedAt { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Ngày mời giảng")]
        public DateTime? StartCompletedAt { get; set; }= DateTime.Now;

        [DataType(DataType.DateTime)]
        [Display(Name = "Hạn mời giảng")]
        public DateTime? DateCompletedAt { get; set; } = DateTime.Now;

        [StringLength(1000)]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }
        [StringLength(100)]
        [Display(Name = "Số PL")]
        public string? SoPhuLuc { get; set; } = "01PL";
        [StringLength(100)]
        [Display(Name = "Tên đơn vị viết tắt")]
        public string? TenDVVietTat { get; set; } = "K.CNTT";

        [ForeignKey(nameof(MaHocKy))]
        public HocKy? HocKy { get; set; }

        [NotMapped]
        public string TrangThaiHienThi
        {
            get
            {
                if (IsCompleted) return "Đã hoàn thành";
                if (IsActive) return "Đang sử dụng";
                return "Chưa kích hoạt";
            }
        }

        [NotMapped]
        public bool CoBieuMau
        {
            get
            {
                return !string.IsNullOrWhiteSpace(TemplateFilePath);
            }
        }
    }
}