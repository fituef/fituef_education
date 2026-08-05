using DMSFITUEF.Models.Academic;
using DMSFITUEF.Models.Profile;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.GiangVienClient
{
    public class GiangVienMonHoc : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string MaGV { get; set; } = null!;

        [Required]
        public string MaNganh { get; set; } = null!;

        [Required]
        public string MaMon { get; set; } = null!;

        [ForeignKey("MaGV")]
        public virtual GiangVien GiangVien { get; set; } = null!;

        [ForeignKey("MaNganh")]
        public virtual Nganh Nganh { get; set; } = null!;

        [ForeignKey("MaMon")]
        public virtual MonHoc MonHoc { get; set; } = null!;
    }
}
