using DMSFITUEF.Data;
using DMSFITUEF.Models;
using DMSFITUEF.Models.Academic;
using DMSFITUEF.Models.GiangVienClient;
using DMSFITUEF.Models.Profile;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class GiangVienNganhController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GiangVienNganhController(ApplicationDbContext context)
        {
            _context = context;
        }

        private IActionResult RedirectToSystemError()
        {
            TempData["ErrorMessage"] = "Hệ thống đang gặp sự cố. Hãy truy cập lại sau.";
            return RedirectToAction("ThongBaoLoi", "Home");
        }

        private async Task LoadGiangVienSelect(object? selectedValue = null)
        {
            var dsGiangVien = await _context.GiangViens
                .AsNoTracking()
                .OrderBy(x => x.MaGV)
                .Select(x => new
                {
                    x.MaGV,
                    HienThi = x.MaGV + " - " + x.HoTen
                })
                .ToListAsync();

            ViewBag.GiangVienList = new SelectList(dsGiangVien, "MaGV", "HienThi", selectedValue);
            ViewBag.GiangVienFilterList = new SelectList(dsGiangVien, "MaGV", "HienThi", selectedValue);
        }

        private async Task LoadNganhSelect(object? selectedValue = null)
        {
            var dsNganh = await _context.Nganhs
                .AsNoTracking()
                .OrderBy(x => x.MaNganh)
                .Select(x => new
                {
                    x.MaNganh,
                    HienThi = x.MaNganh + " - " + x.TenNganh
                })
                .ToListAsync();

            ViewBag.NganhList = new SelectList(dsNganh, "MaNganh", "HienThi", selectedValue);
            ViewBag.NganhFilterList = new SelectList(dsNganh, "MaNganh", "HienThi", selectedValue);
        }

        public async Task<IActionResult> Index(string? TuKhoa, string? MaGV, string? MaNganh, int? TrangThai, int page = 1)
        {
            try
            {
                const int pageSize = 10;

                var query = _context.GiangVienNganhs
                    .Include(x => x.GiangVien)
                    .Include(x => x.Nganh)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(TuKhoa))
                {
                    string keyword = TuKhoa.Trim();
                    query = query.Where(x =>
                        x.MaGV.Contains(keyword) ||
                        x.GiangVien.HoTen.Contains(keyword) ||
                        x.MaNganh.Contains(keyword) ||
                        x.Nganh.TenNganh.Contains(keyword));
                }

                if (!string.IsNullOrWhiteSpace(MaGV))
                    query = query.Where(x => x.MaGV == MaGV);

                if (!string.IsNullOrWhiteSpace(MaNganh))
                    query = query.Where(x => x.MaNganh == MaNganh);

                if (TrangThai.HasValue)
                    query = query.Where(x => x.TrangThai == TrangThai.Value);

                int totalRecord = await query.CountAsync();

                var data = await query
                    .OrderByDescending(x => x.MaGV)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                ViewBag.TuKhoa = TuKhoa;
                ViewBag.MaGV = MaGV;
                ViewBag.MaNganh = MaNganh;
                ViewBag.TrangThai = TrangThai;
                ViewBag.TotalRecord = totalRecord;
                ViewBag.PageSize = pageSize;
                ViewBag.CurrentPage = page;

                await LoadGiangVienSelect(MaGV);
                await LoadNganhSelect(MaNganh);

                return View(data);
            }
            catch
            {
                return RedirectToSystemError();
            }
        }

        public async Task<IActionResult> Create()
        {
            try
            {
                await LoadGiangVienSelect();
                await LoadNganhSelect();
                return View(new GiangVienNganh { TrangThai = 1 });
            }
            catch
            {
                return RedirectToSystemError();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GiangVienNganh model)
        {
            try
            {
                model.MaGV = model.MaGV?.Trim() ?? string.Empty;
                model.MaNganh = model.MaNganh?.Trim() ?? string.Empty;

                bool giangVienExists = await _context.GiangViens.AnyAsync(x => x.MaGV == model.MaGV);
                if (!giangVienExists)
                    ModelState.AddModelError("", "Giảng viên không tồn tại.");

                bool nganhExists = await _context.Nganhs.AnyAsync(x => x.MaNganh == model.MaNganh);
                if (!nganhExists)
                    ModelState.AddModelError("", "Ngành không tồn tại.");

                bool isDuplicate = await _context.GiangVienNganhs.AnyAsync(x =>
                    x.MaGV == model.MaGV &&
                    x.MaNganh == model.MaNganh);

                if (isDuplicate)
                    ModelState.AddModelError("", "Giảng viên đã được gán ngành này.");
                 
                model.NgayTao = DateTime.Now;
                model.NgayCapNhat = DateTime.Now;
                model.TrangThai = model.TrangThai == 0 ? 0 : 1;

                _context.GiangVienNganhs.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Gán ngành cho giảng viên thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToSystemError();
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var model = await _context.GiangVienNganhs.FirstOrDefaultAsync(x => x.Id == id);
                if (model == null) return NotFound();

                await LoadGiangVienSelect(model.MaGV);
                await LoadNganhSelect(model.MaNganh);

                return View(model);
            }
            catch
            {
                return RedirectToSystemError();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GiangVienNganh model)
        {
            try
            {
                var data = await _context.GiangVienNganhs.FirstOrDefaultAsync(x => x.Id == id);
                if (data == null) return NotFound();

                model.MaGV = model.MaGV?.Trim() ?? string.Empty;
                model.MaNganh = model.MaNganh?.Trim() ?? string.Empty;

                bool giangVienExists = await _context.GiangViens.AnyAsync(x => x.MaGV == model.MaGV);
                if (!giangVienExists)
                    ModelState.AddModelError("", "Giảng viên không tồn tại.");

                bool nganhExists = await _context.Nganhs.AnyAsync(x => x.MaNganh == model.MaNganh);
                if (!nganhExists)
                    ModelState.AddModelError("", "Ngành không tồn tại.");

                bool isDuplicate = await _context.GiangVienNganhs.AnyAsync(x =>
                    x.Id != id &&
                    x.MaGV == model.MaGV &&
                    x.MaNganh == model.MaNganh);

                if (isDuplicate)
                    ModelState.AddModelError("", "Giảng viên đã được gán ngành này.");
                data.MaGV = model.MaGV;
                data.MaNganh = model.MaNganh;
                data.TrangThai = model.TrangThai;
                data.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Cập nhật gán ngành thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToSystemError();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int status)
        {
            try
            {
                var data = await _context.GiangVienNganhs.FirstOrDefaultAsync(x => x.Id == id);
                if (data == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy dữ liệu."
                    });
                }

                data.TrangThai = status;
                data.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = status == 1 ? "Kích hoạt thành công." : "Tạm ngưng thành công."
                });
            }
            catch
            {
                return Json(new
                {
                    success = false,
                    message = "Hệ thống đang gặp sự cố. Hãy truy cập lại sau."
                });
            }
        }
    }
}