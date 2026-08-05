using DMSFITUEF.Data;
using DMSFITUEF.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers.MoiGiangs
{
    [Route("quan-tri/phu-trach-moi-giang")]
    public class QuanTriPhuTrachMoiGiangController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QuanTriPhuTrachMoiGiangController(ApplicationDbContext context)
        {
            _context = context;
        }

        private IActionResult Loi()
        {
            return View("~/Views/Shared/ErrorCustom.cshtml");
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(int? dotMoiGiangId, string maNganh, string keyword, int page = 1)
        {
            try
            {
                int pageSize = 5;

                var query = _context.PhuTrachMoiGiangs
                    .Include(x => x.DotMoiGiang)
                    .Include(x => x.Nganh)
                    .Include(x => x.GiangVienPhuTrach)
                    .AsQueryable();

                if (dotMoiGiangId.HasValue)
                    query = query.Where(x => x.DotMoiGiangId == dotMoiGiangId.Value);

                if (!string.IsNullOrWhiteSpace(maNganh))
                    query = query.Where(x => x.MaNganh == maNganh);

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    keyword = keyword.Trim();

                    query = query.Where(x =>
                        x.MaGVPhuTrach.Contains(keyword) ||
                        x.GiangVienPhuTrach.HoTen.Contains(keyword) ||
                        x.Nganh.TenNganh.Contains(keyword) ||
                        x.DotMoiGiang.TenDot.Contains(keyword)
                    );
                }

                int totalItems = await query.CountAsync();
                int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

                if (page < 1) page = 1;
                if (totalPages > 0 && page > totalPages) page = totalPages;

                var data = await query
                    .OrderByDescending(x => x.NgayTao)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                await LoadDropdown(dotMoiGiangId, maNganh);

                ViewBag.DotMoiGiangId = dotMoiGiangId;
                ViewBag.MaNganh = maNganh;
                ViewBag.Keyword = keyword;
                ViewBag.Page = page;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalItems = totalItems;
                ViewBag.TotalPages = totalPages;

                return View(data);
            }
            catch
            {
                return Loi();
            }
        }

        [HttpGet("them-moi")]
        public async Task<IActionResult> Create()
        {
            try
            {
                await LoadFormDropdown();
                return View(new PhuTrachMoiGiang());
            }
            catch
            {
                return Loi();
            }
        }

        [HttpPost("them-moi")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PhuTrachMoiGiang model)
        {
            try
            {
                var existed = await _context.PhuTrachMoiGiangs.AnyAsync(x =>
                    x.DotMoiGiangId == model.DotMoiGiangId &&
                    x.MaNganh == model.MaNganh &&
                    x.IsActive);

                if (existed)
                    ModelState.AddModelError("", "Ngành này đã có người phụ trách trong đợt mời giảng.");

                var giangVienHopLe = await _context.GiangVienNganhs.AnyAsync(x =>
                    x.MaGV == model.MaGVPhuTrach &&
                    x.MaNganh == model.MaNganh &&
                    x.IsAct);

                if (!giangVienHopLe)
                    ModelState.AddModelError("MaGVPhuTrach", "Giảng viên phụ trách phải thuộc ngành được chọn.");

                if (!ModelState.IsValid)
                {
                    await LoadFormDropdown(model.DotMoiGiangId, model.MaNganh, model.MaGVPhuTrach);
                    return View(model);
                }

                model.IsActive = true;
                model.NgayTao = DateTime.Now;

                _context.PhuTrachMoiGiangs.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Thêm người phụ trách mời giảng thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return Loi();
            }
        }

        [HttpGet("cap-nhat/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var data = await _context.PhuTrachMoiGiangs.FindAsync(id);

                if (data == null)
                    return Loi();

                await LoadFormDropdown(data.DotMoiGiangId, data.MaNganh, data.MaGVPhuTrach);

                return View(data);
            }
            catch
            {
                return Loi();
            }
        }

        [HttpPost("cap-nhat/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PhuTrachMoiGiang model)
        {
            try
            {
                var data = await _context.PhuTrachMoiGiangs.FindAsync(id);

                if (data == null)
                    return Loi();

                var existed = await _context.PhuTrachMoiGiangs.AnyAsync(x =>
                    x.Id != id &&
                    x.DotMoiGiangId == model.DotMoiGiangId &&
                    x.MaNganh == model.MaNganh &&
                    x.IsActive);

                if (existed)
                    ModelState.AddModelError("", "Ngành này đã có người phụ trách trong đợt mời giảng.");

                var giangVienHopLe = await _context.GiangVienNganhs.AnyAsync(x =>
                    x.MaGV == model.MaGVPhuTrach &&
                    x.MaNganh == model.MaNganh &&
                    x.IsAct);

                if (!giangVienHopLe)
                    ModelState.AddModelError("MaGVPhuTrach", "Giảng viên phụ trách phải thuộc ngành được chọn.");

                if (!ModelState.IsValid)
                {
                    await LoadFormDropdown(model.DotMoiGiangId, model.MaNganh, model.MaGVPhuTrach);
                    return View(model);
                }

                data.DotMoiGiangId = model.DotMoiGiangId;
                data.MaNganh = model.MaNganh;
                data.MaGVPhuTrach = model.MaGVPhuTrach;
                data.IsActive = model.IsActive;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Cập nhật người phụ trách thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return Loi();
            }
        }

        [HttpPost("xoa/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var data = await _context.PhuTrachMoiGiangs.FindAsync(id);

                if (data == null)
                    return Loi();

                data.IsActive = false;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Đã ngưng phân công người phụ trách.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return Loi();
            }
        }

        private async Task LoadDropdown(int? dotMoiGiangId = null, string maNganh = null)
        {
            ViewBag.DotMoiGiangList = await _context.DotMoiGiangs
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            ViewBag.NganhList = await _context.Nganhs
                .Where(x => x.TrangThai == 1)
                .OrderBy(x => x.TenNganh)
                .ToListAsync();
        }

        private async Task LoadFormDropdown(int? dotMoiGiangId = null, string maNganh = null, string maGV = null)
        {
            ViewBag.DotMoiGiangId = new SelectList(
                await _context.DotMoiGiangs
                    .Where(x => x.IsActive)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync(),
                "Id",
                "TenDot",
                dotMoiGiangId
            );

            ViewBag.MaNganh = new SelectList(
                await _context.Nganhs
                    .Where(x => x.TrangThai == 1)
                    .OrderBy(x => x.TenNganh)
                    .ToListAsync(),
                "MaNganh",
                "TenNganh",
                maNganh
            );




            ViewBag.MaGVPhuTrach = new SelectList(
                await _context.GiangViens
                    .Where(x => x.TrangThai == 1)
                    .OrderBy(x => x.HoTen)
                    .ToListAsync(),
                "MaGV",
                "HoTen",
                maGV
            );
        }
    }
}
