using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMSFITUEF.Models.Academic
{
    public class ChiTietLop_HinhThuc : BaseEntity
    {
        [Key]
        public int ID { get; set; }
        public string MaLop { get; set; } = null!;
        [ForeignKey("MaLop")]
        public virtual LopHoc LopHoc { get; set; } = null!;

        public int MaHinhThuc { get; set; }
        [ForeignKey("MaHinhThuc")]
        public virtual HinhThucLop HinhThucLop { get; set; } = null!;

        public int? SoTiet { get; set; } // Số tiết tương ứng cho hình thức này trong lớp
    }
}
