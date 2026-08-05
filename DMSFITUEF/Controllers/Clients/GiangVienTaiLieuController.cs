using DMSFITUEF.Data;
using DMSFITUEF.Models;
using DMSFITUEF.Models.Academic;
using DMSFITUEF.Models.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PdfiumViewer;
using System.Drawing.Imaging;

namespace DMSFITUEF.Controllers.Clients
{
    [Authorize]
    [Route("giang-vien/tai-lieu-hoc-tap")]
    public class GiangVienTaiLieuController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public GiangVienTaiLieuController(ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        private IActionResult Loi()
        {
            TempData["ErrorMessage"] = "Hãy thử lại sau hoặc liên hệ với Admin";
            TempData["NotAvalibale"] = "THÔNG BÁO";
            return RedirectToAction("ThongBaoLoi", "Home");
        }

        private async Task<GiangVien?> GetGiangVienDangNhap()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return null;

            // Nếu UserName đang là MaGV
            var maGV = user.UserName;

            if (string.IsNullOrWhiteSpace(maGV))
                return null;

            return await _context.GiangViens
                .FirstOrDefaultAsync(x => x.MaGV == maGV);
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(string? MaMon, int? MaLoaiTaiLieu, string? TuKhoa)
        {
            try
            {
                var giangVien = await GetGiangVienDangNhap();

                if (giangVien == null)
                {
                    TempData["Error"] = "Tài khoản chưa được liên kết với giảng viên.";
                    return View(new List<TaiLieuMonHoc>());
                }

                var hocKyHienTai = await _context.HocKys
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.HienTai == true);

                if (hocKyHienTai == null)
                {
                    TempData["Error"] = "Chưa thiết lập học kỳ hiện tại.";
                    return View(new List<TaiLieuMonHoc>());
                }

                var maMonHocDuocPhanCong = await _context.LopHocPhans
                    .AsNoTracking()
                    .Where(x =>
                        x.MaHocKy == hocKyHienTai.Id &&
                        x.PhanCongGiangViens.Any(pc => pc.GiangVienId == giangVien.MaGV))
                    .Select(x => x.MaMH)
                    .Where(x => x != null)
                    .Distinct()
                    .ToListAsync();

                var monHocList = await _context.MonHocs
                    .AsNoTracking()
                    .Where(x => maMonHocDuocPhanCong.Contains(x.MaMon))
                    .OrderBy(x => x.TenMon)
                    .ToListAsync();

                ViewBag.MonHocList = new SelectList(monHocList, "MaMon", "TenMon", MaMon);

                ViewBag.LoaiTaiLieuList = new SelectList(
                    await _context.LoaiTaiLieus
                        .AsNoTracking()
                        .OrderBy(x => x.TenLoai)
                        .ToListAsync(),
                    "Id",
                    "TenLoai",
                    MaLoaiTaiLieu
                );

                var queryTaiLieu = _context.TaiLieuMonHocs
                    .AsNoTracking()
                    .Include(x => x.MonHoc)
                    .Include(x => x.LoaiTaiLieu)
                    .Where(x => maMonHocDuocPhanCong.Contains(x.MaMon));

                if (!string.IsNullOrWhiteSpace(MaMon))
                {
                    queryTaiLieu = queryTaiLieu.Where(x => x.MaMon == MaMon);
                }

                if (MaLoaiTaiLieu.HasValue)
                {
                    queryTaiLieu = queryTaiLieu.Where(x => x.MaLoaiTaiLieu == MaLoaiTaiLieu.Value);
                }

                if (!string.IsNullOrWhiteSpace(TuKhoa))
                {
                    queryTaiLieu = queryTaiLieu.Where(x =>
                        x.TenTaiLieu.Contains(TuKhoa) ||
                        (x.MoTa != null && x.MoTa.Contains(TuKhoa)) ||
                        x.MonHoc.TenMon.Contains(TuKhoa));
                }

                var taiLieuMonHoc = await queryTaiLieu
                    .OrderBy(x => x.MonHoc.TenMon)
                    .ThenBy(x => x.LoaiTaiLieu.TenLoai)
                    .ThenBy(x => x.TenTaiLieu)
                    .ToListAsync();

                ViewBag.HocKyHienTai = hocKyHienTai.TenHocKy +" - " + hocKyHienTai.NamHoc;
                ViewBag.MaMon = MaMon;
                ViewBag.MaLoaiTaiLieu = MaLoaiTaiLieu;
                ViewBag.TuKhoa = TuKhoa;

                return View(taiLieuMonHoc);
            }
            catch
            {
                TempData["Error"] = "Hãy truy cập lại sau.";
                return View(new List<TaiLieuMonHoc>());
            }
        }
        [HttpGet]
        [Route("file/{id}")]
        public async Task<IActionResult> XemFileTaiLieu(int id)
        {
            var taiLieu = await _context.TaiLieuMonHocs
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (taiLieu == null || string.IsNullOrWhiteSpace(taiLieu.DuongDan))
                return NotFound();

            var filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                taiLieu.DuongDan.TrimStart('/')
            );

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var ext = Path.GetExtension(filePath).ToLower();

            if (ext != ".pdf")
                return BadRequest("Chỉ hỗ trợ xem file PDF.");

            Response.Headers["Content-Disposition"] = "inline";

            return PhysicalFile(filePath, "application/pdf");
        }
        [HttpGet("xem-modal/{id}")]
        public async Task<IActionResult> XemTaiLieuModal(int id)
        {
            try
            {
                var giangVien = await GetGiangVienDangNhap();

                if (giangVien == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Tài khoản chưa được liên kết với giảng viên."
                    });
                }

                var hocKyHienTai = await _context.HocKys
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.HienTai == true);

                if (hocKyHienTai == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Chưa thiết lập học kỳ hiện tại."
                    });
                }

                var taiLieu = await _context.TaiLieuMonHocs
                    .Include(x => x.MonHoc)
                    .Include(x => x.LoaiTaiLieu)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (taiLieu == null || string.IsNullOrWhiteSpace(taiLieu.DuongDan))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy tài liệu."
                    });
                }

                bool duocPhanCong = await _context.LopHocPhans
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.MaHocKy == hocKyHienTai.Id &&
                        x.MaMH == taiLieu.MaMon &&
                        x.PhanCongGiangViens.Any(pc => pc.GiangVienId == giangVien.MaGV));

                if (!duocPhanCong)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Bạn không có quyền xem tài liệu này."
                    });
                }

                var filePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    taiLieu.DuongDan.TrimStart('/')
                );

                if (!System.IO.File.Exists(filePath))
                {
                    return Json(new
                    {
                        success = false,
                        message = "File tài liệu không tồn tại."
                    });
                }

                if (Path.GetExtension(filePath).ToLower() != ".pdf")
                {
                    return Json(new
                    {
                        success = false,
                        message = "Chỉ hỗ trợ xem file PDF."
                    });
                }

                taiLieu.SoLuotXem += 1;
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    id = taiLieu.Id,
                    tenTaiLieu = taiLieu.TenTaiLieu,
                    tenMon = taiLieu.MonHoc?.TenMon,
                    loaiTaiLieu = taiLieu.LoaiTaiLieu?.TenLoai,
                    moTa = taiLieu.MoTa,
                    soLuotXem = taiLieu.SoLuotXem
                });
            }
            catch
            {
                return Json(new
                {
                    success = false,
                    message = "Hãy truy cập lại sau."
                });
            }
        }
        [HttpGet("pdf-page/{id}/{page}")]
        public async Task<IActionResult> XemTrangPdf(int id, int page)
        {
            try
            {
                var giangVien = await GetGiangVienDangNhap();

                if (giangVien == null)
                    return NotFound();

                var hocKyHienTai = await _context.HocKys
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.HienTai == true);

                if (hocKyHienTai == null)
                    return NotFound();

                var taiLieu = await _context.TaiLieuMonHocs
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (taiLieu == null || string.IsNullOrWhiteSpace(taiLieu.DuongDan))
                    return NotFound();

                bool duocPhanCong = await _context.LopHocPhans
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.MaHocKy == hocKyHienTai.Id &&
                        x.MaMH == taiLieu.MaMon &&
                        x.PhanCongGiangViens.Any(pc => pc.GiangVienId == giangVien.MaGV));

                if (!duocPhanCong)
                    return NotFound();

                var filePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    taiLieu.DuongDan.TrimStart('/')
                );

                if (!System.IO.File.Exists(filePath))
                    return NotFound();

                if (Path.GetExtension(filePath).ToLower() != ".pdf")
                    return NotFound();

                using (var document = PdfDocument.Load(filePath))
                {
                    if (page < 1 || page > document.PageCount)
                        return NotFound();

                    using (var image = document.Render(
                        page - 1,
                        1200,
                        1600,
                        96,
                        96,
                        PdfRenderFlags.Annotations))
                    {
                        using (var ms = new MemoryStream())
                        {
                            image.Save(ms, ImageFormat.Png);
                            return File(ms.ToArray(), "image/png");
                        }
                    }
                }
            }
            catch
            {
                return NotFound();
            }
        }

    }
}
