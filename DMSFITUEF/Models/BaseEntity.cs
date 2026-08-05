namespace DMSFITUEF.Models
{
    public class BaseEntity
    {
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime NgayCapNhat { get; set; } = DateTime.Now;
        public int TrangThai { get; set; } = 1; // 1: Active, 0: Soft Delete
    }
}
