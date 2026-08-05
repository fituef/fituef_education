using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DMSFITUEF.Data;
using DMSFITUEF.Models.Academic;
using Microsoft.AspNetCore.Authorization;

namespace DMSFITUEF.Controllers
{
    [Authorize]
    [Route("hoc-ky")]
    public class HocKyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HocKyController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]

        [HttpGet("xac-dinh-hoc-ky-hien-tai/{id}")]
        public async Task<IActionResult> SetActive(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Đưa tất cả học kỳ về trạng thái không hoạt động
                await _context.HocKys
                    .Where(x => x.HienTai == true)
                    .ExecuteUpdateAsync(x => x.SetProperty(p => p.HienTai, false));

                // Kích hoạt học kỳ được chọn
                var hocKy = await _context.HocKys.FindAsync(id);

                if (hocKy == null)
                {
                    TempData["Error"] = "Không tìm thấy học kỳ.";
                    return RedirectToAction(nameof(Index));
                }

                hocKy.HienTai = true;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = "Cập nhật thành công.";
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return View("~/Views/Shared/Error.cshtml");
            }

            return RedirectToAction(nameof(Index));
        }


        public IActionResult HocKyPartial()
        {
            List<HocKy> lst = new List<HocKy>();
            lst = _context.HocKys.ToList();
            return PartialView(lst);
        }
        // GET: HocKy
        [HttpGet]
        [Route("danh-sach")]
        public async Task<IActionResult> Index(string? NamHoc, string? TuKhoa, int? TrangThai, int page = 1)
        {
            const int pageSize = 10;

            var query = _context.HocKys.AsQueryable();

            if (!string.IsNullOrEmpty(NamHoc))
                query = query.Where(x => x.NamHoc == NamHoc);

            if (!string.IsNullOrEmpty(TuKhoa))
                query = query.Where(x =>
                    x.TenHocKy.Contains(TuKhoa.Trim())
                );
            if (TrangThai.HasValue)
                query = query.Where(x => x.TrangThai == TrangThai.Value);
           

            ViewBag.NamHoc = NamHoc;
            ViewBag.TuKhoa = TuKhoa;
            ViewBag.TrangThai = TrangThai;
            int totalRecord = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.NamHoc).ThenByDescending(s=>s.TenHocKy)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            ViewBag.TotalRecord = totalRecord;
            ViewBag.PageSize = pageSize;
            ViewBag.CurrentPage = page;
            return View(data);
        }


        [HttpGet("hoan-thanh-hoc-ky/{id}")]
        public async Task<IActionResult> SetFinish(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var hocKy = await _context.HocKys.FindAsync(id);

                if (hocKy == null)
                {
                    TempData["Error"] = "Không tìm thấy học kỳ.";
                    return RedirectToAction(nameof(Index));
                }
                if (hocKy.HoanThanh == false)
                    hocKy.HoanThanh = true;
                else
                    hocKy.HoanThanh = false;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = "Cập nhật thành công.";
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return View("~/Views/Shared/Error.cshtml");
            }

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hocKy = await _context.HocKys
                .FirstOrDefaultAsync(m => m.Id == id);
            if (hocKy == null)
            {
                return NotFound();
            }

            return View(hocKy);
        } 
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost("them-moi")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HocKy hocKy)
        {
            try
            {
                _context.Add(hocKy);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(hocKy);
            }

        }
        [HttpGet("cap-nhat/{id}")] 
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hocKy = await _context.HocKys.FindAsync(id);
            if (hocKy == null)
            {
                return NotFound();
            }
            return View(hocKy);
        }

        [HttpPost("cap-nhat")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HocKy model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var hocKy = await _context.HocKys.FirstOrDefaultAsync(x => x.Id == id);
            if (hocKy == null)
                return NotFound();

            bool isDuplicate = await _context.HocKys.AnyAsync(x =>
                x.Id != id &&
                x.TenHocKy == model.TenHocKy &&
                x.NamHoc == model.NamHoc);

            if (isDuplicate)
            {
                ModelState.AddModelError("", "Học kỳ đã tồn tại.");
                return View(model);
            }

            hocKy.TenHocKy = model.TenHocKy.Trim();
            hocKy.NamHoc = model.NamHoc;
            hocKy.TrangThai = model.TrangThai;
            hocKy.NgayCapNhat = DateTime.Now;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.HocKys.AnyAsync(x => x.Id == id))
                    return NotFound();

                throw; 
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Không thể lưu dữ liệu. Vui lòng thử lại.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost("xoa")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int status)
        {
            try
            {
                var hocKy = await _context.HocKys.FirstOrDefaultAsync(x => x.Id == id);
                if (hocKy == null)
                    return Json(new { success = false, message = "Không tìm thấy học kỳ." });

                hocKy.TrangThai = status;
                hocKy.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Cập nhật trạng thái thành công." });
            }
            catch (DbUpdateException)
            {
                return Json(new
                {
                    success = false,
                    message = "Không thể cập nhật trạng thái học kỳ."
                });
            }
        }
    }
}
