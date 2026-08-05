using DMSFITUEF.Models.Profile;
using Microsoft.AspNetCore.Identity;

namespace DMSFITUEF.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Liên kết 1:1 với bảng GiangVien
        public virtual GiangVien? GiangVien { get; set; }
    }
}
