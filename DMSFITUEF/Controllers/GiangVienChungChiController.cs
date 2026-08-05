using DMSFITUEF.Data;
using DMSFITUEF.Models;
using DMSFITUEF.Models.Academic;
using DMSFITUEF.Models.Profile;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class GiangVienChungChiController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public GiangVienChungChiController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env; 
        }

        public async Task<IActionResult> Index(string? TuKhoa, string? MaGV, int? ChungChiId, int? TrangThai, int page = 1)
        {
            try
            {
                const int pageSize = 10;

                var query = _context.GiangVienChungChis
                    .Include(x => x.GiangVien)
                    .Include(x => x.ChungChi)
                        .ThenInclude(x => x.LoaiChungChi)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(TuKhoa))
                {
                    string keyword = TuKhoa.Trim();
                    query = query.Where(x =>
                        x.MaGV.Contains(keyword) ||
                        x.ChungChi.TenChungChi.Contains(keyword) ||
                        (x.SoHieu != null && x.SoHieu.Contains(keyword)) ||
                        (x.DiemSo != null && x.DiemSo.Contains(keyword)) ||
                        (x.XepLoai != null && x.XepLoai.Contains(keyword)) ||
                        (x.NoiCap != null && x.NoiCap.Contains(keyword)) ||
                        (x.GhiChu != null && x.GhiChu.Contains(keyword)));
                }

                if (!string.IsNullOrWhiteSpace(MaGV))
                    query = query.Where(x => x.MaGV == MaGV);

                if (ChungChiId.HasValue)
                    query = query.Where(x => x.ChungChiId == ChungChiId.Value);

                if (TrangThai.HasValue)
                    query = query.Where(x => x.TrangThai == TrangThai.Value);

                int totalRecord = await query.CountAsync();

                var data = await query
                    .OrderByDescending(x => x.NgayTao)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                ViewBag.TuKhoa = TuKhoa;
                ViewBag.MaGV = MaGV;
                ViewBag.ChungChiId = ChungChiId;
                ViewBag.TrangThai = TrangThai;
                ViewBag.TotalRecord = totalRecord;
                ViewBag.PageSize = pageSize;
                ViewBag.CurrentPage = page;

                ViewBag.DSGiangVien = await _context.GiangViens
                    .OrderBy(x => x.MaGV)
                    .ToListAsync();

                ViewBag.DSChungChi = await _context.ChungChis
                    .Include(x => x.LoaiChungChi)
                    .Where(x => x.TrangThai == 1)
                    .OrderBy(x => x.TenChungChi)
                    .ToListAsync();

                return View(data);
            }
            catch
            {
                ViewBag.DSGiangVien = new List<GiangVien>();
                ViewBag.DSChungChi = new List<ChungChi>();
                return View(new List<GiangVienChungChi>());
            }
        }
        private async Task<string?> SaveFileAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return null;

            var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                throw new Exception("Định dạng file không hợp lệ.");

            if (file.Length > 10 * 1024 * 1024)
                throw new Exception("Dung lượng file không được vượt quá 10MB.");

            string folderPath = Path.Combine(_env.WebRootPath, "uploads", "giangvien-chungchi");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string fileName = Guid.NewGuid().ToString("N") + extension;
            string fullPath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return "/uploads/giangvien-chungchi/" + fileName;
        }
        private void DeletePhysicalFile(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return;

            string cleanPath = relativePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString());
            string fullPath = Path.Combine(_env.WebRootPath, cleanPath);

            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }
        public async Task<IActionResult> Create()
        {
            await LoadGiangVien();
            await LoadChungChi();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GiangVienChungChi model, IFormFile? FileUpload)
        {
            try
            { 

                model.MaGV = model.MaGV?.Trim() ?? string.Empty;
                model.SoHieu = string.IsNullOrWhiteSpace(model.SoHieu) ? null : model.SoHieu.Trim();
                model.DiemSo = string.IsNullOrWhiteSpace(model.DiemSo) ? null : model.DiemSo.Trim();
                model.XepLoai = string.IsNullOrWhiteSpace(model.XepLoai) ? null : model.XepLoai.Trim();
                model.NoiCap = string.IsNullOrWhiteSpace(model.NoiCap) ? null : model.NoiCap.Trim();
                model.GhiChu = string.IsNullOrWhiteSpace(model.GhiChu) ? null : model.GhiChu.Trim();

                bool giangVienExists = await _context.GiangViens.AnyAsync(x => x.MaGV == model.MaGV);
                if (!giangVienExists)
                {
                    ModelState.AddModelError("", "Giảng viên không tồn tại.");
                    await LoadGiangVien(model.MaGV);
                    await LoadChungChi(model.ChungChiId);
                    return View(model);
                }

                bool chungChiExists = await _context.ChungChis.AnyAsync(x => x.Id == model.ChungChiId);
                if (!chungChiExists)
                {
                    ModelState.AddModelError("", "Chứng chỉ không tồn tại.");
                    await LoadGiangVien(model.MaGV);
                    await LoadChungChi(model.ChungChiId);
                    return View(model);
                }

                bool isDuplicate = await _context.GiangVienChungChis.AnyAsync(x =>
                    x.MaGV == model.MaGV &&
                    x.ChungChiId == model.ChungChiId &&
                    ((x.SoHieu ?? "") == (model.SoHieu ?? "")));

                if (isDuplicate)
                {
                    ModelState.AddModelError("", "Chứng chỉ của giảng viên đã tồn tại.");
                    await LoadGiangVien(model.MaGV);
                    await LoadChungChi(model.ChungChiId);
                    return View(model);
                }
                bool isDuplicate2 = await _context.GiangVienChungChis.AnyAsync(x => 
                   x.ChungChiId == model.ChungChiId && x.SoHieu == model.SoHieu);

                if (isDuplicate2)
                {
                    ModelState.AddModelError("", "Số hiệu không hợp lệ");
                    await LoadGiangVien(model.MaGV);
                    await LoadChungChi(model.ChungChiId);
                    return View(model);
                }

                if (FileUpload != null)
                {
                    model.DuongDanFile = await SaveFileAsync(FileUpload);
                }

                model.TrangThai = 1;
                model.NgayTao = DateTime.Now;
                model.NgayCapNhat = DateTime.Now;

                _context.GiangVienChungChis.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message == "Định dạng file không hợp lệ." || ex.Message.Contains("10MB")
                    ? ex.Message
                    : "Lỗi thực hiện. Vui lòng thử lại sau!!!");

                await LoadGiangVien(model.MaGV);
                await LoadChungChi(model.ChungChiId);
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var giangVienChungChi = await _context.GiangVienChungChis.FindAsync(id);
                if (giangVienChungChi == null) return NotFound();

                await LoadGiangVien(giangVienChungChi.MaGV);
                await LoadChungChi(giangVienChungChi.ChungChiId);

                return View(giangVienChungChi);
            }
            catch
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GiangVienChungChi model, IFormFile? FileUpload)
        {
            try
            {

                var giangVienChungChi = await _context.GiangVienChungChis.FirstOrDefaultAsync(x => x.Id == id);
                if (giangVienChungChi == null) return NotFound();

                model.MaGV = model.MaGV?.Trim() ?? string.Empty;
                model.SoHieu = string.IsNullOrWhiteSpace(model.SoHieu) ? null : model.SoHieu.Trim();
                model.DiemSo = string.IsNullOrWhiteSpace(model.DiemSo) ? null : model.DiemSo.Trim();
                model.XepLoai = string.IsNullOrWhiteSpace(model.XepLoai) ? null : model.XepLoai.Trim();
                model.NoiCap = string.IsNullOrWhiteSpace(model.NoiCap) ? null : model.NoiCap.Trim();
                model.GhiChu = string.IsNullOrWhiteSpace(model.GhiChu) ? null : model.GhiChu.Trim();

                bool giangVienExists = await _context.GiangViens.AnyAsync(x => x.MaGV == model.MaGV);
                if (!giangVienExists)
                {
                    ModelState.AddModelError("", "Giảng viên không tồn tại.");
                    model.Id = id;
                    await LoadGiangVien(model.MaGV);
                    await LoadChungChi(model.ChungChiId);
                    return View(model);
                }

                bool chungChiExists = await _context.ChungChis.AnyAsync(x => x.Id == model.ChungChiId);
                if (!chungChiExists)
                {
                    ModelState.AddModelError("", "Chứng chỉ không tồn tại.");
                    model.Id = id;
                    await LoadGiangVien(model.MaGV);
                    await LoadChungChi(model.ChungChiId);

                    return View(giangVienChungChi);
                }
                var isDuplicate2 = await _context.GiangVienChungChis.Where(x => x.ChungChiId == model.ChungChiId && x.SoHieu == model.SoHieu).FirstOrDefaultAsync();

                if (isDuplicate2 != null && isDuplicate2.Id != model.Id )
                {
                    ModelState.AddModelError("", "Số hiệu không hợp lệ.");
                    await LoadGiangVien(model.MaGV);
                    await LoadChungChi(model.ChungChiId);
                    return View(giangVienChungChi);
                }

                bool isDuplicate = await _context.GiangVienChungChis.AnyAsync(x =>
                    x.Id != id &&
                    x.MaGV == model.MaGV &&
                    x.ChungChiId == model.ChungChiId &&
                    ((x.SoHieu ?? "") == (model.SoHieu ?? "")));

                if (isDuplicate)
                {
                    ModelState.AddModelError("", "Chứng chỉ của giảng viên đã tồn tại.");
                    model.Id = id;
                    await LoadGiangVien(model.MaGV);
                    await LoadChungChi(model.ChungChiId);
                    return View(giangVienChungChi);
                }

                if (FileUpload != null)
                {
                    DeletePhysicalFile(giangVienChungChi.DuongDanFile);
                    giangVienChungChi.DuongDanFile = await SaveFileAsync(FileUpload);
                }

                giangVienChungChi.MaGV = model.MaGV;
                giangVienChungChi.ChungChiId = model.ChungChiId;
                giangVienChungChi.SoHieu = model.SoHieu;
                giangVienChungChi.NgayCap = model.NgayCap;
                giangVienChungChi.NgayHetHan = model.NgayHetHan;
                giangVienChungChi.DiemSo = model.DiemSo;
                giangVienChungChi.XepLoai = model.XepLoai;
                giangVienChungChi.NoiCap = model.NoiCap;
                giangVienChungChi.TrangThaiXacMinh = model.TrangThaiXacMinh;
                giangVienChungChi.GhiChu = model.GhiChu;
                giangVienChungChi.TrangThai = model.TrangThai;
                giangVienChungChi.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message == "Định dạng file không hợp lệ." || ex.Message.Contains("10MB")
                    ? ex.Message
                    : "Đã xảy ra lỗi. Vui lòng thử lại sau!!!");

                model.Id = id;
                await LoadGiangVien(model.MaGV);
                await LoadChungChi(model.ChungChiId);
                var giangVienChungChi = await _context.GiangVienChungChis.FindAsync(id);
                return View(giangVienChungChi);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int status)
        {
            try
            {
                var giangVienChungChi = await _context.GiangVienChungChis.FirstOrDefaultAsync(x => x.Id == id);
                if (giangVienChungChi == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy chứng chỉ giảng viên."
                    });
                }

                giangVienChungChi.TrangThai = status;
                giangVienChungChi.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = status == 1
                        ? "Kích hoạt chứng chỉ giảng viên thành công."
                        : "Tạm ngưng chứng chỉ giảng viên thành công."
                });
            }
            catch
            {
                return Json(new
                {
                    success = false,
                    message = "Không thể cập nhật trạng thái chứng chỉ giảng viên."
                });
            }
        }

        private async Task LoadGiangVien(object? selectedValue = null)
        {
            var dsGiangVien = await _context.GiangViens
                .OrderBy(x => x.MaGV)
                .Select(x => new
                {
                    x.MaGV,
                    HienThi = x.HoTen + " - "+ x.MaGV
                })
                .ToListAsync();

            ViewBag.GiangVienList = new SelectList(dsGiangVien, "MaGV", "HienThi", selectedValue);
        }

        private async Task LoadChungChi(object? selectedValue = null)
        {
            var dsChungChi = await _context.ChungChis
                .Where(x => x.TrangThai == 1)
                .OrderBy(x => x.TenChungChi)
                .Select(x => new
                {
                    x.Id,
                    HienThi = x.TenChungChi
                })
                .ToListAsync();

            ViewBag.ChungChiList = new SelectList(dsChungChi, "Id", "HienThi", selectedValue);
        }
    }
}