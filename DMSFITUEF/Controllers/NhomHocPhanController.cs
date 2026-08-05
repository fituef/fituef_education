using DMSFITUEF.Data;
using DMSFITUEF.Models.Academic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class NhomHocPhanController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NhomHocPhanController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index(
            string? TuKhoa,
            int? MaKhoa,
            int? TrangThai,
            int page = 1)
        {
            const int pageSize = 10;

            var query = _context.NhomHocPhans
                .Include(x => x.KhoaHoc)
                .Include(x => x.MonHocs)
                .AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                query = query.Where(x =>
                    x.TenNhom.Contains(TuKhoa) ||
                    (x.MoTa != null && x.MoTa.Contains(TuKhoa)));
            }

            if (MaKhoa.HasValue)
                query = query.Where(x => x.MaKhoa == MaKhoa);

            if (TrangThai.HasValue)
                query = query.Where(x => x.TrangThai == TrangThai);

            int totalRecord = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.KhoaHoc.TenKhoa).ThenBy(s=>s.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            var totalMonTheoKhoa = await _context.MonHocs
                .GroupBy(x => x.MaKhoa)
                .Select(g => new {
                    MaKhoa = g.Key,
                    Total = g.Count()
                }).ToDictionaryAsync(x => x.MaKhoa, x => x.Total);

            ViewBag.TotalMonTheoKhoa = totalMonTheoKhoa;

            ViewBag.TuKhoa = TuKhoa;
            ViewBag.MaKhoa = MaKhoa;
            ViewBag.TrangThai = TrangThai;
            ViewBag.TotalRecord = totalRecord;
            ViewBag.PageSize = pageSize;
            ViewBag.CurrentPage = page;

            ViewBag.KhoaHocList = new SelectList(
                _context.KhoaHocs.OrderByDescending(x => x.TenKhoa),
                "Id",
                "TenKhoa",
                MaKhoa);

            return View(data);
        }
        public async Task<IActionResult> GetKhoaStats(int maKhoa)
        {
            var totalMon = await _context.MonHocs
                .CountAsync(x => x.MaKhoa == maKhoa);

            var totalNhom = await _context.NhomHocPhans
                .CountAsync(x => x.MaKhoa == maKhoa);

            double avg = 0;

            if (totalNhom > 0)
                avg = Math.Round(100.0 / (totalNhom + 1), 1); // preview nhóm mới

            return Json(new
            {
                totalMon,
                totalNhom,
                avgPercent = avg
            });
        }

        // ================= CREATE =================
        public IActionResult Create()
        {
            ViewBag.KhoaHocList = new SelectList(
                _context.KhoaHocs.OrderByDescending(x => x.TenKhoa),
                "Id",
                "TenKhoa");

            return View();
        }
        [HttpGet]
        public async Task<IActionResult> CheckDuplicate(string tenNhom, int maKhoa)
        {
            if (string.IsNullOrWhiteSpace(tenNhom))
                return Json(new { ok = true });

            var exist = await _context.NhomHocPhans
                .AnyAsync(x =>
                    x.MaKhoa == maKhoa &&
                    x.TenNhom.Trim().ToLower() == tenNhom.Trim().ToLower());

            if (exist)
                return Json(new
                {
                    ok = false,
                    message = "Tên nhóm học phần đã tồn tại trong khóa này."
                });

            return Json(new { ok = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NhomHocPhan model)
        {
            try
            {
                bool exist = await _context.NhomHocPhans.AnyAsync(x =>
                    x.MaKhoa == model.MaKhoa &&
                    x.TenNhom.ToLower() == model.TenNhom.ToLower());

                if (exist)
                {
                    ModelState.AddModelError("", "Tên nhóm đã tồn tại trong khóa.");
                    ViewBag.KhoaHocList = new SelectList(_context.KhoaHocs.OrderByDescending(s=>s.TenKhoa), "Id", "TenKhoa", model.MaKhoa);
                    return View(model);
                }

                model.NgayTao = DateTime.Now;
                model.TrangThai = 1;

                _context.NhomHocPhans.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewBag.KhoaHocList = new SelectList(_context.KhoaHocs.OrderByDescending(s => s.TenKhoa), "Id", "TenKhoa", model.MaKhoa);
                ModelState.AddModelError("", "Không thể lưu dữ liệu.");
                return View(model);
            }
        }

        // ================= EDIT =================
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _context.NhomHocPhans
                .FirstOrDefaultAsync(x => x.Id == id);

            if (model == null)
                return NotFound();

            ViewBag.KhoaHocList = new SelectList(
                _context.KhoaHocs.OrderByDescending(x => x.TenKhoa),
                "Id",
                "TenKhoa",
                model.MaKhoa);

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(NhomHocPhan model)
        {
            // CHECK TRÙNG (trừ chính nó)
            bool exist = await _context.NhomHocPhans.AnyAsync(x =>
                x.Id != model.Id &&
                x.MaKhoa == model.MaKhoa &&
                x.TenNhom.Trim().ToLower() == model.TenNhom.Trim().ToLower());

            if (exist)
            {
                ModelState.AddModelError("", "Tên nhóm đã tồn tại trong khóa này.");

                ViewBag.KhoaHocList = new SelectList(
                    _context.KhoaHocs.OrderByDescending(x => x.TenKhoa),
                    "Id",
                    "TenKhoa",
                    model.MaKhoa);

                return View(model);
            }

            var entity = await _context.NhomHocPhans.FindAsync(model.Id);

            if (entity == null)
                return NotFound();

            entity.TenNhom = model.TenNhom;
            entity.MaKhoa = model.MaKhoa;
            entity.MoTa = model.MoTa;
            entity.TrangThai = model.TrangThai;
            entity.NgayCapNhat = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> CheckDuplicateEdit(string tenNhom, int maKhoa, int id)
        {
            var exist = await _context.NhomHocPhans.AnyAsync(x =>
                x.Id != id &&
                x.MaKhoa == maKhoa &&
                x.TenNhom.ToLower() == tenNhom.ToLower());

            if (exist)
                return Json(new { ok = false, message = "Tên nhóm đã tồn tại." });

            return Json(new { ok = true });
        }

        // ================= SOFT DELETE =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int status)
        {
            var nhom = await _context.NhomHocPhans.FirstOrDefaultAsync(x => x.Id == id);
            if (nhom == null)
                return Json(new { success = false, message = "Không tìm thấy." });

            nhom.TrangThai = status;
            nhom.NgayCapNhat = DateTime.Now;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = status == 0 ? "Đã tạm ngưng nhóm." : "Đã kích hoạt lại nhóm."
            });
        }
    }
}

