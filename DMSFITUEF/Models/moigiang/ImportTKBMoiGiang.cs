using DMSFITUEF.Models.Academic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMSFITUEF.Models.moigiang
{
    public class ImportTKBMoiGiang
    {
        public int Id { get; set; }

        [StringLength(20)]
        public int? MaHocKy { get; set; }

        [StringLength(50)]
        public string? MaMH { get; set; }

        [StringLength(500)]
        public string? TenMH { get; set; }

        [StringLength(50)]
        public string? NhomTo { get; set; }

        public string? TenLop { get; set; }

        public string? DanhSachGiangVienJson { get; set; }

        public string? DanhSachLichHocJson { get; set; }

        public string? DuLieuGocJson { get; set; }

        [StringLength(255)]
        public string? SheetName { get; set; }

        [StringLength(500)]
        public string? FileName { get; set; }

        public DateTime NgayImport { get; set; } = DateTime.Now;

        public bool DaXuLy { get; set; } = false;

        public string? LoiXuLy { get; set; }
        public string? MaNganh { get; set; }
        public string? TenNganh { get; set; }
        [ForeignKey("MaNganh")]
        public virtual Nganh? Nganh { get; set; }
    }
}
