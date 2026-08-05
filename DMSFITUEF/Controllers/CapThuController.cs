using DMSFITUEF.Data;
using DMSFITUEF.Models;
using DMSFITUEF.Models.moigiang;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class CapThuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CapThuController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? TuKhoa, int page = 1)
        {
            try
            {
                const int pageSize = 10;

                var query = _context.CapThus.AsQueryable();

                if (!string.IsNullOrWhiteSpace(TuKhoa))
                {
                    string keyword = TuKhoa.Trim();
                    query = query.Where(x =>
                        x.MaCapThu.Contains(keyword) ||
                        x.TenCapThu.Contains(keyword));
                }

                int totalRecord = await query.CountAsync();

                var data = await query
                    .OrderBy(x => x.MaCapThu)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                ViewBag.TuKhoa = TuKhoa;
                ViewBag.TotalRecord = totalRecord;
                ViewBag.PageSize = pageSize;
                ViewBag.CurrentPage = page;

                return View(data);
            }
            catch
            {
                ViewBag.TuKhoa = TuKhoa;
                ViewBag.TotalRecord = 0;
                ViewBag.PageSize = 10;
                ViewBag.CurrentPage = 1;
                return View(new List<CapThu>());
            }
        }

        public IActionResult Create()
        {
            return View(new CapThu());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CapThu model)
        {
            try
            {
                model.MaCapThu = model.MaCapThu?.Trim() ?? string.Empty;
                model.TenCapThu = model.TenCapThu?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(model.MaCapThu))
                    ModelState.AddModelError("MaCapThu", "Vui lòng nhập mã cặp thứ.");

                if (string.IsNullOrWhiteSpace(model.TenCapThu))
                    ModelState.AddModelError("TenCapThu", "Vui lòng nhập tên cặp thứ.");

                bool isDuplicate = await _context.CapThus
    .AnyAsync(x => x.MaCapThu.Trim().ToUpper() == model.MaCapThu.Trim().ToUpper());
                if (isDuplicate)
                    ModelState.AddModelError("MaCapThu", "Mã cặp thứ đã tồn tại.");

                if (!ModelState.IsValid)
                    return View(model);

                _context.CapThus.Add(model);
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
                var model = await _context.CapThus.FirstOrDefaultAsync(x => x.Id == id);
                if (model == null) return NotFound();

                return View(model);
            }
            catch
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CapThu model)
        {
            if (id != model.Id) return NotFound();

            try
            {
                var capThu = await _context.CapThus.FirstOrDefaultAsync(x => x.Id == id);
                if (capThu == null) return NotFound();

                model.MaCapThu = model.MaCapThu?.Trim() ?? string.Empty;
                model.TenCapThu = model.TenCapThu?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(model.MaCapThu))
                    ModelState.AddModelError("MaCapThu", "Vui lòng nhập mã cặp thứ.");

                if (string.IsNullOrWhiteSpace(model.TenCapThu))
                    ModelState.AddModelError("TenCapThu", "Vui lòng nhập tên cặp thứ.");

                bool isDuplicate = await _context.CapThus
    .AnyAsync(x => x.Id != id && x.MaCapThu.Trim().ToUpper() == model.MaCapThu.Trim().ToUpper());
                if (isDuplicate)
                    ModelState.AddModelError("MaCapThu", "Mã cặp thứ đã tồn tại.");

                if (!ModelState.IsValid)
                    return View(model);

                capThu.MaCapThu = model.MaCapThu;
                capThu.TenCapThu = model.TenCapThu;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng thử lại sau!!!");
                return View(model);
            }
        }
    }
}