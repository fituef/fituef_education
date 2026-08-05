using DMSFITUEF.Data;
using DMSFITUEF.Models.Academic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class LoaiTaiLieuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoaiTaiLieuController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index(string? TuKhoa, int? TrangThai, int page = 1)
        {
            const int pageSize = 10;

            var query = _context.LoaiTaiLieus.AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                query = query.Where(x =>
                    x.TenLoai.Contains(TuKhoa) ||
                    (x.MoTa != null && x.MoTa.Contains(TuKhoa)));
            }

            if (TrangThai.HasValue)
                query = query.Where(x => x.TrangThai == TrangThai);

            int totalRecord = await query.CountAsync();

            var data = await query
                .OrderBy(x => x.TenLoai)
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
        public async Task<IActionResult> Create(LoaiTaiLieu model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                // CHECK TRÙNG (CHẶT)
                var ten = (model.TenLoai ?? "").Trim();
                bool exist = await _context.LoaiTaiLieus
                    .AnyAsync(x => x.TenLoai.ToLower() == ten.ToLower());

                if (exist)
                {
                    ModelState.AddModelError("", "Tên loại tài liệu đã tồn tại.");
                    return View(model);
                }

                model.TenLoai = ten;
                model.NgayTao = DateTime.Now;
                if (model.TrangThai != 0 && model.TrangThai != 1) model.TrangThai = 1;

                _context.LoaiTaiLieus.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng kiểm tra lại!!!");
                return View(model);
            }
        }

        // ================= EDIT =================
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _context.LoaiTaiLieus.FindAsync(id);
            if (model == null) return NotFound();
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(LoaiTaiLieu model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                var db = await _context.LoaiTaiLieus.FirstOrDefaultAsync(x => x.Id == model.Id);
                if (db == null) return NotFound();

                // CHECK TRÙNG (CHẶT)
                var ten = (model.TenLoai ?? "").Trim();
                bool exist = await _context.LoaiTaiLieus.AnyAsync(x =>
                    x.Id != model.Id &&
                    x.TenLoai.ToLower() == ten.ToLower());

                if (exist)
                {
                    ModelState.AddModelError("", "Tên loại tài liệu đã tồn tại.");
                    return View(model);
                }

                // UPDATE
                db.TenLoai = ten;
                db.MoTa = model.MoTa;
                db.TrangThai = model.TrangThai;
                db.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng kiểm tra lại!!!");
                return View(model);
            }
        }

        // ================= SOFT DELETE / ACTIVATE (AJAX) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int status)
        {
            try
            {
                var entity = await _context.LoaiTaiLieus.FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                    return Json(new { success = false, message = "Không tìm thấy loại tài liệu." });

                entity.TrangThai = status;
                entity.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = status == 0 ? "Đã tạm ngưng loại tài liệu." : "Đã kích hoạt loại tài liệu."
                });
            }
            catch
            {
                return Json(new { success = false, message = "Có lỗi xảy ra. Vui lòng thử lại." });
            }
        }

        // ================= CHECK TRÙNG REALTIME =================
        [HttpGet]
        public async Task<IActionResult> CheckDuplicate(string tenLoai, int? id)
        {
            var ten = (tenLoai ?? "").Trim();

            if (string.IsNullOrEmpty(ten))
                return Json(new { ok = false, message = "Tên loại không được để trống." });

            bool exist = await _context.LoaiTaiLieus.AnyAsync(x =>
                x.Id != (id ?? 0) &&
                x.TenLoai.ToLower() == ten.ToLower());

            return Json(new
            {
                ok = !exist,
                message = exist ? "Tên loại tài liệu đã tồn tại." : ""
            });
        }
    }
}
