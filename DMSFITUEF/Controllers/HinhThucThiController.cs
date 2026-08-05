using DMSFITUEF.Data;
using DMSFITUEF.Models.Academic;
using DMSFITUEF.Models.exam;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class HinhThucThiController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HinhThucThiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= INDEX =================

        public async Task<IActionResult> Index(string? TuKhoa, int? TrangThai, int page = 1)
        {
            const int pageSize = 10;
            
            var query = _context.HinhThucThis.Include(s=>s.HinhThucThiMonHocs).AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                TuKhoa = TuKhoa.Trim();
                query = query.Where(x =>
                    x.MaHinhThuc.Contains(TuKhoa) ||
                    x.TenHinhThuc.Contains(TuKhoa) ||
                    (x.MoTa != null && x.MoTa.Contains(TuKhoa)));
            }

            if (TrangThai.HasValue)
                query = query.Where(x => x.TrangThai == TrangThai);

            int totalRecord = await query.CountAsync();

            var data = await query
                .OrderBy(x => x.MaHinhThuc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TuKhoa = TuKhoa;
            ViewBag.TrangThai = TrangThai;
            ViewBag.TotalRecord = totalRecord;
            ViewBag.PageSize = pageSize;
            ViewBag.CurrentPage = page;

            return View(data);
        }

        // ================= CREATE =================

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HinhThucThi model)
        {
            try
            {
                if (_context.HinhThucThis.Any(x => x.MaHinhThuc == model.MaHinhThuc))
                    ModelState.AddModelError("", "Mã hình thức thi đã tồn tại.");

                model.NgayTao = DateTime.Now;
                model.TrangThai = 1;

                _context.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng kiểm tra lại!");
                return View(model);
            }
        }

        // ================= EDIT =================

        public async Task<IActionResult> Edit(int id)
        {
            var model = await _context.HinhThucThis.FindAsync(id);
            if (model == null) return NotFound();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(HinhThucThi model)
        {
            try
            {
                var db = await _context.HinhThucThis.FirstOrDefaultAsync(x => x.Id == model.Id);
                if (db == null) return NotFound();

                db.MaHinhThuc = model.MaHinhThuc;
                db.TenHinhThuc = model.TenHinhThuc;
                db.MoTa = model.MoTa;
                db.TrangThai = model.TrangThai;
                db.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng kiểm tra lại!");
                return View(model);
            }
        }

        // ================= SOFT DELETE / ACTIVATE =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int status)
        {
            var item = await _context.HinhThucThis
                .Include(x => x.HinhThucThiMonHocs)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (item == null)
                return Json(new { success = false, message = "Không tìm thấy hình thức thi." });

            // CHỈ CHẶN KHI TẠM NGƯNG (status = 0)
            if (status == 0 && item.HinhThucThiMonHocs.Any())
            {
                return Json(new
                {
                    success = false,
                    message = $"Không thể tạm ngưng vì đang được sử dụng ({item.HinhThucThiMonHocs.Count} cấu hình)."
                });
            }

            item.TrangThai = status;
            item.NgayCapNhat = DateTime.Now;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = status == 0 ? "Đã tạm ngưng hình thức thi." : "Đã kích hoạt hình thức thi."
            });
        }

    }
}
