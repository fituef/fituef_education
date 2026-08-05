using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DMSFITUEF.Data;
using DMSFITUEF.Models.Academic;
using Microsoft.AspNetCore.Authorization;
using DMSFITUEF.Models;
using Microsoft.AspNetCore.Identity;

namespace DMSFITUEF.Controllers
{
   // [Authorize]
    public class SlideMonHocController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public SlideMonHocController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // =========================
        // INDEX
        // =========================
      //  [Authorize(Roles ="Admin")]
        public async Task<IActionResult> Index(string? TuKhoa, int? IdKhoaHoc, string? MaMon, int? TrangThai, int page = 1)
        {
            const int pageSize = 10;

            var query = _context.SlideMonHocs
                .Include(x => x.MonHoc)
                    .ThenInclude(m => m.KhoaHoc)
                .AsQueryable();

            if (IdKhoaHoc.HasValue)
                query = query.Where(x => x.MonHoc.MaKhoa == IdKhoaHoc.Value);

            if (!string.IsNullOrWhiteSpace(MaMon))
                query = query.Where(x => x.MaMon == MaMon);

            if (!string.IsNullOrWhiteSpace(TuKhoa))
            {
                TuKhoa = TuKhoa.Trim();
                query = query.Where(x =>
                    x.TenSlide.Contains(TuKhoa) ||
                    (x.GhiChu != null && x.GhiChu.Contains(TuKhoa)) ||
                    x.MaMon.Contains(TuKhoa) ||
                    x.MonHoc.TenMon.Contains(TuKhoa));
            }

            if (TrangThai.HasValue)
                query = query.Where(x => x.TrangThai == TrangThai.Value);

            int totalRecord = await query.CountAsync();
            int totalPage = (int)Math.Ceiling(totalRecord / (double)pageSize);

            if (page < 1) page = 1;
            if (totalPage > 0 && page > totalPage) page = totalPage;

            var data = await query
                .OrderBy(x => x.MaMon)
                .ThenBy(x => x.SoChuong)
                .ThenBy(x => x.TenSlide)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            await LoadKhoaHocDropdown();
            ViewBag.ListMon = IdKhoaHoc.HasValue
                ? await _context.MonHocs.Where(x => x.MaKhoa == IdKhoaHoc.Value && x.TrangThai == 1)
                      .OrderBy(x => x.TenMon).ToListAsync()
                : new List<MonHoc>();

            ViewBag.TuKhoa = TuKhoa;
            ViewBag.IdKhoaHoc = IdKhoaHoc;
            ViewBag.MaMon = MaMon;
            ViewBag.TrangThai = TrangThai;

            ViewBag.TotalRecord = totalRecord;
            ViewBag.PageSize = pageSize;
            ViewBag.CurrentPage = page;

            return View(data);
        }

        // Dropdown Khóa
        private async Task LoadKhoaHocDropdown()
        {
            ViewBag.KhoaHocList = new SelectList(
                await _context.KhoaHocs.Where(x => x.TrangThai == 1).OrderByDescending(x => x.TenKhoa).ToListAsync(),
                "Id",
                "TenKhoa"
            );
        }

        // AJAX: load Môn theo Khóa (dùng chung Create/Edit/Index)
        [HttpGet]
        public async Task<IActionResult> GetMonByKhoa(int idKhoa)
        {
            var data = await _context.MonHocs
                .Where(x => x.MaKhoa == idKhoa && x.TrangThai == 1)
                .OrderBy(x => x.TenMon)
                .Select(x => new { maMon = x.MaMon, tenMon = x.TenMon })
                .ToListAsync();

            return Json(data);
        }

        // AJAX: check duplicate theo Môn + Số chương + Tên slide (Create)
        [HttpGet]
        public async Task<IActionResult> CheckDuplicate(string maMon, int soChuong, string tenSlide, int? excludeId)
        {
            if (string.IsNullOrWhiteSpace(maMon) || string.IsNullOrWhiteSpace(tenSlide))
                return Json(new { exist = false });

            string t = tenSlide.Trim().ToLower();

            bool exist = await _context.SlideMonHocs.AnyAsync(x =>
                x.MaMon == maMon &&
                x.SoChuong == soChuong &&
                x.TenSlide.Trim().ToLower() == t &&
                (!excludeId.HasValue || x.Id != excludeId.Value));

            return Json(new { exist });
        }

        // =========================
        // CREATE
        // =========================
        public async Task<IActionResult> Create()
        {
            string userId = _userManager.GetUserId(User); // Get the user ID
            ApplicationUser currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
                return Redirect("/Identity/Account/Login");
            await LoadKhoaHocDropdown();
            ViewBag.ListMon = new List<MonHoc>();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SlideMonHoc model, int? IdKhoaHoc, IFormFile? UploadFile)
        {
            try
            {
                // Validate: phải có upload hoặc link
                if ((UploadFile == null || UploadFile.Length == 0) && string.IsNullOrWhiteSpace(model.DuongDanFile))
                    ModelState.AddModelError("", "Phải upload file hoặc nhập link.");

                // Duplicate
                bool dup = await _context.SlideMonHocs.AnyAsync(x =>
                    x.MaMon == model.MaMon &&
                    x.SoChuong == model.SoChuong &&
                    x.TenSlide.Trim().ToLower() == model.TenSlide.Trim().ToLower());

                if (dup)
                {
                    ModelState.AddModelError("", "Slide đã tồn tại trong môn (trùng số chương + tên slide).");
                    await LoadKhoaHocDropdown();
                    ViewBag.ListMon = IdKhoaHoc.HasValue
                        ? await _context.MonHocs.Where(x => x.MaKhoa == IdKhoaHoc.Value && x.TrangThai == 1)
                            .OrderBy(x => x.TenMon).ToListAsync()
                        : new List<MonHoc>();
                    return View(model);
                }

                // Upload -> set DuongDanFile
                if (UploadFile != null && UploadFile.Length > 0)
                {
                    model.DuongDanFile = await SaveSlideFile(model.MaMon, UploadFile);
                }
                else
                {
                    model.DuongDanFile = model.DuongDanFile.Trim();
                }

                model.TenSlide = model.TenSlide.Trim();
                model.NgayTao = DateTime.Now;
                model.NgayCapNhat = DateTime.Now;
                if (model.TrangThai == 0 || model.TrangThai == 1) { }
                else model.TrangThai = 1;

                _context.SlideMonHocs.Add(model);
                await _context.SaveChangesAsync();
                MonHoc item = _context.MonHocs.Where(x => x.MaMon == model.MaMon).FirstOrDefault();
                if(item != null) {
                    item.Slide = 1;
                    _context.Update(item);
                    _context.SaveChanges();
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng thử lại.");
                await LoadKhoaHocDropdown();
                ViewBag.ListMon = new List<MonHoc>();
                return View(model);
            }
        }

        // =========================
        // EDIT
        // =========================
        public async Task<IActionResult> Edit(int id)
        {
            var slide = await _context.SlideMonHocs
                .Include(x => x.MonHoc)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (slide == null) return NotFound();

            await LoadKhoaHocDropdown();

            // Khóa hiện tại để JS init load môn
            ViewBag.MaKhoaHienTai = slide.MonHoc.MaKhoa;

            // ListMon để render server-side (optional)
            ViewBag.ListMon = await _context.MonHocs
                .Where(x => x.MaKhoa == slide.MonHoc.MaKhoa && x.TrangThai == 1)
                .OrderBy(x => x.TenMon)
                .ToListAsync();

            return View(slide);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SlideMonHoc model, int? IdKhoaHoc, string? DuongDanCu, IFormFile? UploadFile)
        {
            try
            {
                var slide = await _context.SlideMonHocs.FirstOrDefaultAsync(x => x.Id == model.Id);
                if (slide == null) return NotFound();

                // Validate: phải có upload hoặc link hoặc đường dẫn cũ
                if ((UploadFile == null || UploadFile.Length == 0)
                    && string.IsNullOrWhiteSpace(model.DuongDanFile)
                    && string.IsNullOrWhiteSpace(DuongDanCu))
                {
                    ModelState.AddModelError("", "Phải upload file hoặc nhập link.");
                }

                // Duplicate (trừ chính nó)
                bool dup = await _context.SlideMonHocs.AnyAsync(x =>
                    x.Id != model.Id &&
                    x.MaMon == model.MaMon &&
                    x.SoChuong == model.SoChuong &&
                    x.TenSlide.Trim().ToLower() == model.TenSlide.Trim().ToLower());

                if (dup)
                {
                        ModelState.AddModelError("", "Slide đã tồn tại trong môn (trùng số chương + tên slide).");
                        await LoadKhoaHocDropdown();
                    ViewBag.ListMon = IdKhoaHoc.HasValue
                        ? await _context.MonHocs.Where(x => x.MaKhoa == IdKhoaHoc.Value && x.TrangThai == 1)
                            .OrderBy(x => x.TenMon).ToListAsync()
                        : new List<MonHoc>();
                    ViewBag.MaKhoaHienTai = IdKhoaHoc;
                    return View(model);
                }

                // Upload mới -> xoá file cũ (nếu là nội bộ) rồi lưu mới
                if (UploadFile != null && UploadFile.Length > 0)
                {
                    DeleteInternalFileIfAny(slide.DuongDanFile);
                    slide.DuongDanFile = await SaveSlideFile(model.MaMon, UploadFile);
                }
                else
                {
                    slide.DuongDanFile = !string.IsNullOrWhiteSpace(model.DuongDanFile)
                        ? model.DuongDanFile.Trim()
                        : (DuongDanCu ?? slide.DuongDanFile);
                }

                slide.MaMon = model.MaMon;
                slide.TenSlide = model.TenSlide.Trim();
                slide.SoChuong = model.SoChuong;
                slide.GhiChu = model.GhiChu;
                slide.TrangThai = model.TrangThai;
                slide.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();
                MonHoc item = _context.MonHocs.Where(x => x.MaMon == model.MaMon).FirstOrDefault();
                if (item != null)
                {
                    item.Slide = 1;
                    _context.Update(item);
                    _context.SaveChanges();
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng thử lại.");
                await LoadKhoaHocDropdown();
                ViewBag.ListMon = new List<MonHoc>();
                return View(model);
            }
        }

        // =========================
        // SOFT DELETE / RESTORE (AJAX)
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int status)
        {
            try
            {
                var slide = await _context.SlideMonHocs.FirstOrDefaultAsync(x => x.Id == id);
                if (slide == null)
                    return Json(new { success = false, message = "Không tìm thấy slide." });

                slide.TrangThai = status;
                slide.NgayCapNhat = DateTime.Now;
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Cập nhật trạng thái thành công." });
            }
            catch
            {
                return Json(new { success = false, message = "Không thể cập nhật trạng thái." });
            }
        }

        // =========================
        // FILE HELPERS
        // =========================
        private async Task<string> SaveSlideFile(string maMon, IFormFile upload)
        {
            // lấy mã khóa để đặt tên
            var mon = await _context.MonHocs.FirstOrDefaultAsync(x => x.MaMon == maMon);
            string maKhoa = mon?.MaKhoa.ToString() ?? "Unknown";

            string tenFile = Path.GetFileNameWithoutExtension(upload.FileName);
            tenFile = RemoveVietnameseTone(tenFile);
            tenFile = Regex.Replace(tenFile, @"[^a-zA-Z0-9_]", "_");

            string ngay = DateTime.Now.ToString("ddMMyyyy");
            string ext = Path.GetExtension(upload.FileName);

            string fileName = $"{maKhoa}_{maMon}_{tenFile}_{ngay}{ext}";

            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/slide");
            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, fileName);

            // nếu trùng -> thêm suffix
            if (System.IO.File.Exists(filePath))
            {
                fileName = $"{maKhoa}_{maMon}_{tenFile}_{ngay}_{Guid.NewGuid().ToString("N").Substring(0, 5)}{ext}";
                filePath = Path.Combine(folderPath, fileName);
            }

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await upload.CopyToAsync(stream);
            }

            return "/uploads/slide/" + fileName;
        }

        private void DeleteInternalFileIfAny(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            if (!path.StartsWith("/uploads")) return;

            string full = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", path.TrimStart('/'));
            if (System.IO.File.Exists(full))
                System.IO.File.Delete(full);
        }

        private string RemoveVietnameseTone(string text)
        {
            string[] arr1 = { "á","à","ả","ã","ạ","ă","ắ","ằ","ẳ","ẵ","ặ","â","ấ","ầ","ẩ","ẫ","ậ",
                              "đ",
                              "é","è","ẻ","ẽ","ẹ","ê","ế","ề","ể","ễ","ệ",
                              "í","ì","ỉ","ĩ","ị",
                              "ó","ò","ỏ","õ","ọ","ô","ố","ồ","ổ","ỗ","ộ","ơ","ớ","ờ","ở","ỡ","ợ",
                              "ú","ù","ủ","ũ","ụ","ư","ứ","ừ","ử","ữ","ự",
                              "ý","ỳ","ỷ","ỹ","ỵ" };

            string[] arr2 = { "a","a","a","a","a","a","a","a","a","a","a","a","a","a","a","a","a",
                              "d",
                              "e","e","e","e","e","e","e","e","e","e","e",
                              "i","i","i","i","i",
                              "o","o","o","o","o","o","o","o","o","o","o","o","o","o","o","o","o",
                              "u","u","u","u","u","u","u","u","u","u","u",
                              "y","y","y","y","y" };

            for (int i = 0; i < arr1.Length; i++)
                text = text.Replace(arr1[i], arr2[i]);

            return text;
        }
    }
}