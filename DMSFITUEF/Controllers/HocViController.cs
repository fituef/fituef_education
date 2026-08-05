using DMSFITUEF.Data;
using DMSFITUEF.Models.Academic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using DMSFITUEF.Models.Academic;

    public class HocViController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HocViController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(string? TuKhoa, int? TrangThai, int page = 1)
        {
            try
            {
                const int pageSize = 10;

                var query = _context.HocVis.AsQueryable();

                if (!string.IsNullOrWhiteSpace(TuKhoa))
                {
                    string keyword = TuKhoa.Trim();
                    query = query.Where(x =>
                        x.MaHV.Contains(keyword) ||
                        x.TenHocVi.Contains(keyword) ||
                        x.Mota.Contains(keyword));
                }

                if (TrangThai.HasValue)
                    query = query.Where(x => x.TrangThai == TrangThai.Value);

                int totalRecord = await query.CountAsync();

                var data = await query
                    .OrderByDescending(x => x.NgayTao)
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
            catch
            {
                return View(new List<HocVi>());
            }
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HocVi model)
        {
            try
            {
                bool isDuplicate = await _context.HocVis.AnyAsync(x =>
               x.MaHV == model.MaHV ||
               x.TenHocVi == model.TenHocVi);

                if (isDuplicate)
                {
                    ModelState.AddModelError("", "Học vị đã tồn tại.");
                    return View(model);
                }

                model.MaHV = model.MaHV.Trim();
                model.TenHocVi = model.TenHocVi.Trim();
                model.Mota = model.Mota.Trim();
                model.TrangThai = 1;
                model.NgayTao = DateTime.Now;
                model.NgayCapNhat = DateTime.Now;

                _context.HocVis.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Lỗi thực hiện. Vui lòng thử lại sau!!!");
                return View(model);
            }
        }
         
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

           try
            {
                var hocVi = await _context.HocVis.FindAsync(id);
                if (hocVi == null) return NotFound();

                return View(hocVi);
            }
            catch
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HocVi model)
        {


            try
            {
                var hocVi = await _context.HocVis.FirstOrDefaultAsync(x => x.MaHocVi == id);
                if (hocVi == null) return NotFound();

                bool isDuplicate = await _context.HocVis.AnyAsync(x =>
                    x.MaHocVi != id &&
                    (x.MaHV == model.MaHV || x.TenHocVi == model.TenHocVi));

                if (isDuplicate)
                {
                    ModelState.AddModelError("", "Học vị đã tồn tại.");
                    model.MaHocVi = id;
                    return View(model);
                }

                hocVi.MaHV = model.MaHV.Trim();
                hocVi.TenHocVi = model.TenHocVi.Trim();
                hocVi.Mota = model.Mota.Trim();
                hocVi.TrangThai = model.TrangThai;
                hocVi.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng thử lại sau!!!");
                return View(model);
            }
        }

        // =========================
        // SOFT DELETE / ACTIVATE (AJAX)
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int status)
        {
            try
            {
                var hocVi = await _context.HocVis.FirstOrDefaultAsync(x => x.MaHocVi == id);
                if (hocVi == null)
                    return Json(new { success = false, message = "Không tìm thấy học vị." });

                hocVi.TrangThai = status;
                hocVi.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = status == 1
                        ? "Kích hoạt học vị thành công."
                        : "Tạm ngưng học vị thành công."
                });
            }
            catch
            {
                return Json(new
                {
                    success = false,
                    message = "Không thể cập nhật trạng thái học vị."
                });
            }
        }
    }

}
