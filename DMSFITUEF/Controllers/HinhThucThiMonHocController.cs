using DMSFITUEF.Data;
using DMSFITUEF.Models.exam;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class HinhThucThiMonHocController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HinhThucThiMonHocController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetMonByKhoa(int idKhoaHoc)
        {
            var data = await _context.MonHocs
                .Where(x => x.MaKhoa == idKhoaHoc)
                .Select(x => new
                {
                    x.MaMon,
                    x.TenMon
                })
                .OrderBy(x => x.TenMon)
                .ToListAsync();

            return Json(data);
        }
        // ================= INDEX =================
        public async Task<IActionResult> Index(string? TuKhoa, int? TrangThai, int? MaHinhThucThi, string? MaMon, int? IdKhoaHoc, int page = 1)
        {
            const int pageSize = 10;

            var query = _context.HinhThucThiMonHocs
                .Include(x => x.MonHoc)
                    .ThenInclude(m => m.KhoaHoc)   // cần để lọc theo khóa học
                .Include(x => x.HinhThucThi)
                .AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                query = query.Where(x =>
                    x.MonHoc.TenMon.Contains(TuKhoa) ||
                    x.TenHinhThuc.Contains(TuKhoa));
            }

            if (TrangThai.HasValue)
                query = query.Where(x => x.TrangThai == TrangThai);
            
            if (MaHinhThucThi.HasValue)
                query = query.Where(x => x.MaHinhThucThi == MaHinhThucThi);

            // ===== LỌC THEO MÔN =====
            if (!string.IsNullOrEmpty(MaMon))
                query = query.Where(x => x.MaMon == MaMon);

            // ===== LỌC THEO KHÓA HỌC =====
            if (IdKhoaHoc.HasValue)
                query = query.Where(x => x.MonHoc.MaKhoa == IdKhoaHoc);

            int totalRecord = await query.CountAsync();

            var data = await query
                .OrderBy(x => x.MaMon)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // ===== ViewBag =====
            ViewBag.TuKhoa = TuKhoa;
            ViewBag.TrangThai = TrangThai;
            ViewBag.MaMon = MaMon;
            ViewBag.IdKhoaHoc = IdKhoaHoc;
            ViewBag.MaHinhThucThi = MaHinhThucThi;

            ViewBag.HinhThucList = new SelectList(
                _context.HinhThucThis.OrderBy(x => x.TenHinhThuc),
                "Id",
                "TenHinhThuc",
                MaHinhThucThi);

            // Dropdown Khóa học
            ViewBag.KhoaHocList = new SelectList(
                _context.KhoaHocs.OrderBy(x => x.TenKhoa),
                "Id",
                "TenKhoa",
                IdKhoaHoc);

            // Dropdown Môn học (nếu đã chọn khóa thì chỉ load môn của khóa)
            var monQuery = _context.MonHocs.AsQueryable();
            if (IdKhoaHoc.HasValue)
                monQuery = monQuery.Where(m => m.MaKhoa == IdKhoaHoc);

            ViewBag.MonHocList = new SelectList(
                monQuery.OrderBy(x => x.TenMon),
                "MaMon",
                "TenMon",
                MaMon);

            ViewBag.TotalRecord = totalRecord;
            ViewBag.PageSize = pageSize;
            ViewBag.CurrentPage = page;

            return View(data);
        }

        public async Task<IActionResult> GetConfigByMon(string maMon)
        {
            var data = await _context.HinhThucThiMonHocs
                .Where(x => x.MaMon == maMon)
                .ToListAsync();

            ViewBag.HinhThucList = new SelectList(_context.HinhThucThis,
                "Id", "TenHinhThuc");

            return PartialView("_ConfigTable", data);
        }
        [HttpPost]
        public async Task<IActionResult> SaveConfig([FromBody] List<HinhThucThiMonHoc> model)
        {
            foreach (var item in model)
            {
                var db = await _context.HinhThucThiMonHocs.FindAsync(item.Id);

                db.MaHinhThucThi = item.MaHinhThucThi;
                db.TrongSo = item.TrongSo;
                db.NgayCapNhat = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        // ================= CREATE =================
        public IActionResult Create()
        {
            ViewBag.KhoaHocList = new SelectList(_context.KhoaHocs.OrderByDescending(x => x.TenKhoa), "Id", "TenKhoa");

            ViewBag.HinhThucList = new SelectList(_context.HinhThucThis, "Id", "TenHinhThuc");

            return View();
        }
        [HttpGet]
        public async Task<IActionResult> GetMonByKhoaForCreate(int idKhoaHoc)
        {
            var mons = await _context.MonHocs
                .Where(m => m.MaKhoa == idKhoaHoc)
                .Select(m => new { m.MaMon, m.TenMon })
                .ToListAsync();

            var sums = await _context.HinhThucThiMonHocs
                .GroupBy(x => x.MaMon)
                .Select(g => new
                {
                    MaMon = g.Key,
                    SumTrongSo = g.Sum(x => x.TrongSo)
                })
                .ToDictionaryAsync(x => x.MaMon, x => x.SumTrongSo);

            var result = mons
                .Where(m => !sums.ContainsKey(m.MaMon) || sums[m.MaMon] < 100)
                .Select(m => new
                {
                    maMon = m.MaMon,
                    tenMon = m.TenMon +
                             (sums.ContainsKey(m.MaMon)
                                ? $" (Đã {sums[m.MaMon]}%)"
                                : " (0%)")
                });

            return Json(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HinhThucThiMonHoc model)
        {
            try
            {
                // Kiểm tra môn
                if (string.IsNullOrEmpty(model.MaMon))
                {
                    ModelState.AddModelError("", "Vui lòng chọn môn học.");
                }

                // Check trùng loại đánh giá
                bool exists = await _context.HinhThucThiMonHocs.AnyAsync(x =>
                    x.MaMon == model.MaMon &&
                    x.TenHinhThuc == model.TenHinhThuc);

                if (exists)
                {
                    ModelState.AddModelError("", "Loại đánh giá này đã tồn tại.");
                }

                // Check tổng trọng số <= 100
                int currentSum = await _context.HinhThucThiMonHocs
                    .Where(x => x.MaMon == model.MaMon)
                    .SumAsync(x => (int?)x.TrongSo) ?? 0;

                if (currentSum + model.TrongSo > 100)
                {
                    ModelState.AddModelError("", $"Tổng trọng số vượt 100% (hiện tại {currentSum}%).");
                    ViewBag.KhoaHocList = new SelectList(_context.KhoaHocs, "Id", "TenKhoa");
                    ViewBag.HinhThucList = new SelectList(_context.HinhThucThis, "Id", "TenHinhThuc");
                    return View(model);
                }

                model.NgayTao = DateTime.Now;
                model.TrangThai = 1;

                _context.HinhThucThiMonHocs.Add(model);
                await _context.SaveChangesAsync();

                TempData["msg"] = "Đã thêm cấu hình.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewBag.KhoaHocList = new SelectList(_context.KhoaHocs, "Id", "TenKhoa");
                ViewBag.HinhThucList = new SelectList(_context.HinhThucThis, "Id", "TenHinhThuc");

                ModelState.AddModelError("", "Có lỗi xảy ra.");
                return View(model);
            }
        }


        // ================= EDIT =================
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _context.HinhThucThiMonHocs
                .Include(x => x.MonHoc)
                    .ThenInclude(m => m.KhoaHoc)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (model == null) return NotFound();

            ViewBag.KhoaHocList = new SelectList(
                _context.KhoaHocs.Where(x => x.TrangThai == 1),
                "Id",
                "TenKhoa",
                model.MonHoc.MaKhoa);

            ViewBag.MonHocList = new SelectList(
                _context.MonHocs.Where(x => x.MaKhoa == model.MonHoc.MaKhoa),
                "MaMon",
                "TenMon",
                model.MaMon);

            ViewBag.HinhThucList = new SelectList(
                _context.HinhThucThis,
                "Id",
                "TenHinhThuc",
                model.MaHinhThucThi);

            return View(model);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(HinhThucThiMonHoc model)
        {
            try
            {
                var db = await _context.HinhThucThiMonHocs
                    .FirstOrDefaultAsync(x => x.Id == model.Id);

                if (db == null)
                    return NotFound();

                // Check trùng loại đánh giá
                bool exists = await _context.HinhThucThiMonHocs.AnyAsync(x =>
                    x.MaMon == db.MaMon &&
                    x.TenHinhThuc == model.TenHinhThuc &&
                    x.Id != db.Id);

                if (exists)
                {
                    ModelState.AddModelError("", "Loại đánh giá đã tồn tại.");
                }

                // Check tổng trọng số <=100
                int tongKhac = await _context.HinhThucThiMonHocs
                    .Where(x => x.MaMon == db.MaMon && x.Id != db.Id)
                    .SumAsync(x => (int?)x.TrongSo) ?? 0;

                if (tongKhac + model.TrongSo > 100)
                {
                    ModelState.AddModelError("", $"Tổng trọng số vượt 100% (hiện tại {tongKhac}%).");
                }

                //if (!ModelState.IsValid)
                //{
                //    ViewBag.HinhThucList = new SelectList(_context.HinhThucThis, "Id", "TenHinhThuc", model.MaHinhThucThi);
                //    return View(model);
                //}

                db.TenHinhThuc = model.TenHinhThuc;
                db.MaHinhThucThi = model.MaHinhThucThi;
                db.TrongSo = model.TrongSo;
                db.TrangThai = model.TrangThai;
                db.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewBag.HinhThucList = new SelectList(_context.HinhThucThis, "Id", "TenHinhThuc", model.MaHinhThucThi);
                ModelState.AddModelError("", "Có lỗi xảy ra.");
                return View(model);
            }
        }
    }
}
