using DMSFITUEF.Models.Profile;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Academic
{
    public class DangKyMonDay : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public string MaGV { get; set; } = null!;
        public string MaMon { get; set; } = null!;

        public int MaHocKy { get; set; }

        public int SoNamKinhNghiem { get; set; } = 0;
        public string GhiChu { get; set; } = "";

        [ForeignKey("MaGV")]
        public virtual GiangVien GiangVien { get; set; } = null!;

        [ForeignKey("MaMon")]
        public virtual MonHoc MonHoc { get; set; } = null!;

        [ForeignKey("MaHocKy")]
        public virtual HocKy HocKy { get; set; } = null!;
    }
}
