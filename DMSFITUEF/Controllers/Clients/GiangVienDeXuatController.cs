using DMSFITUEF.Models;
using DMSFITUEF.Models.Profile;
using global::DMSFITUEF.Data;
using global::DMSFITUEF.Models.GiangVienClient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace DMSFITUEF.Controllers
{
    [Authorize(Roles = "FACULTY_LECTURER,FACULTY_ADJUNCT_LECTURER")]
    [Route("giang-vien/de-xuat")]
    public class GiangVienDeXuatController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public GiangVienDeXuatController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        private async Task<GiangVien?> GetGiangVienDangNhap()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return null;
            var maGV = user.UserName;
            if (string.IsNullOrWhiteSpace(maGV))
                return null;
            return await _context.GiangViens
                .FirstOrDefaultAsync(x => x.MaGV == maGV);
        }

        private IActionResult Loi()
        {
            TempData["ErrorMessage"] = "Hãy thử lại sau hoặc liên hệ với Admin!";
            TempData["NotAvalibale"] = "THÔNG BÁO";
            return RedirectToAction("ThongBaoLoi", "Home");
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(int? hocKyId, int? danhMucId, string keyword, int page = 1)
        {
            try
            {
                var giangVien = await GetGiangVienDangNhap();

                if (string.IsNullOrEmpty(giangVien?.MaGV))
                    return Loi();

                int pageSize = 5;

                var query = _context.DeXuatGiangViens
                            .Include(x => x.HocKy)
                            .Include(x => x.DotMoiGiang)
                            .Include(x => x.Nganh)
                            .Include(x => x.DanhMucDeXuat)
                            .Include(x => x.GiangVienPhuTrachXuLy)
                            .Where(x => x.MaGV == giangVien.MaGV)
                            .AsQueryable();

                if (hocKyId.HasValue)
                    query = query.Where(x => x.HocKyId == hocKyId.Value);

                if (danhMucId.HasValue)
                    query = query.Where(x => x.DanhMucDeXuatId == danhMucId.Value);

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    keyword = keyword.Trim();

                    query = query.Where(x =>
                             (x.TieuDe != null && x.TieuDe.Contains(keyword)) ||
                             (x.NoiDung != null && x.NoiDung.Contains(keyword)) ||
                             (x.PhanHoi != null && x.PhanHoi.Contains(keyword)) ||
                             (x.DanhMucDeXuat != null && x.DanhMucDeXuat.TenDanhMuc.Contains(keyword))
                         );
                }

                int totalItems = await query.CountAsync();
                int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

                if (page < 1)
                    page = 1;

                if (totalPages > 0 && page > totalPages)
                    page = totalPages;
                int skip = totalItems == 0 ? 0 : (page - 1) * pageSize;

                var data = await query
                     .OrderByDescending(x => x.NgayGui)
                     .Skip(skip)
                     .Take(pageSize)
                     .ToListAsync();

                ViewBag.HocKyList = await _context.HocKys
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                ViewBag.DanhMucList = await _context.DanhMucDeXuats
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.TenDanhMuc)
                    .ToListAsync();

                ViewBag.HocKyId = hocKyId;
                ViewBag.DanhMucId = danhMucId;
                ViewBag.Keyword = keyword;

                ViewBag.Page = page;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalItems = totalItems;
                ViewBag.TotalPages = totalPages;

                return View(data);
            }
            catch(Exception ex)
            {
                return Loi();
            }
        }
        [HttpGet("them-moi")]
        public async Task<IActionResult> Create()
        {
            try
            {
                var giangVien = await GetGiangVienDangNhap();

                if (string.IsNullOrEmpty(giangVien?.MaGV))
                    return Loi();

                await LoadDropdown(null, null, giangVien.MaGV);

                return View(new DeXuatGiangVien());
            }
            catch
            {
                return Loi();
            }
        }

        [HttpPost("them-moi")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DeXuatGiangVien model)
        {
            try
            {
                var giangVien = await GetGiangVienDangNhap();

                if (string.IsNullOrEmpty(giangVien?.MaGV))
                    return Loi();

                var hocKyHienTai = await _context.HocKys
                    .FirstOrDefaultAsync(x => x.Id == model.HocKyId && x.HienTai == true);

                if (hocKyHienTai == null)
                    ModelState.AddModelError("HocKyId", "Chỉ được tạo đề xuất trong học kỳ hiện tại.");

                var coQuyenNganh = await _context.GiangVienNganhs
                    .AnyAsync(x =>
                        x.MaGV == giangVien.MaGV &&
                        x.MaNganh == model.MaNganh &&
                        x.IsAct);

                if (!coQuyenNganh)
                    ModelState.AddModelError("MaNganh", "Ngành đề xuất không hợp lệ.");

                var danhMuc = await _context.DanhMucDeXuats
                    .FirstOrDefaultAsync(x => x.Id == model.DanhMucDeXuatId && x.IsActive);

                if (danhMuc == null)
                    ModelState.AddModelError("DanhMucDeXuatId", "Danh mục đề xuất không hợp lệ.");

                var dotMoiGiang = await _context.DotMoiGiangs
                    .FirstOrDefaultAsync(x =>
                        x.MaHocKy == model.HocKyId &&
                        x.TrangThai == 1 &&
                        x.IsActive);

                if (dotMoiGiang == null)
                    ModelState.AddModelError("", "Không tìm thấy đợt mời giảng đang hoạt động trong học kỳ hiện tại.");

                var phuTrach = await _context.PhuTrachMoiGiangs
                    .FirstOrDefaultAsync(x =>
                        x.DotMoiGiangId == dotMoiGiang.Id &&
                        x.MaNganh == model.MaNganh &&
                        x.IsActive);

                model.MaGV = giangVien.MaGV;
                model.DotMoiGiangId = dotMoiGiang.Id;
                model.NgayGui = DateTime.Now;
                model.TrangThai = 1;

                model.PhanHoi = "";
                model.NguoiPhanHoi = "";
                model.NgayPhanHoi = null;

                if (phuTrach != null)
                {
                    model.CapXuLy = 1;
                    model.MaGVPhuTrachXuLy = phuTrach.MaGVPhuTrach;
                    model.LyDoChuyenAdmin = "";
                    model.NgayChuyenAdmin = null;
                }
                else
                {
                    model.CapXuLy = 2;
                    model.MaGVPhuTrachXuLy = null;
                    model.LyDoChuyenAdmin = "Chưa có người phụ trách mời giảng cho ngành trong đợt này.";
                    model.NgayChuyenAdmin = DateTime.Now;
                }

                _context.DeXuatGiangViens.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Gửi đề xuất thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return Loi();
            }
        }

        [HttpGet("chi-tiet/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var giangVien = await GetGiangVienDangNhap();

                if (string.IsNullOrEmpty(giangVien?.MaGV))
                    return Loi();

                var data = await _context.DeXuatGiangViens
                    .Include(x => x.HocKy)
                    .Include(x => x.DotMoiGiang)
                    .Include(x => x.Nganh)
                    .Include(x => x.DanhMucDeXuat)
                    .Include(x => x.GiangVienPhuTrachXuLy)
                    .FirstOrDefaultAsync(x => x.Id == id && x.MaGV == giangVien.MaGV);

                if (data == null)
                    return Loi();

                return View(data);
            }
            catch
            {
                return Loi();
            }
        }

        private async Task LoadDropdown(
   int? hocKyId = null,
   int? danhMucId = null,
   string maGV = null,
   string maNganh = null)
        {
            ViewBag.HocKyId = new SelectList(
                await _context.HocKys
                    .Where(x => x.HienTai == true)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync(),
                "Id",
                "TenHocKy",
                hocKyId
            );

            ViewBag.DanhMucDeXuatId = new SelectList(
                await _context.DanhMucDeXuats
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.TenDanhMuc)
                    .ToListAsync(),
                "Id",
                "TenDanhMuc",
                danhMucId
            );

            ViewBag.MaNganh = new SelectList(
                await _context.GiangVienNganhs
                    .Include(x => x.Nganh)
                    .Where(x => x.MaGV == maGV && x.IsAct)
                    .Select(x => x.Nganh)
                    .Distinct()
                    .OrderBy(x => x.TenNganh)
                    .ToListAsync(),
                "MaNganh",
                "TenNganh",
                maNganh
            );
        }
        [HttpGet("cap-nhat/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var giangVien = await GetGiangVienDangNhap();

                if (string.IsNullOrEmpty(giangVien?.MaGV))
                    return Loi();

                var data = await _context.DeXuatGiangViens
                    .Include(x => x.HocKy)
                    .Include(x => x.DotMoiGiang)
                    .Include(x => x.Nganh)
                    .Include(x => x.DanhMucDeXuat)
                    .Include(x => x.GiangVienPhuTrachXuLy)
                    .FirstOrDefaultAsync(x => x.Id == id && x.MaGV == giangVien.MaGV);

                if (data == null)
                    return Loi();

                if (data.TrangThai != 1)
                {
                    TempData["Error"] = "Chỉ được cập nhật đề xuất đang chờ phản hồi.";
                    return RedirectToAction(nameof(Index));
                }

                if (!string.IsNullOrWhiteSpace(data.PhanHoi))
                {
                    TempData["Error"] = "Đề xuất đã có phản hồi, không thể cập nhật.";
                    return RedirectToAction(nameof(Index));
                }

                if (data.HocKy == null || data.HocKy.HienTai != true)
                {
                    TempData["Error"] = "Chỉ được cập nhật đề xuất thuộc học kỳ hiện tại.";
                    return RedirectToAction(nameof(Index));
                }

                await LoadDropdown(
                    data.HocKyId,
                    data.DanhMucDeXuatId,
                    giangVien.MaGV,
                    data.MaNganh
                );

                return View(data);
            }
            catch
            {
                return Loi();
            }
        }
        [HttpPost("cap-nhat")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(DeXuatGiangVien model)
        {
            try
            {
                var giangVien = await GetGiangVienDangNhap();

                if (string.IsNullOrEmpty(giangVien?.MaGV))
                    return Loi();

                var data = await _context.DeXuatGiangViens
                    .Include(x => x.HocKy)
                    .FirstOrDefaultAsync(x => x.Id == model.Id && x.MaGV == giangVien.MaGV);

                if (data == null)
                    return Loi();

                if (data.TrangThai != 1)
                {
                    TempData["Error"] = "Chỉ được cập nhật đề xuất đang chờ phản hồi.";
                    return RedirectToAction(nameof(Index));
                }

                if (!string.IsNullOrWhiteSpace(data.PhanHoi))
                {
                    TempData["Error"] = "Đề xuất đã có phản hồi, không thể cập nhật.";
                    return RedirectToAction(nameof(Index));
                }

                if (data.HocKy == null || data.HocKy.HienTai != true)
                {
                    TempData["Error"] = "Chỉ được cập nhật đề xuất thuộc học kỳ hiện tại.";
                    return RedirectToAction(nameof(Index));
                }

                var hocKyHienTai = await _context.HocKys
                    .FirstOrDefaultAsync(x => x.Id == model.HocKyId && x.HienTai == true);

                if (hocKyHienTai == null)
                    ModelState.AddModelError("HocKyId", "Chỉ được chọn học kỳ hiện tại.");

                var coQuyenNganh = await _context.GiangVienNganhs
                    .AnyAsync(x =>
                        x.MaGV == giangVien.MaGV &&
                        x.MaNganh == model.MaNganh &&
                        x.IsAct);

                if (!coQuyenNganh)
                    ModelState.AddModelError("MaNganh", "Ngành đề xuất không hợp lệ.");

                var danhMuc = await _context.DanhMucDeXuats
                    .FirstOrDefaultAsync(x => x.Id == model.DanhMucDeXuatId && x.IsActive);

                if (danhMuc == null)
                    ModelState.AddModelError("DanhMucDeXuatId", "Danh mục đề xuất không hợp lệ.");

                var dotMoiGiang = await _context.DotMoiGiangs
                    .FirstOrDefaultAsync(x =>
                        x.MaHocKy == model.HocKyId &&
                        x.TrangThai == 1 &&
                        x.IsActive);

                if (dotMoiGiang == null)
                    ModelState.AddModelError("", "Không tìm thấy đợt mời giảng đang hoạt động trong học kỳ hiện tại.");

                var phuTrach = await _context.PhuTrachMoiGiangs
                    .FirstOrDefaultAsync(x =>
                        x.DotMoiGiangId == dotMoiGiang.Id &&
                        x.MaNganh == model.MaNganh &&
                        x.IsActive);

                data.HocKyId = model.HocKyId;
                data.DotMoiGiangId = dotMoiGiang.Id;
                data.MaNganh = model.MaNganh;
                data.DanhMucDeXuatId = model.DanhMucDeXuatId;
                data.TieuDe = model.TieuDe?.Trim();
                data.NoiDung = model.NoiDung?.Trim();

                if (phuTrach != null)
                {
                    data.CapXuLy = 1;
                    data.MaGVPhuTrachXuLy = phuTrach.MaGVPhuTrach;
                    data.LyDoChuyenAdmin = null;
                    data.NgayChuyenAdmin = null;
                }
                else
                {
                    data.CapXuLy = 2;
                    data.MaGVPhuTrachXuLy = null;
                    data.LyDoChuyenAdmin = "Chưa có người phụ trách mời giảng cho ngành trong đợt này.";
                    data.NgayChuyenAdmin = DateTime.Now;
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = "Cập nhật đề xuất thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return Loi();
            }
        }
    }
}
