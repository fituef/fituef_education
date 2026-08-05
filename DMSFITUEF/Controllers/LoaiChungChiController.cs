using DMSFITUEF.Data;
using DMSFITUEF.Models;
using DMSFITUEF.Models.Academic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class LoaiChungChiController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoaiChungChiController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? TuKhoa, int? TrangThai, int page = 1)
        {
            try
            {
                const int pageSize = 10;

                var query = _context.LoaiChungChis.AsQueryable();

                if (!string.IsNullOrWhiteSpace(TuKhoa))
                {
                    string keyword = TuKhoa.Trim();
                    query = query.Where(x =>
                        x.TenLoai.Contains(keyword) ||
                        (x.MoTa != null && x.MoTa.Contains(keyword)));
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
                return View(new List<LoaiChungChi>());
            }
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LoaiChungChi model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                string tenLoai = model.TenLoai?.Trim() ?? string.Empty;
                string? moTa = model.MoTa?.Trim();

                bool isDuplicate = await _context.LoaiChungChis.AnyAsync(x =>
                    x.TenLoai == tenLoai);

                if (isDuplicate)
                {
                    ModelState.AddModelError("", "Loại chứng chỉ đã tồn tại.");
                    return View(model);
                }

                model.TenLoai = tenLoai;
                model.MoTa = moTa;
                model.TrangThai = 1;
                model.NgayTao = DateTime.Now;
                model.NgayCapNhat = DateTime.Now;

                _context.LoaiChungChis.Add(model);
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
                var loaiChungChi = await _context.LoaiChungChis.FindAsync(id);
                if (loaiChungChi == null) return NotFound();

                return View(loaiChungChi);
            }
            catch
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LoaiChungChi model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    model.Id = id;
                    return View(model);
                }

                var loaiChungChi = await _context.LoaiChungChis.FirstOrDefaultAsync(x => x.Id == id);
                if (loaiChungChi == null) return NotFound();

                string tenLoai = model.TenLoai?.Trim() ?? string.Empty;
                string? moTa = model.MoTa?.Trim();

                bool isDuplicate = await _context.LoaiChungChis.AnyAsync(x =>
                    x.Id != id && x.TenLoai == tenLoai);

                if (isDuplicate)
                {
                    ModelState.AddModelError("", "Loại chứng chỉ đã tồn tại.");
                    model.Id = id;
                    return View(model);
                }

                loaiChungChi.TenLoai = tenLoai;
                loaiChungChi.MoTa = moTa;
                loaiChungChi.TrangThai = model.TrangThai;
                loaiChungChi.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng thử lại sau!!!");
                model.Id = id;
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int status)
        {
            try
            {
                var loaiChungChi = await _context.LoaiChungChis.FirstOrDefaultAsync(x => x.Id == id);
                if (loaiChungChi == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy loại chứng chỉ."
                    });
                }

                loaiChungChi.TrangThai = status;
                loaiChungChi.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = status == 1
                        ? "Kích hoạt loại chứng chỉ thành công."
                        : "Tạm ngưng loại chứng chỉ thành công."
                });
            }
            catch
            {
                return Json(new
                {
                    success = false,
                    message = "Không thể cập nhật trạng thái loại chứng chỉ."
                });
            }
        }
    }
}