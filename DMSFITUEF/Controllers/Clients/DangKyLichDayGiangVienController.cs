using DMSFITUEF.Data;
using DMSFITUEF.Models.moigiang;
using DMSFITUEF.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers.Clients
{
    [Authorize(Roles = "FACULTY_LECTURER,FACULTY_ADJUNCT_LECTURER")]
    [Route("giang-vien")]
    public class DangKyLichDayGiangVienController : Controller
    {
        private readonly ApplicationDbContext _context;
        private IActionResult ChuaDenDot()
        {
            TempData["ErrorMessage"] = "Chưa đến đợt đăng ký. Vui lòng quay lại sau!";
            TempData["NotAvalibale"] = "THÔNG BÁO";
            return RedirectToAction("ThongBaoLoi", "Home");
        }
        public DangKyLichDayGiangVienController(ApplicationDbContext context)
        {
            _context = context;
        }
        private string? GetCurrentMaGV()
        {
            return User.FindFirst("MaGV")?.Value ?? User.Identity?.Name;
        }

        private async Task LoadDropdownsAsync(DangKyLichDayCreateVM? model = null, int? id=0)
        {
              
            ViewBag.HocKys = new SelectList(
                await _context.HocKys
                    .OrderByDescending(x => x.NamHoc)
                    .ThenBy(x => x.TenHocKy)
                    .Select(x => new
                    {
                        x.Id,
                        HienThi = x.TenHocKy + " - " + x.NamHoc
                    }).Where(s=>s.Id == id || id ==0)
                    .ToListAsync(),
                "Id",
                "HienThi",
                model?.MaHocKy
            );

            ViewBag.CapThus = new SelectList(
                await _context.CapThus
                    .OrderBy(x => x.MaCapThu)
                    .Select(x => new
                    {
                        x.Id,
                        HienThi = x.MaCapThu + " - " + x.TenCapThu
                    })
                    .ToListAsync(),
                "Id",
                "HienThi",
                model?.CapThuId
            );

            ViewBag.CaHocs = await _context.CaHocs
                .OrderBy(x => x.SoCa)
                .ToListAsync();
        }
        [Route("lich-dang-ky")]
        public async Task<IActionResult> Index(string? TuKhoa, int? MaHocKy, int? CapThuId, int page = 1)
        {
            try
            {
                string? maGV = GetCurrentMaGV();

                if (string.IsNullOrWhiteSpace(maGV))
                {
                    TempData["Error"] = "Không xác định được thông tin giảng viên đăng nhập.";
                    return View(new List<DangKyLichDayIndexViewModel>());
                }

                int pageSize = 10;

                var query = _context.DangKyLichDays
                    .Include(x => x.GiangVien)
                    .Include(x => x.HocKy)
                    .Include(x => x.CapThu)
                    .Include(x => x.CaHoc)
                    .Where(x => x.MaGV == maGV)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(TuKhoa))
                {
                    query = query.Where(x =>
                        x.GhiChu.Contains(TuKhoa) ||
                        x.CapThu.TenCapThu.Contains(TuKhoa) ||
                        x.CaHoc.TenCa.Contains(TuKhoa));
                }

                if (MaHocKy.HasValue)
                    query = query.Where(x => x.MaHocKy == MaHocKy.Value);

                if (CapThuId.HasValue)
                    query = query.Where(x => x.CapThuId == CapThuId.Value);

                var rawData = await query.ToListAsync();

                var groupedData = rawData
                    .GroupBy(x => new
                    {
                        x.MaGV,
                        HoTenGV = x.GiangVien.HoTen,
                        x.MaHocKy,
                        TenHocKy = x.HocKy.TenHocKy + " - " + x.HocKy.NamHoc,
                        x.CapThuId,
                        TenThu = x.CapThu.TenCapThu
                    })
                    .Select(g => new DangKyLichDayIndexViewModel
                    {
                        MaGV = g.Key.MaGV,
                        HoTenGV = g.Key.HoTenGV,
                        MaHocKy = g.Key.MaHocKy,
                        TenHocKy = g.Key.TenHocKy,
                        CapThuId = g.Key.CapThuId,
                        TenThu = g.Key.TenThu,
                        SoCa = g.Select(x => x.CaHocId).Distinct().Count()
                    })
                    .OrderBy(x => x.MaHocKy)
                    .ThenBy(x => x.CapThuId)
                    .ToList();

                int totalRecord = groupedData.Count;

                var model = groupedData
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                ViewBag.CurrentPage = page;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalRecord = totalRecord;

                ViewBag.TuKhoa = TuKhoa;
                ViewBag.MaHocKy = MaHocKy;
                ViewBag.CapThuId = CapThuId;

                ViewBag.DSHocKy = await _context.HocKys
                    .OrderByDescending(x => x.NamHoc)
                    .ThenBy(x => x.TenHocKy)
                    .ToListAsync();

                ViewBag.DSCapThu = await _context.CapThus
                    .OrderBy(x => x.Id)
                    .ToListAsync();

                return View(model);
            }
            catch
            {
                TempData["Error"] = "Không thể tải danh sách đăng ký lịch dạy. Hãy truy cập lại sau.";
                return View(new List<DangKyLichDayIndexViewModel>());
            }
        }

        [Route("lich-chi-tiet")]
        [HttpGet]
        public async Task<IActionResult> GetChiTietCaByGiangVien(int maHocKy, int capThuId)
        {
            try
            {
                string? maGV = GetCurrentMaGV();

                if (string.IsNullOrWhiteSpace(maGV))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Không xác định được thông tin giảng viên đăng nhập."
                    });
                }

                var data = await _context.DangKyLichDays
                    .Include(x => x.GiangVien)
                    .Include(x => x.HocKy)
                    .Include(x => x.CapThu)
                    .Include(x => x.CaHoc)
                    .Where(x =>
                        x.MaGV == maGV &&
                        x.MaHocKy == maHocKy &&
                        x.CapThuId == capThuId)
                    .OrderBy(x => x.CaHocId)
                    .Select(x => new
                    {
                        id = x.Id,
                        maGV = x.MaGV,
                        hoTen = x.GiangVien.HoTen,
                        hocKy = x.HocKy.TenHocKy + " - " + x.HocKy.NamHoc,
                        thu = x.CapThu.TenCapThu,
                        caHoc = x.CaHoc.TenCa,
                        gioHoc = x.CaHoc.GioBatDau + " - " + x.CaHoc.GioKetThuc,
                        ghiChu = x.GhiChu,
                        trangThai = x.TrangThai
                    })
                    .ToListAsync();

                if (!data.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy chi tiết ca học."
                    });
                }

                return Json(new
                {
                    success = true,
                    maGV = data.First().maGV,
                    hoTen = data.First().hoTen,
                    hocKy = data.First().hocKy,
                    thu = data.First().thu,
                    items = data
                });
            }
            catch
            {
                return Json(new
                {
                    success = false,
                    message = "Lỗi tải chi tiết ca học. Hãy truy cập lại sau."
                });
            }
        }

        [HttpGet("lich-dang-ky/them-moi")]
        public async Task<IActionResult> Create()
        {
            try
            {
                string? maGV = GetCurrentMaGV();

                if (string.IsNullOrWhiteSpace(maGV))
                {
                    TempData["Error"] = "Không xác định được thông tin giảng viên đăng nhập.";
                    return RedirectToAction(nameof(Index));
                }

                var giangVien = await _context.GiangViens
                    .FirstOrDefaultAsync(x => x.MaGV == maGV);

                if (giangVien == null)
                {
                    TempData["Error"] = "Không tìm thấy thông tin giảng viên.";
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.MaGV = giangVien.MaGV;
                ViewBag.HoTenGV = giangVien.HoTen;

                var model = new DangKyLichDayCreateVM
                {
                    MaGV = maGV
                };

                DotMoiGiang dot = new DotMoiGiang();
                dot = _context.DotMoiGiangs.Where(s => s.IsActive == true && s.IsCompleted == false).OrderByDescending(s => s.Id).FirstOrDefault();
                if (dot == null)
                {
                    return ChuaDenDot();
                }
                await LoadDropdownsAsync(model, dot.MaHocKy);

                return View(model);
            }
            catch
            {
                TempData["Error"] = "Không thể mở màn hình đăng ký lịch dạy. Hãy truy cập lại sau.";
                return RedirectToAction(nameof(Index));
            }
        }
        [HttpPost("lich-dang-ky/them-moi")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DangKyLichDayCreateVM model)
        {
            ViewBag.HocKys = new SelectList(_context.HocKys, "Id", "TenHocKy", model.MaHocKy);
            ViewBag.CapThus = new SelectList(_context.CapThus, "Id", "TenCapThu", model.CapThuId);
            ViewBag.CaHocs = await _context.CaHocs.OrderBy(x => x.SoCa).ToListAsync();

            if (!ModelState.IsValid)
                return View(model);

            if (model.CaHocIds == null || !model.CaHocIds.Any())
            {
                ModelState.AddModelError("CaHocIds", "Vui lòng chọn ít nhất một ca học.");
                return View(model);
            }

            var caDaTonTai = await _context.DangKyLichDays
                .Where(x =>
                    x.MaGV == model.MaGV &&
                    x.MaHocKy == model.MaHocKy &&
                    x.CapThuId == model.CapThuId &&
                    model.CaHocIds.Contains(x.CaHocId))
                .Select(x => x.CaHocId)
                .ToListAsync();

            var caCanThem = model.CaHocIds
                .Where(caId => !caDaTonTai.Contains(caId))
                .Distinct()
                .ToList();

            foreach (var caId in caCanThem)
            {
                _context.DangKyLichDays.Add(new DangKyLichDay
                {
                    MaGV = model.MaGV,
                    MaHocKy = model.MaHocKy,
                    CapThuId = model.CapThuId,
                    CaHocId = caId,
                    GhiChu = model.GhiChu,
                    TrangThai = 1,
                    NgayTao = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var model = await _context.DangKyLichDays.FirstOrDefaultAsync(x => x.Id == id);
                if (model == null) return NotFound();

                ViewBag.GiangVienList = new SelectList(
                    _context.GiangViens.OrderBy(x => x.MaGV).Select(x => new
                    {
                        x.MaGV,
                        HienThi = x.MaGV + " - " + x.HoTen
                    }),
                    "MaGV",
                    "HienThi",
                    model.MaGV
                );

                ViewBag.HocKyList = new SelectList(
                    _context.HocKys.OrderByDescending(x => x.NamHoc).ThenBy(x => x.TenHocKy).Select(x => new
                    {
                        x.Id,
                        HienThi = x.TenHocKy + " - " + x.NamHoc
                    }),
                    "Id",
                    "HienThi",
                    model.MaHocKy
                );

                ViewBag.CapThuList = new SelectList(
                    _context.CapThus.OrderBy(x => x.MaCapThu).Select(x => new
                    {
                        x.Id,
                        HienThi = x.MaCapThu + " - " + x.TenCapThu
                    }),
                    "Id",
                    "HienThi",
                    model.CapThuId
                );

                ViewBag.CaHocList = new SelectList(
                    _context.CaHocs.OrderBy(x => x.SoCa).Select(x => new
                    {
                        x.Id,
                        HienThi = "Ca " + x.SoCa + " - " + x.TenCa + " (" + x.GioBatDau + " - " + x.GioKetThuc + ")"
                    }),
                    "Id",
                    "HienThi",
                    model.CaHocId
                );

                return View(model);
            }
            catch
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DangKyLichDay model)
        {
            if (id != model.Id) return NotFound();

            try
            {
                var dangKy = await _context.DangKyLichDays.FirstOrDefaultAsync(x => x.Id == id);
                if (dangKy == null) return NotFound();

                model.MaGV = model.MaGV?.Trim() ?? string.Empty;
                model.GhiChu = model.GhiChu?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(model.MaGV))
                    ModelState.AddModelError("MaGV", "Vui lòng chọn giảng viên.");

                bool gvExists = await _context.GiangViens.AnyAsync(x => x.MaGV == model.MaGV);
                if (!gvExists)
                    ModelState.AddModelError("MaGV", "Giảng viên không tồn tại.");

                bool hocKyExists = await _context.HocKys.AnyAsync(x => x.Id == model.MaHocKy);
                if (!hocKyExists)
                    ModelState.AddModelError("MaHocKy", "Học kỳ không tồn tại.");

                bool capThuExists = await _context.CapThus.AnyAsync(x => x.Id == model.CapThuId);
                if (!capThuExists)
                    ModelState.AddModelError("CapThuId", "Cặp thứ không tồn tại.");

                bool caHocExists = await _context.CaHocs.AnyAsync(x => x.Id == model.CaHocId);
                if (!caHocExists)
                    ModelState.AddModelError("CaHocId", "Ca học không tồn tại.");

                bool isDuplicate = await _context.DangKyLichDays.AnyAsync(x =>
                    x.Id != id &&
                    x.MaGV == model.MaGV &&
                    x.MaHocKy == model.MaHocKy &&
                    x.CapThuId == model.CapThuId &&
                    x.CaHocId == model.CaHocId);

                if (isDuplicate)
                    ModelState.AddModelError("", "Đăng ký lịch dạy đã tồn tại.");


                dangKy.MaGV = model.MaGV;
                dangKy.MaHocKy = model.MaHocKy;
                dangKy.CapThuId = model.CapThuId;
                dangKy.CaHocId = model.CaHocId;
                dangKy.GhiChu = model.GhiChu;
                dangKy.TrangThai = model.TrangThai;
                dangKy.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng thử lại sau!!!");

                ViewBag.GiangVienList = new SelectList(
                    _context.GiangViens.OrderBy(x => x.MaGV).Select(x => new
                    {
                        x.MaGV,
                        HienThi = x.MaGV + " - " + x.HoTen
                    }),
                    "MaGV",
                    "HienThi",
                    model.MaGV
                );

                ViewBag.HocKyList = new SelectList(
                    _context.HocKys.OrderByDescending(x => x.NamHoc).ThenBy(x => x.TenHocKy).Select(x => new
                    {
                        x.Id,
                        HienThi = x.TenHocKy + " - " + x.NamHoc
                    }),
                    "Id",
                    "HienThi",
                    model.MaHocKy
                );

                ViewBag.CapThuList = new SelectList(
                    _context.CapThus.OrderBy(x => x.MaCapThu).Select(x => new
                    {
                        x.Id,
                        HienThi = x.MaCapThu + " - " + x.TenCapThu
                    }),
                    "Id",
                    "HienThi",
                    model.CapThuId
                );

                ViewBag.CaHocList = new SelectList(
                    _context.CaHocs.OrderBy(x => x.SoCa).Select(x => new
                    {
                        x.Id,
                        HienThi = "Ca " + x.SoCa + " - " + x.TenCa + " (" + x.GioBatDau + " - " + x.GioKetThuc + ")"
                    }),
                    "Id",
                    "HienThi",
                    model.CaHocId
                );

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int status)
        {
            try
            {
                var dangKy = await _context.DangKyLichDays.FirstOrDefaultAsync(x => x.Id == id);
                if (dangKy == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy đăng ký lịch dạy."
                    });
                }

                dangKy.TrangThai = status;
                dangKy.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = status == 1
                        ? "Kích hoạt đăng ký lịch dạy thành công."
                        : "Tạm ngưng đăng ký lịch dạy thành công."
                });
            }
            catch
            {
                return Json(new
                {
                    success = false,
                    message = "Không thể cập nhật trạng thái đăng ký lịch dạy."
                });
            }
        }
    }
}
