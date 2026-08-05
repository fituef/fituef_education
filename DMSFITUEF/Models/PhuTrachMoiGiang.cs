using DMSFITUEF.Models.Academic;
using DMSFITUEF.Models.moigiang;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using DMSFITUEF.Models.Profile;

namespace DMSFITUEF.Models
{ 
    public class PhuTrachMoiGiang
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int DotMoiGiangId { get; set; }

        [Required]
        public string MaNganh { get; set; }

        [Required]
        public string MaGVPhuTrach { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.Now;

        [ForeignKey(nameof(DotMoiGiangId))]
        public virtual DotMoiGiang DotMoiGiang { get; set; }

        [ForeignKey(nameof(MaNganh))]
        public virtual Nganh Nganh { get; set; }

        [ForeignKey(nameof(MaGVPhuTrach))]
        public virtual GiangVien GiangVienPhuTrach { get; set; }
    }
}
