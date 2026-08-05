using Microsoft.AspNetCore.Identity;

namespace DMSFITUEF.Models.ViewModels
{
    public class UserIndexVM
    {
        public string Id { get; set; } = null!;
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }

        public string? MaGV { get; set; }
        public string? HoTenGiangVien { get; set; }

        public List<string> Roles { get; set; } = new();
        public bool IsLocked { get; set; }
    }
}
