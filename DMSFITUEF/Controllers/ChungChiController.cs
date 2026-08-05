using DMSFITUEF.Data;
using DMSFITUEF.Models;
using DMSFITUEF.Models.Academic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class ChungChiController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChungChiController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? TuKhoa, int? LoaiChungChiId, int? TrangThai, int page = 1)
        {
            try
            {
                const int pageSize = 10;

                var query = _context.ChungChis
                    .Include(x => x.LoaiChungChi)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(TuKhoa))
                {
                    string keyword = TuKhoa.Trim();
                    query = query.Where(x =>
                        x.TenChungChi.Contains(keyword) ||
                        x.LoaiChungChi.TenLoai.Contains(keyword));
                }

                if (LoaiChungChiId.HasValue)
                    query = query.Where(x => x.LoaiChungChiId == LoaiChungChiId.Value);

                if (TrangThai.HasValue)
                    query = query.Where(x => x.TrangThai == TrangThai.Value);

                int totalRecord = await query.CountAsync();

                var data = await query
                    .OrderByDescending(x => x.NgayTao)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                ViewBag.TuKhoa = TuKhoa;
                ViewBag.LoaiChungChiId = LoaiChungChiId;
                ViewBag.TrangThai = TrangThai;
                ViewBag.TotalRecord = totalRecord;
                ViewBag.PageSize = pageSize;
                ViewBag.CurrentPage = page;

                ViewBag.DSLoaiChungChi = await _context.LoaiChungChis
                    .Where(x => x.TrangThai == 1)
                    .OrderBy(x => x.TenLoai)
                    .ToListAsync();

                return View(data);
            }
            catch
            {
                ViewBag.DSLoaiChungChi = new List<LoaiChungChi>();
                return View(new List<ChungChi>());
            }
        }

        public async Task<IActionResult> Create()
        {
            await LoadLoaiChungChi();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ChungChi model)
        {
            try
            {

                string tenChungChi = model.TenChungChi?.Trim() ?? string.Empty;

                bool isDuplicate = await _context.ChungChis.AnyAsync(x =>
                    x.TenChungChi == tenChungChi &&
                    x.LoaiChungChiId == model.LoaiChungChiId);

                if (isDuplicate)
                {
                    ModelState.AddModelError("", "Chứng chỉ đã tồn tại trong loại chứng chỉ này.");
                    await LoadLoaiChungChi(model.LoaiChungChiId);
                    return View(model);
                }

                model.TenChungChi = tenChungChi;
                model.TrangThai = 1;
                model.NgayTao = DateTime.Now;
                model.NgayCapNhat = DateTime.Now;

                _context.ChungChis.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Lỗi thực hiện. Vui lòng thử lại sau!!!");
                await LoadLoaiChungChi(model.LoaiChungChiId);
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var chungChi = await _context.ChungChis.FindAsync(id);
                if (chungChi == null) return NotFound();

                await LoadLoaiChungChi(chungChi.LoaiChungChiId);
                return View(chungChi);
            }
            catch
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ChungChi model)
        {
            try
            {

                var chungChi = await _context.ChungChis.FirstOrDefaultAsync(x => x.Id == id);
                if (chungChi == null) return NotFound();

                string tenChungChi = model.TenChungChi?.Trim() ?? string.Empty;

                bool isDuplicate = await _context.ChungChis.AnyAsync(x =>
                    x.Id != id &&
                    x.TenChungChi == tenChungChi &&
                    x.LoaiChungChiId == model.LoaiChungChiId);

                if (isDuplicate)
                {
                    ModelState.AddModelError("", "Chứng chỉ đã tồn tại trong loại chứng chỉ này.");
                    model.Id = id;
                    await LoadLoaiChungChi(model.LoaiChungChiId);
                    return View(model);
                }

                chungChi.TenChungChi = tenChungChi;
                chungChi.LoaiChungChiId = model.LoaiChungChiId;
                chungChi.TrangThai = model.TrangThai;
                chungChi.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng thử lại sau!!!");
                model.Id = id;
                await LoadLoaiChungChi(model.LoaiChungChiId);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int status)
        {
            try
            {
                var chungChi = await _context.ChungChis.FirstOrDefaultAsync(x => x.Id == id);
                if (chungChi == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy chứng chỉ."
                    });
                }

                chungChi.TrangThai = status;
                chungChi.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = status == 1
                        ? "Kích hoạt chứng chỉ thành công."
                        : "Tạm ngưng chứng chỉ thành công."
                });
            }
            catch
            {
                return Json(new
                {
                    success = false,
                    message = "Không thể cập nhật trạng thái chứng chỉ."
                });
            }
        }

        private async Task LoadLoaiChungChi(object? selectedValue = null)
        {
            var dsLoai = await _context.LoaiChungChis
                .Where(x => x.TrangThai == 1)
                .OrderBy(x => x.TenLoai)
                .ToListAsync();

            ViewBag.LoaiChungChiList = new SelectList(dsLoai, "Id", "TenLoai", selectedValue);
        }
    }
}