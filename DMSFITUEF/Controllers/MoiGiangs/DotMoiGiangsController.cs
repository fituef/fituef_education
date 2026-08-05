using DMSFITUEF.Data;
using DMSFITUEF.Models.moigiang;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    [Authorize(Roles = "FACULTY_ADMIN,FACULTY_CHIEF_SECRETARY,FACULTY_SECRETARY")]
    public class DotMoiGiangsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        private const long MaxTemplateSize = 10 * 1024 * 1024; // 10MB
        private  string UploadFolder = "uploads/dot-moi-giang/";

        public DotMoiGiangsController(
            ApplicationDbContext context,
            IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index(int? maHocKy, string? tuKhoa,  bool showDeleted = false)
        {
            var query = _context.DotMoiGiangs
                .Include(x => x.HocKy)
                .AsQueryable();

            if (showDeleted)
            {
                query = query.Where(x => x.TrangThai == 0);
            }
            else
            {
                query = query.Where(x => x.TrangThai != 0);
            }
            if (maHocKy.HasValue)
                query = query.Where(x => x.MaHocKy == maHocKy.Value);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();

                query = query.Where(x =>
                    x.TenDot.Contains(tuKhoa) ||
                    (x.TruongDonVi != null && x.TruongDonVi.Contains(tuKhoa)) ||
                    (x.HieuTruong != null && x.HieuTruong.Contains(tuKhoa)));
            }

            await LoadDropdowns(maHocKy);

            ViewBag.MaHocKy = maHocKy;
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.ShowDeleted = showDeleted;
           

            var data = await query
                .OrderByDescending(x => x.IsActive)
                .ThenByDescending(x => x.MaHocKy)
                .ToListAsync();

            return View(data);
        }

        public async Task<IActionResult> Create()
        {
            await LoadDropdowns(null);
            return View(new DotMoiGiang());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DotMoiGiang model, IFormFile? templateFile)
        {
            await ValidateBusinessRules(model);

            if (!ModelState.IsValid)
            {
                await LoadDropdowns(model.MaHocKy);
                return View(model);
            }

            string? uploadedFileName = null;
            string? uploadedFilePath = null;

            try
            {
                if (templateFile != null)
                {
                    UploadFolder = UploadFolder + _context.HocKys.Find(model.MaHocKy).NamHoc;
                    var uploadResult = await UploadTemplateAsync(templateFile);

                    if (!uploadResult.IsSuccess)
                    {
                        ModelState.AddModelError("", uploadResult.Message);
                        await LoadDropdowns(model.MaHocKy);
                        return View(model);
                    }

                    uploadedFileName = uploadResult.FileName;
                    uploadedFilePath = uploadResult.FilePath;

                    model.TemplateFileName = uploadedFileName;
                    model.TemplateFilePath = uploadedFilePath;
                    model.TemplateUploadedAt = DateTime.Now;
                }

                model.TenDot = model.TenDot.Trim();
                model.TruongDonVi = model.TruongDonVi?.Trim();
                model.HieuTruong = model.HieuTruong?.Trim();
                model.GhiChu = model.GhiChu?.Trim();

                model.IsActive = false;
                model.IsCompleted = false;
                model.CompletedAt = null;
                model.TrangThai = 1;
                model.NgayTao = DateTime.Now;
                model.NgayCapNhat = DateTime.Now;

                _context.DotMoiGiangs.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Thêm đợt mời giảng thành công.";
                return RedirectToAction(nameof(Index), new { maHocKy = model.MaHocKy });
            }
            catch (DbUpdateException)
            {
                DeletePhysicalFile(uploadedFilePath);
                ModelState.AddModelError("", "Không thể lưu dữ liệu. Có thể đợt mời giảng đã bị trùng.");
            }
            catch (Exception)
            {
                DeletePhysicalFile(uploadedFilePath);
                ModelState.AddModelError("", "Có lỗi xảy ra khi thêm đợt mời giảng.");
            }

            await LoadDropdowns(model.MaHocKy);
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivate(int id)
        {
            var dot = await _context.DotMoiGiangs
                .FirstOrDefaultAsync(x => x.Id == id);

            if (dot == null)
                return NotFound();

           
            try
            {
                var sameHocKyDots = await _context.DotMoiGiangs
                    .Where(x =>
                        x.MaHocKy == dot.MaHocKy &&
                        x.Id != dot.Id &&
                        x.TrangThai != 0)
                    .ToListAsync();

                foreach (var item in sameHocKyDots)
                {
                    item.IsActive = false;
                    item.NgayCapNhat = DateTime.Now;
                } 
                dot.IsCompleted = false; 
                dot.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Đã kích hoạt lại đợt mời giảng.";
            }
            catch
            {
                TempData["Error"] = "Có lỗi xảy ra khi kích hoạt lại đợt mời giảng.";
            }

            return RedirectToAction(nameof(Index), new { maHocKy = dot.MaHocKy });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var model = await _context.DotMoiGiangs
                .FirstOrDefaultAsync(x => x.Id == id && x.TrangThai != 0);

            if (model == null)
                return NotFound();

            //if (model.TrangThai ==0)
            //{
            //    TempData["Error"] = "Đợt mời giảng không tồn tại.";
            //    return RedirectToAction(nameof(Index), new { maHocKy = model.MaHocKy });
            //}
            if (model.IsCompleted)
            {
                TempData["Error"] = "Đợt mời giảng đã hoàn thành, không thể chỉnh sửa.";
                return RedirectToAction(nameof(Index), new { maHocKy = model.MaHocKy });
            }

            await LoadDropdowns(model.MaHocKy);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DotMoiGiang model, IFormFile? templateFile)
        {
          if (id != model.Id)
                return NotFound();

            var entity = await _context.DotMoiGiangs
                .FirstOrDefaultAsync(x => x.Id == id && x.TrangThai != 0);

            if (entity == null)
                return NotFound();

            //if (entity.TrangThai ==0)
            //{
            //    TempData["Error"] = "Đợt mời giảng không tồn tại.";
            //    return RedirectToAction(nameof(Index), new { maHocKy = entity.MaHocKy });
            //}
            if (entity.IsCompleted)
            {
                TempData["Error"] = "Đợt mời giảng đã hoàn thành, không thể cập nhật.";
                return RedirectToAction(nameof(Index), new { maHocKy = entity.MaHocKy });
            }

            await ValidateBusinessRules(model, id);

            if (!ModelState.IsValid)
            {
                model.TemplateFileName = entity.TemplateFileName;
                model.TemplateFilePath = entity.TemplateFilePath;
                model.TemplateUploadedAt = entity.TemplateUploadedAt;

                await LoadDropdowns(model.MaHocKy);
                return View(model);
            }

            string? oldFilePath = entity.TemplateFilePath;
            string? newFilePath = null;

            try
            {
                entity.MaHocKy = model.MaHocKy;
                entity.TenDot = model.TenDot.Trim();
                entity.TruongDonVi = model.TruongDonVi?.Trim();
                entity.HieuTruong = model.HieuTruong?.Trim();
                entity.NgayKyPhuLuc = model.NgayKyPhuLuc;
                entity.NgayNopDeThi = model.NgayNopDeThi;
                entity.IsActive = model.IsActive;
                entity.GhiChu = model.GhiChu?.Trim();
                entity.NgayCapNhat = DateTime.Now;
                entity.SoPhuLuc = model.SoPhuLuc;
                entity.TenDVVietTat = model.TenDVVietTat;
                entity.StartCompletedAt = model.StartCompletedAt;
                entity.DateCompletedAt = model.DateCompletedAt;

                if (templateFile != null)
                {
                    var uploadResult = await UploadTemplateAsync(templateFile);

                    if (!uploadResult.IsSuccess)
                    {
                        ModelState.AddModelError("", uploadResult.Message);
                        await LoadDropdowns(model.MaHocKy);
                        return View(entity);
                    }

                    newFilePath = uploadResult.FilePath;

                    entity.TemplateFileName = uploadResult.FileName;
                    entity.TemplateFilePath = uploadResult.FilePath;
                    entity.TemplateUploadedAt = DateTime.Now;
                }

                await _context.SaveChangesAsync();
                SetActive(model.Id);
                if (!string.IsNullOrWhiteSpace(newFilePath))
                    DeletePhysicalFile(oldFilePath);

                TempData["Success"] = "Cập nhật đợt mời giảng thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                DeletePhysicalFile(newFilePath);
                ModelState.AddModelError("", "Không thể cập nhật dữ liệu. Có thể đợt mời giảng đã bị trùng.");
            }
            catch (Exception)
            {
                DeletePhysicalFile(newFilePath);
                ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật đợt mời giảng.");
            }

            await LoadDropdowns(model.MaHocKy);
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetActive(int id)
        {
            var dot = await _context.DotMoiGiangs
                .FirstOrDefaultAsync(x => x.Id == id && x.TrangThai != 0);

            if (dot == null)
                return NotFound();

            if (dot.IsCompleted)
            {
                TempData["Error"] = "Đợt mời giảng đã hoàn thành, không thể kích hoạt.";
                return RedirectToAction(nameof(Index), new { maHocKy = dot.MaHocKy });
            }

            if (string.IsNullOrWhiteSpace(dot.TemplateFilePath))
            {
                TempData["Error"] = "Đợt mời giảng chưa có biểu mẫu PLHĐ.";
                return RedirectToAction(nameof(Index), new { maHocKy = dot.MaHocKy });
            }

            if (!TemplateExists(dot.TemplateFilePath))
            {
                TempData["Error"] = "File biểu mẫu không tồn tại trên hệ thống. Vui lòng upload lại.";
                return RedirectToAction(nameof(Index), new { maHocKy = dot.MaHocKy });
            }

            try
            {
                // Tắt active toàn bộ đợt khác
                var allDots = await _context.DotMoiGiangs
                    .Where(x => x.TrangThai != 0)
                    .ToListAsync();

                foreach (var item in allDots)
                {
                    item.IsActive = false;
                    item.NgayCapNhat = DateTime.Now;
                }

                // Bật active cho đợt được chọn
                dot.IsActive = true;
                dot.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Đã kích hoạt đợt mời giảng.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi khi kích hoạt: " + ex.Message;
            }

            return RedirectToAction(nameof(Index), new { maHocKy = dot.MaHocKy });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int id)
        {
            var dot = await _context.DotMoiGiangs
                .FirstOrDefaultAsync(x => x.Id == id && x.TrangThai != 0);

            if (dot == null)
                return NotFound();

            if (dot.IsCompleted)
            {
                TempData["Error"] = "Đợt mời giảng này đã hoàn thành trước đó.";
                return RedirectToAction(nameof(Index), new { maHocKy = dot.MaHocKy });
            }

            try
            {
                dot.IsCompleted = true;
                dot.CompletedAt = DateTime.Now;
                dot.IsActive = false;
                dot.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Đã hoàn thành đợt mời giảng.";
            }
            catch
            {
                TempData["Error"] = "Có lỗi xảy ra khi hoàn thành đợt mời giảng.";
            }

            return RedirectToAction(nameof(Index), new { maHocKy = dot.MaHocKy });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var dot = await _context.DotMoiGiangs
                .FirstOrDefaultAsync(x => x.Id == id && x.TrangThai != 0);

            if (dot == null)
                return NotFound();

            if (dot.IsCompleted)
            {
                TempData["Error"] = "Đợt mời giảng đã hoàn thành, không thể xóa.";
                return RedirectToAction(nameof(Index), new { maHocKy = dot.MaHocKy });
            }

            try
            {
                dot.TrangThai = 0;
                dot.IsActive = false;
                dot.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Đã xóa đợt mời giảng.";
            }
            catch
            {
                TempData["Error"] = "Có lỗi xảy ra khi xóa đợt mời giảng.";
            }

            return RedirectToAction(nameof(Index), new { maHocKy = dot.MaHocKy });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var dot = await _context.DotMoiGiangs
                .FirstOrDefaultAsync(x => x.Id == id && x.TrangThai == 0);

            if (dot == null)
                return NotFound();

            dot.TrangThai = 1;
            dot.NgayCapNhat = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã khôi phục đợt mời giảng.";
            return RedirectToAction(nameof(Index), new { maHocKy = dot.MaHocKy });
        }

        private async Task ValidateBusinessRules(DotMoiGiang model, int? currentId = null)
        {
            var hocKyExists = await _context.HocKys.AnyAsync(x => x.Id == model.MaHocKy);

            if (!hocKyExists)
                ModelState.AddModelError(nameof(model.MaHocKy), "Học kỳ không tồn tại.");

            if (string.IsNullOrWhiteSpace(model.TenDot))
                ModelState.AddModelError(nameof(model.TenDot), "Vui lòng nhập tên đợt.");

            var tenDot = model.TenDot?.Trim();

            var isDuplicateName = await _context.DotMoiGiangs.AnyAsync(x =>
                x.TrangThai != 0 &&
                x.MaHocKy == model.MaHocKy &&
                x.TenDot == tenDot &&
                (!currentId.HasValue || x.Id != currentId.Value));

            if (isDuplicateName)
                ModelState.AddModelError(nameof(model.TenDot), "Tên đợt đã tồn tại trong học kỳ này.");

            var isDuplicateDotSo = await _context.DotMoiGiangs.AnyAsync(x =>
                x.TrangThai != 0 &&
                x.MaHocKy == model.MaHocKy &&
                (!currentId.HasValue || x.Id != currentId.Value));

            if (model.NgayKyPhuLuc.HasValue &&
                model.NgayNopDeThi.HasValue &&
                model.NgayNopDeThi.Value.Date < model.NgayKyPhuLuc.Value.Date)
            {
                ModelState.AddModelError(nameof(model.NgayNopDeThi),
                    "Ngày nộp đề thi không được nhỏ hơn ngày ký phụ lục.");
            }
        }

        private async Task LoadDropdowns(int? selectedHocKy)
        {
            var hocKys = await _context.HocKys
                .OrderByDescending(x => x.Id)
                .Select(x => new
                {
                    x.Id,
                    TenHienThi = x.TenHocKy + " - " + x.NamHoc
                })
                .ToListAsync();

                    ViewBag.HocKys = new SelectList(
                        hocKys,
                        "Id",
                        "TenHienThi",
                        selectedHocKy
                    );
        }

        private async Task<(bool IsSuccess, string Message, string? FileName, string? FilePath)> UploadTemplateAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return (false, "Vui lòng chọn file biểu mẫu.", null, null);

            if (file.Length > MaxTemplateSize)
                return (false, "File biểu mẫu không được vượt quá 10MB.", null, null);

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (extension != ".docx")
                return (false, "Chỉ cho phép upload file Word định dạng .docx.", null, null);

            var contentType = file.ContentType?.ToLowerInvariant();

            if (contentType != "application/vnd.openxmlformats-officedocument.wordprocessingml.document" &&
                contentType != "application/octet-stream")
            {
                return (false, "File upload không đúng định dạng Word .docx.", null, null);
            }

            var rootPath = _webHostEnvironment.WebRootPath;

            if (string.IsNullOrWhiteSpace(rootPath))
                return (false, "Không tìm thấy thư mục wwwroot.", null, null);

            var folderPath = Path.Combine(rootPath, UploadFolder);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var originalName = Path.GetFileNameWithoutExtension(file.FileName);
            originalName = string.Join("_", originalName.Split(Path.GetInvalidFileNameChars()));

            var safeFileName = $"{DateTime.Now:yyyyMMddHHmmss}_{originalName}{extension}";
            var physicalPath = Path.Combine(folderPath, safeFileName);

            await using (var stream = new FileStream(physicalPath, FileMode.CreateNew))
            {
                await file.CopyToAsync(stream);
            }

            var relativePath = "/" + UploadFolder.Replace("\\", "/") + "/" + safeFileName;

            return (true, "Upload thành công.", safeFileName, relativePath);
        }

        private bool TemplateExists(string? filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            var physicalPath = Path.Combine(
                _webHostEnvironment.WebRootPath,
                filePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString())
            );

            return System.IO.File.Exists(physicalPath);
        }

        private void DeletePhysicalFile(string? filePath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filePath))
                    return;

                var physicalPath = Path.Combine(
                    _webHostEnvironment.WebRootPath,
                    filePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString())
                );

                if (System.IO.File.Exists(physicalPath))
                    System.IO.File.Delete(physicalPath);
            }
            catch
            {
                // Không throw lỗi xóa file để tránh ảnh hưởng luồng chính.
            }
        }
    }
}