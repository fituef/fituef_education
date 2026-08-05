using DMSFITUEF.Data;
using DMSFITUEF.Models;
using DMSFITUEF.Models.Academic;
using DMSFITUEF.Models.Profile;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class KinhNghiemGiangDayController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KinhNghiemGiangDayController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? TuKhoa, string? MaGV, int? TrangThai, int page = 1)
        {
            try
            {
                const int pageSize = 10;

                var query = _context.KinhNghiemGiangDays
                    .Include(x => x.GiangVien)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(TuKhoa))
                {
                    string keyword = TuKhoa.Trim();
                    query = query.Where(x =>
                        x.MaGV.Contains(keyword) ||
                        x.DonVi.Contains(keyword) ||
                        (x.ThoiGian != null && x.ThoiGian.Contains(keyword)) ||
                        (x.ChucVu != null && x.ChucVu.Contains(keyword)) ||
                        (x.MoTa != null && x.MoTa.Contains(keyword)));
                }

                if (!string.IsNullOrWhiteSpace(MaGV))
                    query = query.Where(x => x.MaGV == MaGV);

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
                ViewBag.TrangThai = TrangThai;
                ViewBag.TotalRecord = totalRecord;
                ViewBag.PageSize = pageSize;
                ViewBag.CurrentPage = page;

                ViewBag.DSGiangVien = await _context.GiangViens
                    .OrderBy(x => x.MaGV)
                    .ToListAsync();

                return View(data);
            }
            catch
            {
                ViewBag.DSGiangVien = new List<GiangVien>();
                return View(new List<KinhNghiemGiangDay>());
            }
        }

        public async Task<IActionResult> Create()
        {
            await LoadGiangVien();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(KinhNghiemGiangDay model)
        {
            try
            {
                model.MaGV = model.MaGV?.Trim() ?? string.Empty;
                model.DonVi = model.DonVi?.Trim() ?? string.Empty;
                model.ThoiGian = string.IsNullOrWhiteSpace(model.ThoiGian) ? null : model.ThoiGian.Trim();
                model.ChucVu = string.IsNullOrWhiteSpace(model.ChucVu) ? null : model.ChucVu.Trim();
                model.MoTa = string.IsNullOrWhiteSpace(model.MoTa) ? null : model.MoTa.Trim();

                bool giangVienExists = await _context.GiangViens.AnyAsync(x => x.MaGV == model.MaGV);
                if (!giangVienExists)
                {
                    ModelState.AddModelError("", "Giảng viên không tồn tại.");
                    await LoadGiangVien(model.MaGV);
                    return View(model);
                }

                bool isDuplicate = await _context.KinhNghiemGiangDays.AnyAsync(x =>
                    x.MaGV == model.MaGV &&
                    x.DonVi == model.DonVi &&
                    (x.ThoiGian ?? "") == (model.ThoiGian ?? "") &&
                    (x.ChucVu ?? "") == (model.ChucVu ?? ""));

                if (isDuplicate)
                {
                    ModelState.AddModelError("", "Kinh nghiệm giảng dạy đã tồn tại.");
                    await LoadGiangVien(model.MaGV);
                    return View(model);
                }

                model.TrangThai = 1;
                model.NgayTao = DateTime.Now;
                model.NgayCapNhat = DateTime.Now;

                _context.KinhNghiemGiangDays.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Lỗi thực hiện. Vui lòng thử lại sau!!!");
                await LoadGiangVien(model.MaGV);
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var kinhNghiem = await _context.KinhNghiemGiangDays.FindAsync(id);
                if (kinhNghiem == null) return NotFound();

                await LoadGiangVien(kinhNghiem.MaGV);
                return View(kinhNghiem);
            }
            catch
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, KinhNghiemGiangDay model)
        {
            try
            {
                var kinhNghiem = await _context.KinhNghiemGiangDays.FirstOrDefaultAsync(x => x.MaKN == id);
                if (kinhNghiem == null) return NotFound();

                model.MaGV = model.MaGV?.Trim() ?? string.Empty;
                model.DonVi = model.DonVi?.Trim() ?? string.Empty;
                model.ThoiGian = string.IsNullOrWhiteSpace(model.ThoiGian) ? null : model.ThoiGian.Trim();
                model.ChucVu = string.IsNullOrWhiteSpace(model.ChucVu) ? null : model.ChucVu.Trim();
                model.MoTa = string.IsNullOrWhiteSpace(model.MoTa) ? null : model.MoTa.Trim();

                bool giangVienExists = await _context.GiangViens.AnyAsync(x => x.MaGV == model.MaGV);
                if (!giangVienExists)
                {
                    ModelState.AddModelError("", "Giảng viên không tồn tại.");
                    model.MaKN = id;
                    await LoadGiangVien(model.MaGV);
                    return View(model);
                }

                bool isDuplicate = await _context.KinhNghiemGiangDays.AnyAsync(x =>
                    x.MaKN != id &&
                    x.MaGV == model.MaGV &&
                    x.DonVi == model.DonVi &&
                    (x.ThoiGian ?? "") == (model.ThoiGian ?? "") &&
                    (x.ChucVu ?? "") == (model.ChucVu ?? ""));

                if (isDuplicate)
                {
                    ModelState.AddModelError("", "Kinh nghiệm giảng dạy đã tồn tại.");
                    model.MaKN = id;
                    await LoadGiangVien(model.MaGV);
                    return View(model);
                }

                kinhNghiem.MaGV = model.MaGV;
                kinhNghiem.DonVi = model.DonVi;
                kinhNghiem.ThoiGian = model.ThoiGian;
                kinhNghiem.ChucVu = model.ChucVu;
                kinhNghiem.MoTa = model.MoTa;
                kinhNghiem.TrangThai = model.TrangThai;
                kinhNghiem.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng thử lại sau!!!");
                model.MaKN = id;
                await LoadGiangVien(model.MaGV);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int status)
        {
            try
            {
                var kinhNghiem = await _context.KinhNghiemGiangDays.FirstOrDefaultAsync(x => x.MaKN == id);
                if (kinhNghiem == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy kinh nghiệm giảng dạy."
                    });
                }

                kinhNghiem.TrangThai = status;
                kinhNghiem.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = status == 1
                        ? "Kích hoạt kinh nghiệm giảng dạy thành công."
                        : "Tạm ngưng kinh nghiệm giảng dạy thành công."
                });
            }
            catch
            {
                return Json(new
                {
                    success = false,
                    message = "Không thể cập nhật trạng thái kinh nghiệm giảng dạy."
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
                    HienThi = x.MaGV + " - " + x.HoTen
                })
                .ToListAsync();

            ViewBag.GiangVienList = new SelectList(dsGiangVien, "MaGV", "HienThi", selectedValue);
        }
    }
}