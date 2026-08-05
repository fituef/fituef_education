using DMSFITUEF.Models.Academic;
using DMSFITUEF.Models.Profile;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.moigiang
{
    public class DangKyLichDay : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string MaGV { get; set; } = null!;

        public int MaHocKy { get; set; }

        public int CapThuId { get; set; }

        public int CaHocId { get; set; }

        public string GhiChu { get; set; } = "";

        [ForeignKey("MaGV")]
        public virtual GiangVien GiangVien { get; set; } = null!;

        [ForeignKey("MaHocKy")]
        public virtual HocKy HocKy { get; set; } = null!;

        [ForeignKey("CapThuId")]
        public virtual CapThu CapThu { get; set; } = null!;

        [ForeignKey("CaHocId")]
        public virtual CaHoc CaHoc { get; set; } = null!;
    }
}
