using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DMSFITUEF.Data;
using DMSFITUEF.Models.Academic;
namespace DMSFITUEF.Controllers
{
    public class NganhController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NganhController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? TuKhoa, int? TrangThai, int page = 1)
        {
            const int pageSize = 10;

            var query = _context.Nganhs.Include(x=>x.KhoaHocs).AsQueryable();

            if (!string.IsNullOrWhiteSpace(TuKhoa))
            {
                TuKhoa = TuKhoa.Trim();
                query = query.Where(x =>
                    x.MaNganh.Contains(TuKhoa) ||
                    x.TenNganh.Contains(TuKhoa) ||
                    (x.MoTa != null && x.MoTa.Contains(TuKhoa))
                );
            }

            if (TrangThai.HasValue)
                query = query.Where(x => x.TrangThai == TrangThai.Value);

            int totalRecord = await query.CountAsync();
            int totalPage = (int)Math.Ceiling(totalRecord / (double)pageSize);
             
            if (page < 1) page = 1;
            if (totalPage > 0 && page > totalPage) page = totalPage;

            var data = await query
                .OrderBy(x => x.TenNganh)               // ✅ luôn OrderBy trước Skip/Take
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


        // GET: Nganh/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Nganh/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Nganh model)
        {
            try
            {
                bool isExist = await _context.Nganhs.AnyAsync(x => x.MaNganh == model.MaNganh);
                if (isExist)
                {
                    ModelState.AddModelError("", "Mã ngành đã tồn tại.");
                    return View(model);
                }

                model.MaNganh = model.MaNganh.Trim();
                model.TenNganh = model.TenNganh.Trim();
                model.NgayTao = DateTime.Now;
                model.TrangThai = 1;

                try
                {
                    _context.Nganhs.Add(model);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    ModelState.AddModelError("", "Không thể lưu dữ liệu.");
                    return View(model);
                }
            }
            catch
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng thử lại sau!!!");
                return View(model);
            }
            
        }

        // GET: Nganh/Edit/7480201
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var nganh = await _context.Nganhs.FindAsync(id);
            if (nganh == null)
                return NotFound();

            return View(nganh);
        }

        // POST: Nganh/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string MaNganh, Nganh model)
        {
            if (MaNganh != model.MaNganh)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var nganh = await _context.Nganhs.FirstOrDefaultAsync(x => x.MaNganh == MaNganh);
            if (nganh == null)
                return NotFound();

            nganh.TenNganh = model.TenNganh.Trim();
            nganh.MoTa = model.MoTa;
            nganh.TrangThai = model.TrangThai;
            nganh.NgayCapNhat = DateTime.Now;

            try
            {
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Không thể cập nhật dữ liệu.");
                return View(model);
            }
        }

        // AJAX: Soft Delete / Restore
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id, int status)
        {
            try
            {
                var nganh = await _context.Nganhs.FirstOrDefaultAsync(x => x.MaNganh == id);
                if (nganh == null)
                    return Json(new { success = false, message = "Không tìm thấy ngành." });

                nganh.TrangThai = status;
                nganh.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Cập nhật trạng thái thành công." });
            }
            catch
            {
                return Json(new { success = false, message = "Không thể cập nhật trạng thái." });
            }
        }
    }

}
