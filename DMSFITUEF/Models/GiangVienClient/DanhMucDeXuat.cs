using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMSFITUEF.Models.GiangVienClient
{
    [Table("DanhMucDeXuat")]
    public class DanhMucDeXuat
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [StringLength(200)]
        public string TenDanhMuc { get; set; }

        [StringLength(500)]
        public string MoTa { get; set; }

        public bool IsActive { get; set; } = true;

        public virtual ICollection<DeXuatGiangVien> DeXuats { get; set; }
    }
}
