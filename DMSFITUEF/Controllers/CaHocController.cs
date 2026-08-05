using DMSFITUEF.Data;
using DMSFITUEF.Models.moigiang;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class CaHocController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CaHocController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? TuKhoa, int page = 1)
        {
            try
            {
                const int pageSize = 10;

                var query = _context.CaHocs.AsQueryable();

                if (!string.IsNullOrWhiteSpace(TuKhoa))
                {
                    string keyword = TuKhoa.Trim();
                    query = query.Where(x =>
                        x.SoCa.ToString().Contains(keyword) ||
                        x.TenCa.Contains(keyword) ||
                        x.TietBatDau.ToString().Contains(keyword) ||
                        x.GioBatDau.Contains(keyword) ||
                        x.GioKetThuc.Contains(keyword));
                }

                int totalRecord = await query.CountAsync();

                var data = await query
                    .OrderBy(x => x.SoCa)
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
                return View(new List<CaHoc>());
            }
        }

        public IActionResult Create()
        {
            return View(new CaHoc());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CaHoc model)
        {
            try
            {
                model.TenCa = model.TenCa?.Trim() ?? string.Empty;
                model.GioBatDau = model.GioBatDau?.Trim() ?? string.Empty;
                model.GioKetThuc = model.GioKetThuc?.Trim() ?? string.Empty;

                if (model.SoCa <= 0)
                    ModelState.AddModelError("SoCa", "Số ca phải lớn hơn 0.");

                if (string.IsNullOrWhiteSpace(model.TenCa))
                    ModelState.AddModelError("TenCa", "Vui lòng nhập tên ca.");

                if (model.TietBatDau <= 0)
                    ModelState.AddModelError("TietBatDau", "Tiết bắt đầu phải lớn hơn 0.");

                if (string.IsNullOrWhiteSpace(model.GioBatDau))
                    ModelState.AddModelError("GioBatDau", "Vui lòng nhập giờ bắt đầu.");

                if (string.IsNullOrWhiteSpace(model.GioKetThuc))
                    ModelState.AddModelError("GioKetThuc", "Vui lòng nhập giờ kết thúc.");

                bool isDuplicate = await _context.CaHocs.AnyAsync(x => x.SoCa == model.SoCa);
                if (isDuplicate)
                    ModelState.AddModelError("SoCa", "Số ca đã tồn tại.");

                if (!ModelState.IsValid)
                    return View(model);

                _context.CaHocs.Add(model);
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
                var model = await _context.CaHocs.FirstOrDefaultAsync(x => x.Id == id);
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
        public async Task<IActionResult> Edit(int id, CaHoc model)
        {
            if (id != model.Id) return NotFound();

            try
            {
                var caHoc = await _context.CaHocs.FirstOrDefaultAsync(x => x.Id == id);
                if (caHoc == null) return NotFound();

                model.TenCa = model.TenCa?.Trim() ?? string.Empty;
                model.GioBatDau = model.GioBatDau?.Trim() ?? string.Empty;
                model.GioKetThuc = model.GioKetThuc?.Trim() ?? string.Empty;

                if (model.SoCa <= 0)
                    ModelState.AddModelError("SoCa", "Số ca phải lớn hơn 0.");

                if (string.IsNullOrWhiteSpace(model.TenCa))
                    ModelState.AddModelError("TenCa", "Vui lòng nhập tên ca.");

                if (model.TietBatDau <= 0)
                    ModelState.AddModelError("TietBatDau", "Tiết bắt đầu phải lớn hơn 0.");

                if (string.IsNullOrWhiteSpace(model.GioBatDau))
                    ModelState.AddModelError("GioBatDau", "Vui lòng nhập giờ bắt đầu.");

                if (string.IsNullOrWhiteSpace(model.GioKetThuc))
                    ModelState.AddModelError("GioKetThuc", "Vui lòng nhập giờ kết thúc.");

                bool isDuplicate = await _context.CaHocs.AnyAsync(x => x.Id != id && x.SoCa == model.SoCa);
                if (isDuplicate)
                    ModelState.AddModelError("SoCa", "Số ca đã tồn tại.");

                if (!ModelState.IsValid)
                    return View(model);

                caHoc.SoCa = model.SoCa;
                caHoc.TenCa = model.TenCa;
                caHoc.TietBatDau = model.TietBatDau;
                caHoc.GioBatDau = model.GioBatDau;
                caHoc.GioKetThuc = model.GioKetThuc;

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