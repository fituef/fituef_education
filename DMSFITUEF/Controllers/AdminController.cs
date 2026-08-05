using DMSFITUEF.Data;
using DMSFITUEF.Models;
using DMSFITUEF.Models.Emails;
using DMSFITUEF.Models.Profile;
using DMSFITUEF.Models.ViewModels;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using MimeKit;
using NuGet.Common;

namespace DMSFITUEF.Controllers
{
    [Authorize(Roles = "FACULTY_ADMIN,FACULTY_CHIEF_SECRETARY,FACULTY_SECRETARY")]
    [Route("nguoi-dung")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IEmailService _emailService;

        public AdminController(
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
        [HttpGet("send-email/{email}")]
        public async Task<IActionResult> SendMail(string email)
        {

            var token = Helper.GenerateToken();

            _context.PasswordResetTokens.Add(new PasswordResetToken
            {
                Email = email,
                Token = token,
                CreatedAt = DateTime.Now,
                ExpiredAt = DateTime.Now.AddMinutes(30),
                IsUsed = false
            });

            await _context.SaveChangesAsync();

            var user = await _userManager.Users
               .FirstOrDefaultAsync(x => x.Email == email);

            GiangVien gv = new GiangVien();
            if (user != null)
                gv = _context.GiangViens.Where(s => s.UserId == user.Id).FirstOrDefault();
            else
                return NotFound();

            var resetUrl = Url.Action(
            "ResetPassword",
            "AccountClient",
    new { token = token, email =email},
    Request.Scheme);

            var body = MailTemaplate.ResetPasswordTemplate(
                gv.HoTen,
                resetUrl,
            30);

            await _emailService.SendEmailAsync(
                user.Email,
                "Yêu cầu đặt lại mật khẩu",
                body);


            //await _emailService.SendEmailAsync(
            //    "hieuhv1902@gmail.com",
            //    "Đăng ký thành công",
            //    "<h2>Xin chào!</h2><br/>Bạn đã đăng ký thành công.");

            return Content("Đã gửi mail");
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(string? TuKhoa, string? Role, int? TrangThai, int page = 1)
        {
            int pageSize = 10;

            var users = await _userManager.Users
                .OrderBy(x => x.UserName)
                .ToListAsync();

            var giangViens = await _context.GiangViens
                .AsNoTracking()
                .ToListAsync();

            var userRoles = await _context.UserRoles
                .AsNoTracking()
                .ToListAsync();

            var roles = await _context.Roles
                .AsNoTracking()
                .ToListAsync();

            var model = users.Select(u =>
            {
                var gv = giangViens.FirstOrDefault(x => x.UserId == u.Id);

                var roleNames = userRoles
                    .Where(ur => ur.UserId == u.Id)
                    .Join(roles,
                        ur => ur.RoleId,
                        r => r.Id,
                        (ur, r) => r.Name)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x!)
                    .ToList();

                bool isLocked = u.LockoutEnd.HasValue && u.LockoutEnd > DateTimeOffset.UtcNow;

                return new UserIndexVM
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    MaGV = gv?.MaGV,
                    HoTenGiangVien = gv?.HoTen,
                    Roles = roleNames,
                    IsLocked = isLocked
                };
            }).ToList();

            if (!string.IsNullOrWhiteSpace(TuKhoa))
            {
                string kw = TuKhoa.Trim().ToLower();
                model = model.Where(x =>
                        (!string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower().Contains(kw)) ||
                        (!string.IsNullOrEmpty(x.Email) && x.Email.ToLower().Contains(kw)) ||
                        (!string.IsNullOrEmpty(x.MaGV) && x.MaGV.ToLower().Contains(kw)) ||
                        (!string.IsNullOrEmpty(x.HoTenGiangVien) && x.HoTenGiangVien.ToLower().Contains(kw))
                    )
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(Role))
            {
                model = model.Where(x => x.Roles.Contains(Role)).ToList();
            }

            if (TrangThai.HasValue)
            {
                if (TrangThai.Value == 1)
                    model = model.Where(x => !x.IsLocked).ToList();
                else if (TrangThai.Value == 0)
                    model = model.Where(x => x.IsLocked).ToList();
            }

            int totalRecord = model.Count;

            var data = model
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalRecord = totalRecord;
            ViewBag.TuKhoa = TuKhoa;
            ViewBag.Role = Role;
            ViewBag.TrangThai = TrangThai;
            ViewBag.DSRoles = await _roleManager.Roles.OrderBy(x => x.Name).ToListAsync();

            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLock(string id, int status)
        {
            if (string.IsNullOrEmpty(id))
            {
                return Json(new { success = false, message = "Không tìm thấy tài khoản." });
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return Json(new { success = false, message = "Tài khoản không tồn tại." });
            }

            user.LockoutEnabled = true;

            if (status == 0)
            {
                user.LockoutEnd = DateTimeOffset.UtcNow.AddYears(100);
            }
            else
            {
                user.LockoutEnd = null;
            }

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                return Json(new
                {
                    success = false,
                    message = string.Join("; ", result.Errors.Select(x => x.Description))
                });
            }

            return Json(new
            {
                success = true,
                message = status == 0 ? "Đã khóa tài khoản." : "Đã mở khóa tài khoản."
            });
        }
        [HttpGet("them-moi")]
        public async Task<IActionResult> Create()
        {
            var model = new UserCreateVM();

            model.RoleOptions = await _roleManager.Roles
                .OrderBy(x => x.Name)
                .Select(r => new SelectListItem
                {
                    Value = r.Name!,
                    Text = r.Name!
                })
                .ToListAsync();

            model.GiangVienOptions = await _context.GiangViens
                .Where(x => x.UserId == null)
                .OrderBy(x => x.HoTen)
                .Select(x => new SelectListItem
                {
                    Value = x.MaGV,
                    Text = x.MaGV + " - " + x.HoTen
                })
                .ToListAsync();

            return View(model);
        }
        private async Task LoadCreateData(UserCreateVM model)
        {
            model.RoleOptions = await _roleManager.Roles
                .OrderBy(x => x.Name)
                .Select(r => new SelectListItem
                {
                    Value = r.Id,
                    Text = r.Name!,
                    Selected = model.SelectedRoleIds.Contains(r.Id)
                })
                .ToListAsync();

            model.GiangVienOptions = await _context.GiangViens
                .Where(x => x.UserId == null)
                .OrderBy(x => x.HoTen)
                .Select(x => new SelectListItem
                {
                    Value = x.MaGV,
                    Text = x.MaGV + " - " + x.HoTen,
                    Selected = x.MaGV == model.SelectedMaGV
                })
                .ToListAsync();
        }

        [HttpPost("them-moi")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateVM model)
        {
            await LoadCreateData(model);

            if (!ModelState.IsValid)
                return View(model);

            var existedByUserName = await _userManager.FindByNameAsync(model.UserName);
            if (existedByUserName != null)
            {
                ModelState.AddModelError("UserName", "Tên đăng nhập đã tồn tại.");
                return View(model);
            }

            var existedByEmail = await _userManager.Users
                .FirstOrDefaultAsync(x => x.Email == model.Email);
            if (existedByEmail != null)
            {
                ModelState.AddModelError("Email", "Email đã tồn tại.");
                return View(model);
            }

            if (!string.IsNullOrEmpty(model.SelectedMaGV))
            {
                var gv = await _context.GiangViens.FirstOrDefaultAsync(x => x.MaGV == model.SelectedMaGV);
                if (gv == null)
                {
                    ModelState.AddModelError("SelectedMaGV", "Giảng viên không tồn tại.");
                    return View(model);
                }

                if (!string.IsNullOrEmpty(gv.UserId))
                {
                    ModelState.AddModelError("SelectedMaGV", "Giảng viên này đã được gán tài khoản.");
                    return View(model);
                }
            }

            var selectedRoles = await _roleManager.Roles
                .Where(r => model.SelectedRoleIds.Contains(r.Id))
                .ToListAsync();

            if (selectedRoles.Count != model.SelectedRoleIds.Count)
            {
                ModelState.AddModelError("", "Có quyền không hợp lệ trong dữ liệu gửi lên.");
                return View(model);
            }

            var roleNames = selectedRoles
                .Where(r => !string.IsNullOrWhiteSpace(r.Name))
                .Select(r => r.Name!)
                .Distinct()
                .ToList();

            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                EmailConfirmed = true,
                LockoutEnabled = true
            };

            var createResult = await _userManager.CreateAsync(user, model.Password);

            if (!createResult.Succeeded)
            {
                foreach (var err in createResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, err.Description);
                }
                return View(model);
            }

            if (roleNames.Any())
            {
                foreach (var roleName in roleNames)
                {
                    if (!await _roleManager.RoleExistsAsync(roleName))
                    {
                        await _userManager.DeleteAsync(user);
                        ModelState.AddModelError("", $"Quyền {roleName} không tồn tại.");
                        return View(model);
                    }

                    var addRoleResult = await _userManager.AddToRoleAsync(user, roleName);

                    if (!addRoleResult.Succeeded)
                    {
                        foreach (var err in addRoleResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, err.Description);
                        }

                        await _userManager.DeleteAsync(user);
                        return View(model);
                    }
                }
            }

            if (!string.IsNullOrEmpty(model.SelectedMaGV))
            {
                var gv = await _context.GiangViens.FirstOrDefaultAsync(x => x.MaGV == model.SelectedMaGV);
                if (gv != null)
                {
                    gv.UserId = user.Id;
                    await _context.SaveChangesAsync();
                }
            }

            TempData["Success"] = "Tạo tài khoản thành công.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet("cap-nhat/{id}")]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var currentRoleNames = await _userManager.GetRolesAsync(user);

            var currentRoleIds = await _roleManager.Roles
                .Where(r => currentRoleNames.Contains(r.Name!))
                .Select(r => r.Id)
                .ToListAsync();

            var currentGiangVien = await _context.GiangViens
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == user.Id);

            var model = new UserEditVM
            {
                Id = user.Id,
                UserName = user.UserName ?? "",
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber,
                SelectedMaGV = currentGiangVien?.MaGV,
                SelectedRoleIds = currentRoleIds,
                IsLocked = user.LockoutEnd.HasValue && user.LockoutEnd > DateTimeOffset.UtcNow
            };

            await LoadEditData(model, user.Id, currentGiangVien?.MaGV);

            return View(model);
        }
        [HttpPost("cap-nhat")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserEditVM model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
                return NotFound();

            model.SelectedRoleIds ??= new List<string>();
            await LoadEditData(model, user.Id);

            if (!ModelState.IsValid)
                return View(model);

            var existedByUserName = await _userManager.Users
                .FirstOrDefaultAsync(x => x.UserName == model.UserName && x.Id != model.Id);
            if (existedByUserName != null)
            {
                ModelState.AddModelError("UserName", "Tên đăng nhập đã tồn tại.");
                return View(model);
            }

            var existedByEmail = await _userManager.Users
                .FirstOrDefaultAsync(x => x.Email == model.Email && x.Id != model.Id);
            if (existedByEmail != null)
            {
                ModelState.AddModelError("Email", "Email đã tồn tại.");
                return View(model);
            }

            if (!string.IsNullOrEmpty(model.SelectedMaGV))
            {
                var gvCheck = await _context.GiangViens.FirstOrDefaultAsync(x => x.MaGV == model.SelectedMaGV);

                if (gvCheck == null)
                {
                    ModelState.AddModelError("SelectedMaGV", "Giảng viên không tồn tại.");
                    return View(model);
                }

                if (!string.IsNullOrEmpty(gvCheck.UserId) && gvCheck.UserId != user.Id)
                {
                    ModelState.AddModelError("SelectedMaGV", "Giảng viên này đã được gán cho tài khoản khác.");
                    return View(model);
                }
            }

            var selectedRoles = await _roleManager.Roles
                .Where(r => model.SelectedRoleIds.Contains(r.Id))
                .ToListAsync();

            if (selectedRoles.Count != model.SelectedRoleIds.Count)
            {
                ModelState.AddModelError("", "Có quyền không hợp lệ trong dữ liệu gửi lên.");
                return View(model);
            }

            var selectedRoleNames = selectedRoles
                .Where(r => !string.IsNullOrWhiteSpace(r.Name))
                .Select(r => r.Name!)
                .Distinct()
                .ToList();

            user.UserName = model.UserName;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.LockoutEnabled = true;
            user.LockoutEnd = model.IsLocked ? DateTimeOffset.UtcNow.AddYears(100) : null;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                foreach (var err in updateResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, err.Description);
                }
                return View(model);
            }

            // XÓA TOÀN BỘ ROLE CŨ
            var currentRoleNames = await _userManager.GetRolesAsync(user);
            if (currentRoleNames.Any())
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoleNames);
                if (!removeResult.Succeeded)
                {
                    foreach (var err in removeResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, err.Description);
                    }
                    return View(model);
                }
            }

            // ADD LẠI ROLE MỚI
            foreach (var roleName in selectedRoleNames)
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    ModelState.AddModelError("", $"Quyền {roleName} không tồn tại.");
                    return View(model);
                }

                var addResult = await _userManager.AddToRoleAsync(user, roleName);
                if (!addResult.Succeeded)
                {
                    foreach (var err in addResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, err.Description);
                    }
                    return View(model);
                }
            }

            // Cập nhật giảng viên
            var oldGiangViens = await _context.GiangViens
                .Where(x => x.UserId == user.Id)
                .ToListAsync();

            foreach (var item in oldGiangViens)
            {
                item.UserId = null;
            }

            if (!string.IsNullOrEmpty(model.SelectedMaGV))
            {
                var gv = await _context.GiangViens.FirstOrDefaultAsync(x => x.MaGV == model.SelectedMaGV);
                if (gv != null)
                {
                    gv.UserId = user.Id;
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật tài khoản thành công.";
            return RedirectToAction(nameof(Index));
        }
        private async Task LoadEditData(UserEditVM model, string userId, string? currentMaGV = null)
        {
            model.SelectedRoleIds ??= new List<string>();

            model.RoleOptions = await _roleManager.Roles
                .OrderBy(x => x.Name)
                .Select(r => new SelectListItem
                {
                    Value = r.Id,
                    Text = r.Name!,
                    Selected = model.SelectedRoleIds.Contains(r.Id)
                })
                .ToListAsync();

            var giangVienList = await _context.GiangViens
                .AsNoTracking()
                .Where(x => x.UserId == null || x.UserId == userId)
                .OrderBy(x => x.HoTen)
                .Select(x => new SelectListItem
                {
                    Value = x.MaGV,
                    Text = x.MaGV + " - " + x.HoTen
                })
                .ToListAsync();

            // Ép thêm giảng viên hiện tại nếu chưa có trong list
            if (!string.IsNullOrEmpty(currentMaGV) && !giangVienList.Any(x => x.Value == currentMaGV))
            {
                var currentGiangVien = await _context.GiangViens
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.MaGV == currentMaGV);

                if (currentGiangVien != null)
                {
                    giangVienList.Insert(0, new SelectListItem
                    {
                        Value = currentGiangVien.MaGV,
                        Text = currentGiangVien.MaGV + " - " + currentGiangVien.HoTen
                    });
                }
            }

            foreach (var item in giangVienList)
            {
                item.Selected = item.Value == model.SelectedMaGV;
            }

            model.GiangVienOptions = giangVienList;
        }
        [HttpGet("dat-lai-mat-khau/{id}")]
        public async Task<IActionResult> ResetPassword(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var model = new UserResetPasswordVM
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email
            };

            return View(model);
        }
        [HttpPost("dat-lai-mat-khau")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(UserResetPasswordVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByIdAsync(model.Id);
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

                model.UserName = user.UserName;
                model.Email = user.Email;
                return View(model);
            }
            // tùy chọn: mở khóa user sau khi reset mật khẩu
            user.LockoutEnd = null;
            user.AccessFailedCount = 0;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                foreach (var err in updateResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, err.Description);
                }

                return View(model);
            }
            TempData["Success"] = $"Đã đặt lại mật khẩu cho tài khoản {user.UserName}.";
            return RedirectToAction(nameof(Index));
        }

    }
}
