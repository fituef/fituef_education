using DMSFITUEF.Data;
using DMSFITUEF.Models.Academic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class KhoaHocController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KhoaHocController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index(string? TuKhoa, int? TrangThai, int? TyLeSlide, int? TyLeGT, string? IdNganh, int page = 1)
        {
            const int pageSize = 10;

            var query = _context.KhoaHocs
                .Include(x => x.MonHocs)
                .Include(x => x.Nganh)
                .AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                query = query.Where(x =>
                    x.TenKhoa.Contains(TuKhoa) ||
                    (x.MoTa != null && x.MoTa.Contains(TuKhoa)));
            }

            if (TrangThai.HasValue)
                query = query.Where(x => x.TrangThai == TrangThai);

            // ===== LỌC THEO NGÀNH =====
            if (!string.IsNullOrEmpty(IdNganh))
                query = query.Where(x => x.IdNganh == IdNganh);

            if (TyLeSlide.HasValue)
            {
                query = query.Where(x =>
                    x.MonHocs.Count > 0 &&
                    (x.SoLuongMonCoSlide * 100 / x.MonHocs.Count) >= TyLeSlide);
            }

            if (TyLeGT.HasValue)
            {
                query = query.Where(x =>
                    x.MonHocs.Count > 0 &&
                    (x.SoLuongMonCoGiaoTrinh * 100 / x.MonHocs.Count) >= TyLeGT);
            }

            int totalRecord = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.TenKhoa)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TuKhoa = TuKhoa;
            ViewBag.TrangThai = TrangThai;
            ViewBag.TyLeSlide = TyLeSlide;
            ViewBag.TyLeGT = TyLeGT;
            ViewBag.IdNganh = IdNganh;

            // Dropdown ngành
            ViewBag.NganhList = new SelectList(_context.Nganhs.OrderBy(s=>s.TenNganh), "MaNganh", "TenNganh", IdNganh);

            ViewBag.TotalRecord = totalRecord;
            ViewBag.PageSize = pageSize;
            ViewBag.CurrentPage = page;

            return View(data);
        }


        // ================= CREATE =================
        public IActionResult Create()
        {
            ViewBag.NganhList = new SelectList(_context.Nganhs, "MaNganh", "TenNganh");
            return View();
        }

        private async Task<string> SaveCTDTFileAsync(IFormFile file, string tenduongdan)
        {
            var allowedExt = new[] { ".pdf", ".doc", ".docx" };
            var ext = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExt.Contains(ext))
                throw new Exception("File không hợp lệ");

            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files", tenduongdan);

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{ext}";
            var path = Path.Combine(folder, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/files/" + tenduongdan + "/" + fileName;
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(KhoaHoc model, IFormFile? UploadFile, IFormFile? KeHoachHocTap)
        {

            try
            {
                if (UploadFile != null && UploadFile.Length > 0)
                {
                    string ten = Helper.ConvertToUnSign3(model.TenKhoa);
                    var filePath = await SaveCTDTFileAsync(UploadFile, "ctdt/" + model.IdNganh + "_" + ten);
                    model.FileMoTaCTDT = filePath;
                }
                if (KeHoachHocTap != null && KeHoachHocTap.Length > 0)
                {
                    string ten = Helper.ConvertToUnSign3(model.TenKhoa);
                    var filePath = await SaveCTDTFileAsync(KeHoachHocTap, "khht/" + model.IdNganh + "_" + ten);
                    model.KeHoachHocTap = filePath;
                }
                model.NgayTao = DateTime.Now;
                model.TrangThai = 1;

                _context.KhoaHocs.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewBag.NganhList = new SelectList(_context.Nganhs, "MaNganh", "TenNganh");
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng kiểm tra lại!!!");
                return View(model);
            }

        }

        // ================= EDIT =================
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _context.KhoaHocs.FindAsync(id);

            if (model == null)
                return NotFound();

            ViewBag.NganhList = new SelectList(_context.Nganhs, "MaNganh", "TenNganh", model.IdNganh);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(KhoaHoc model, IFormFile? UploadFile, IFormFile? KeHoachHocTap)
        {
            try
            {
                var db = await _context.KhoaHocs.FirstOrDefaultAsync(x => x.Id == model.Id);

                if (db == null)
                    return NotFound();

                // Update field
                db.TenKhoa = model.TenKhoa;
                db.MoTa = model.MoTa;
                db.IdNganh = model.IdNganh;
                db.SoLuongSinhVienDauVao = model.SoLuongSinhVienDauVao;
                db.SoLuongHienTai = model.SoLuongHienTai;
                db.SoLuongMonCoSlide = model.SoLuongMonCoSlide;
                db.SoLuongMonCoGiaoTrinh = model.SoLuongMonCoGiaoTrinh;
                db.KeHoachHocTap = model.KeHoachHocTap;
                db.TrangThai = model.TrangThai;
                db.NgayCapNhat = DateTime.Now;

                // Upload file mới (nếu có)
                if (UploadFile != null && UploadFile.Length > 0)
                {
                    string ten = Helper.ConvertToUnSign3(model.TenKhoa);
                    var newPath = await SaveCTDTFileAsync(UploadFile, "ctdt/" + model.IdNganh + "_" + ten);

                    // Xóa file cũ
                    if (!string.IsNullOrEmpty(db.FileMoTaCTDT))
                    {
                        var oldFile = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", db.FileMoTaCTDT.TrimStart('/'));
                        if (System.IO.File.Exists(oldFile))
                            System.IO.File.Delete(oldFile);
                    }

                    db.FileMoTaCTDT = newPath;
                }
                if (KeHoachHocTap != null && KeHoachHocTap.Length > 0)
                {
                    string ten = Helper.ConvertToUnSign3(model.TenKhoa);
                    var newPath = await SaveCTDTFileAsync(KeHoachHocTap, "ctdt/" + model.IdNganh + "_" + ten);

                    // Xóa file cũ
                    if (!string.IsNullOrEmpty(db.KeHoachHocTap))
                    {
                        var oldFile = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", db.KeHoachHocTap.TrimStart('/'));
                        if (System.IO.File.Exists(oldFile))
                            System.IO.File.Delete(oldFile);
                    }

                    db.KeHoachHocTap = newPath;
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {

                ViewBag.NganhList = new SelectList(_context.Nganhs, "MaNganh", "TenNganh", model.IdNganh);
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng kiểm tra lại!!!");
                return View(model);
            }
        }


        // ================= SOFT DELETE / ACTIVATE =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int status)
        {
            var khoaHoc = await _context.KhoaHocs.FirstOrDefaultAsync(x => x.Id == id);
            if (khoaHoc == null)
                return Json(new { success = false, message = "Không tìm thấy khóa học." });

            khoaHoc.TrangThai = status;
            khoaHoc.NgayCapNhat = DateTime.Now;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = status == 0 ? "Đã tạm ngưng khóa học." : "Đã kích hoạt khóa học."
            });
        }
    }

}
