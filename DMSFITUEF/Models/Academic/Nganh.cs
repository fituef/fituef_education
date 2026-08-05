using DMSFITUEF.Models.Profile;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Academic
{
    public class Nganh : BaseEntity
    {
        [Key]
        public string MaNganh { get; set; } = null!; // Ví dụ: 7480201 [cite: 88]

        [Required]
        [StringLength(255)]
        public string TenNganh { get; set; } = null!;

        public string? MoTa { get; set; } // Mô tả tổng quan về ngành đào tạo

        public virtual ICollection<ChuyenNganh> ChuyenNganhs { get; set; } = new List<ChuyenNganh>();
        public virtual ICollection<KhoaHoc> KhoaHocs { get; set; } = new List<KhoaHoc>();
        public virtual ICollection<MonHoc> MonHocs { get; set; } = new List<MonHoc>();
        public virtual ICollection<GiangVien> GiangViens { get; set; } = new List<GiangVien>();
    }
}
