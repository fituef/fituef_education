using DMSFITUEF.Data;
using DMSFITUEF.Models.Emails;
using DMSFITUEF.Models;
using DMSFITUEF.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class AccountClientController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IEmailService _emailService;

        public AccountClientController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IEmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _emailService = emailService;
        }


        [HttpGet]
        public async Task<IActionResult> ResetPassword(string email, string token)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
                {
                    TempData["Error"] = "Liên kết đặt lại mật khẩu không hợp lệ.";
                    return RedirectToAction("ForgotPassword");
                }

                var resetToken = await _context.PasswordResetTokens
                    .FirstOrDefaultAsync(x =>
                        x.Email == email &&
                        x.Token == token &&
                        x.IsUsed == false &&
                        x.ExpiredAt > DateTime.Now);

                if (resetToken == null)
                {
                    TempData["Error"] = "Liên kết đặt lại mật khẩu đã hết hạn hoặc không hợp lệ.";
                    return RedirectToAction("ForgotPassword");
                }

                var model = new ResetPasswordViewModel
                {
                    Email = email,
                    Token = token
                };

                return View(model);
            }
            catch
            {
                return View("Error", "Hãy truy cập lại sau");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var resetToken = await _context.PasswordResetTokens
                    .FirstOrDefaultAsync(x =>
                        x.Email == model.Email &&
                        x.Token == model.Token &&
                        x.IsUsed == false &&
                        x.ExpiredAt > DateTime.Now);

                if (resetToken == null)
                {
                    TempData["Error"] = "Liên kết đặt lại mật khẩu đã hết hạn hoặc không hợp lệ.";
                    return RedirectToAction("ForgotPassword");
                }

                var user2 = await _context.Users
                    .FirstOrDefaultAsync(x => x.Email == model.Email);

                if (user2 == null)
                {
                    TempData["Error"] = "Không tìm thấy tài khoản.";
                    return RedirectToAction("ForgotPassword");
                }

                var user = await _userManager.FindByIdAsync(user2.Id);
                if (user == null)
                    return NotFound();

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

                if (!result.Succeeded)
                {
                    foreach (var err in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, err.Description);
                    }
                    return View(model);
                }
                // tùy chọn: mở khóa user sau khi reset mật khẩu
                user.LockoutEnd = null;
                user.AccessFailedCount = 0;

                var updateResult = await _userManager.UpdateAsync(user);

                TempData["Success"] = "Đặt lại mật khẩu thành công. Vui lòng đăng nhập lại.";
                return Redirect("/identity/account/login");
            }
            catch
            {
                return View("Error", "Hãy truy cập lại sau");
            }
        }

    }
}
