using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.ViewModels
{
    public class UserEditVM
    {
        public string Id { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = null!;

        public string? PhoneNumber { get; set; }
        public string? SelectedMaGV { get; set; }
        public bool IsLocked { get; set; }

        public List<string> SelectedRoleIds { get; set; } = new();

        public List<SelectListItem> GiangVienOptions { get; set; } = new();
        public List<SelectListItem> RoleOptions { get; set; } = new();
    }
}
