using DMSFITUEF.Data;
using DMSFITUEF.Models;
using DMSFITUEF.Models.Academic;
using DMSFITUEF.Models.GiangVienClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class GiangVienMonHocController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GiangVienMonHocController(ApplicationDbContext context)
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

        private async Task LoadNganhByGiangVienSelect(string? maGV, object? selectedValue = null)
        {
            if (string.IsNullOrWhiteSpace(maGV))
            {
                ViewBag.NganhList = new SelectList(new List<SelectListItem>(), "Value", "Text");
                ViewBag.NganhFilterList = new SelectList(
                    await _context.Nganhs
                        .AsNoTracking()
                        .OrderBy(x => x.MaNganh)
                        .Select(x => new
                        {
                            x.MaNganh,
                            HienThi = x.MaNganh + " - " + x.TenNganh
                        })
                        .ToListAsync(),
                    "MaNganh",
                    "HienThi",
                    selectedValue
                );
                return;
            }

            var dsNganh = await _context.GiangVienNganhs
                .Where(x => x.MaGV == maGV && x.TrangThai == 1)
                .Join(_context.Nganhs,
                    gvn => gvn.MaNganh,
                    n => n.MaNganh,
                    (gvn, n) => new
                    {
                        n.MaNganh,
                        HienThi = n.MaNganh + " - " + n.TenNganh
                    })
                .Distinct()
                .OrderBy(x => x.MaNganh)
                .ToListAsync();

            ViewBag.NganhList = new SelectList(dsNganh, "MaNganh", "HienThi", selectedValue);
            ViewBag.NganhFilterList = new SelectList(dsNganh, "MaNganh", "HienThi", selectedValue);
        }

        private async Task LoadMonHocByNganhSelect(string? maNganh, object? selectedValue = null)
        {
            if (string.IsNullOrWhiteSpace(maNganh))
            {
                ViewBag.MonHocList = new SelectList(new List<SelectListItem>(), "Value", "Text");
                ViewBag.MonHocFilterList = new SelectList(
                    await _context.MonHocs
                        .AsNoTracking()
                        .OrderBy(x => x.MaMon)
                        .Select(x => new
                        {
                            x.MaMon,
                            HienThi = x.MaMon + " - " + x.TenMon
                        })
                        .ToListAsync(),
                    "MaMon",
                    "HienThi",
                    selectedValue
                );
                return;
            }

            var dsMonHoc = await _context.MonHocs
                .Where(x => x.MaNganh == maNganh)
                .OrderBy(x => x.MaMon)
                .Select(x => new
                {
                    x.MaMon,
                    HienThi = x.MaMon + " - " + x.TenMon
                })
                .ToListAsync();

            ViewBag.MonHocList = new SelectList(dsMonHoc, "MaMon", "HienThi", selectedValue);
            ViewBag.MonHocFilterList = new SelectList(dsMonHoc, "MaMon", "HienThi", selectedValue);
        }

        public async Task<IActionResult> Index(string? TuKhoa, string? MaGV, string? MaNganh, string? MaMon, int? TrangThai, int page = 1)
        {
            try
            {
                const int pageSize = 10;

                var query = _context.GiangVienMonHocs
                    .Include(x => x.GiangVien)
                    .Include(x => x.Nganh)
                    .Include(x => x.MonHoc)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(TuKhoa))
                {
                    string keyword = TuKhoa.Trim();
                    query = query.Where(x =>
                        x.MaGV.Contains(keyword) ||
                        x.GiangVien.HoTen.Contains(keyword) ||
                        x.MaNganh.Contains(keyword) ||
                        x.Nganh.TenNganh.Contains(keyword) ||
                        x.MaMon.Contains(keyword) ||
                        x.MonHoc.TenMon.Contains(keyword));
                }

                if (!string.IsNullOrWhiteSpace(MaGV))
                    query = query.Where(x => x.MaGV == MaGV);

                if (!string.IsNullOrWhiteSpace(MaNganh))
                    query = query.Where(x => x.MaNganh == MaNganh);

                if (!string.IsNullOrWhiteSpace(MaMon))
                    query = query.Where(x => x.MaMon == MaMon);

                if (TrangThai.HasValue)
                    query = query.Where(x => x.TrangThai == TrangThai.Value);

                int totalRecord = await query.CountAsync();

                var data = await query
                    .OrderByDescending(x => x.NgayCapNhat)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                ViewBag.TuKhoa = TuKhoa;
                ViewBag.MaGV = MaGV;
                ViewBag.MaNganh = MaNganh;
                ViewBag.MaMon = MaMon;
                ViewBag.TrangThai = TrangThai;
                ViewBag.TotalRecord = totalRecord;
                ViewBag.PageSize = pageSize;
                ViewBag.CurrentPage = page;

                await LoadGiangVienSelect(MaGV);
                await LoadNganhByGiangVienSelect(MaGV, MaNganh);
                await LoadMonHocByNganhSelect(MaNganh, MaMon);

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
                ViewBag.NganhList = new SelectList(new List<SelectListItem>(), "Value", "Text");
                ViewBag.MonHocList = new SelectList(new List<SelectListItem>(), "Value", "Text");
                ViewBag.SelectedMaGV = "";
                ViewBag.SelectedMaNganh = "";

                return View(new GiangVienMonHoc { TrangThai = 1 });
            }
            catch
            {
                return RedirectToSystemError();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GiangVienMonHoc model)
        {
            try
            {
                model.MaGV = model.MaGV?.Trim() ?? string.Empty;
                model.MaNganh = model.MaNganh?.Trim() ?? string.Empty;
                model.MaMon = model.MaMon?.Trim() ?? string.Empty;

                bool gvExists = await _context.GiangViens.AnyAsync(x => x.MaGV == model.MaGV);
                if (!gvExists)
                    ModelState.AddModelError("", "Giảng viên không tồn tại.");

                bool gvNganhExists = await _context.GiangVienNganhs.AnyAsync(x =>
                    x.MaGV == model.MaGV &&
                    x.MaNganh == model.MaNganh &&
                    x.TrangThai == 1);

                if (!gvNganhExists)
                    ModelState.AddModelError("", "Giảng viên chưa được gán ngành này.");

                bool monHocExists = await _context.MonHocs.AnyAsync(x =>
                    x.MaMon == model.MaMon &&
                    x.MaNganh == model.MaNganh);

                if (!monHocExists)
                    ModelState.AddModelError("", "Môn học không thuộc ngành đã chọn.");

                bool isDuplicate = await _context.GiangVienMonHocs.AnyAsync(x =>
                    x.MaGV == model.MaGV &&
                    x.MaMon == model.MaMon);

                if (isDuplicate)
                    ModelState.AddModelError("", "Giảng viên đã được gán môn học này.");

                model.NgayTao = DateTime.Now;
                model.NgayCapNhat = DateTime.Now;
                model.TrangThai = model.TrangThai == 0 ? 0 : 1;

                _context.GiangVienMonHocs.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Gán môn học cho giảng viên thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToSystemError();
            }
        } 
        [HttpGet]
        public async Task<IActionResult> GetMonHocByGiangVienNganh(string maGV, string maNganh)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maGV) || string.IsNullOrWhiteSpace(maNganh))
                    return Json(new List<object>());

                var data = await _context.GiangVienMonHocs
                    .Where(x =>
                        x.MaGV == maGV &&
                        x.MaNganh == maNganh &&
                        x.TrangThai == 1)
                    .Join(_context.MonHocs,
                        gvMon => gvMon.MaMon,
                        mon => mon.MaMon,
                        (gvMon, mon) => new
                        {
                            value = mon.MaMon,
                            text = mon.MaMon + " - " + mon.TenMon
                        })
                    .Distinct()
                    .OrderBy(x => x.value)
                    .ToListAsync();

                return Json(data);
            }
            catch
            {
                return Json(new List<object>());
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var model = await _context.GiangVienMonHocs.FirstOrDefaultAsync(x => x.Id == id);
                if (model == null) return NotFound();

                await LoadGiangVienSelect(model.MaGV);
                await LoadNganhByGiangVienSelect(model.MaGV, model.MaNganh);
                await LoadMonHocByNganhSelect(model.MaNganh, model.MaMon);

                ViewBag.SelectedMaGV = model.MaGV;
                ViewBag.SelectedMaNganh = model.MaNganh;

                return View(model);
            }
            catch
            {
                return RedirectToSystemError();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GiangVienMonHoc model)
        {
            try
            {
                var data = await _context.GiangVienMonHocs.FirstOrDefaultAsync(x => x.Id == id);
                if (data == null) return NotFound();

                model.MaGV = model.MaGV?.Trim() ?? string.Empty;
                model.MaNganh = model.MaNganh?.Trim() ?? string.Empty;
                model.MaMon = model.MaMon?.Trim() ?? string.Empty;

                bool gvExists = await _context.GiangViens.AnyAsync(x => x.MaGV == model.MaGV);
                if (!gvExists)
                    ModelState.AddModelError("", "Giảng viên không tồn tại.");

                bool gvNganhExists = await _context.GiangVienNganhs.AnyAsync(x =>
                    x.MaGV == model.MaGV &&
                    x.MaNganh == model.MaNganh &&
                    x.TrangThai == 1);

                if (!gvNganhExists)
                    ModelState.AddModelError("", "Giảng viên chưa được gán ngành này.");

                bool monHocExists = await _context.MonHocs.AnyAsync(x =>
                    x.MaMon == model.MaMon &&
                    x.MaNganh == model.MaNganh);

                if (!monHocExists)
                    ModelState.AddModelError("", "Môn học không thuộc ngành đã chọn.");

                bool isDuplicate = await _context.GiangVienMonHocs.AnyAsync(x =>
                    x.Id != id &&
                    x.MaGV == model.MaGV &&
                    x.MaMon == model.MaMon);

                if (isDuplicate)
                    ModelState.AddModelError("", "Giảng viên đã được gán môn học này.");

                data.MaGV = model.MaGV;
                data.MaNganh = model.MaNganh;
                data.MaMon = model.MaMon;
                data.TrangThai = model.TrangThai;
                data.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Cập nhật gán môn học thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToSystemError();
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetNganhByGiangVien(string maGV)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maGV))
                    return Json(new List<object>());

                var data = await _context.GiangVienNganhs
                    .Where(x => x.MaGV == maGV && x.TrangThai == 1)
                    .Join(_context.Nganhs,
                        gvn => gvn.MaNganh,
                        n => n.MaNganh,
                        (gvn, n) => new
                        {
                            value = n.MaNganh,
                            text = n.MaNganh + " - " + n.TenNganh
                        })
                    .Distinct()
                    .OrderBy(x => x.value)
                    .ToListAsync();

                return Json(data);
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

        [HttpGet]
        public async Task<IActionResult> GetMonHocByNganh(string maNganh)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maNganh))
                    return Json(new List<object>());

                var data = await _context.MonHocs
                    .Where(x => x.MaNganh == maNganh)
                    .OrderBy(x => x.MaMon)
                    .Select(x => new
                    {
                        value = x.MaMon,
                        text = x.MaMon + " - " + x.TenMon
                    })
                    .ToListAsync();

                return Json(data);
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int status)
        {
            try
            {
                var data = await _context.GiangVienMonHocs.FirstOrDefaultAsync(x => x.Id == id);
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