using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.moigiang
{
    public class LichLopHocPhan : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public int LopHocPhanId { get; set; }

        public int CapThuId { get; set; }

        public int CaHocId { get; set; }

        [ForeignKey("LopHocPhanId")]
        public virtual LopHocPhan LopHocPhan { get; set; } = null!;

        [ForeignKey("CapThuId")]
        public virtual CapThu CapThu { get; set; } = null!;

        [ForeignKey("CaHocId")]
        public virtual CaHoc CaHoc { get; set; } = null!;
    }
}
