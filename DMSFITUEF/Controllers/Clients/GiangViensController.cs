using DMSFITUEF.Data;
using DMSFITUEF.Models.moigiang;
using DMSFITUEF.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DMSFITUEF.Models.Profile;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DMSFITUEF.Controllers.Clients
{
    [Authorize(Roles = "FACULTY_LECTURER,FACULTY_ADJUNCT_LECTURER")]
    [Route("giang-vien")]
    public class GiangViensController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public GiangViensController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        [HttpGet("lich-day")]
        public async Task<IActionResult> Index(int? maHocKy)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }
            DotMoiGiang item = _context.DotMoiGiangs.Where(s => s.IsActive == true && s.IsCompleted == false).FirstOrDefault();
            if (maHocKy != null)
            {

                item = _context.DotMoiGiangs.Where(s => s.MaHocKy == maHocKy).FirstOrDefault();
                if (item != null && item.IsCompleted != true)
                {
                    ViewBag.HocKys = await _context.HocKys
                   .OrderByDescending(x => x.Id)
                   .ToListAsync();

                    ViewBag.MaHocKy = maHocKy;
                    TempData["Error"] = item.DateCompletedAt == null ? "Vui lòng xem kết quả mời giảng sau." : "Vui lòng xem kết quả mời giảng sau ngày: " + item.DateCompletedAt?.ToString("dd/MM/yyyyy");
                    return View(new List<LopHocPhan>());
                }
                if (item == null)
                {
                    ViewBag.HocKys = await _context.HocKys
                   .OrderByDescending(x => x.Id)
                   .ToListAsync();

                    ViewBag.MaHocKy = maHocKy;
                    TempData["Error"] = "Vui lòng xem kết quả mời giảng sau.";
                    return View(new List<LopHocPhan>());
                }

            }
            else
            {
               
                if (item != null)
                {
                    TempData["Error"] = item.DateCompletedAt == null ? "Vui lòng xem kết quả mời giảng sau." : "Vui lòng xem kết quả mời giảng sau ngày: " + item.DateCompletedAt?.ToString("dd/MM/yyyyy");
                    return View(new List<LopHocPhan>());
                } 
                else
                {
                    item = _context.DotMoiGiangs.Where(s => s.IsCompleted == true).OrderByDescending(s=>s.Id).FirstOrDefault();
                }    
                
            }    
           
                
            // Giả sử ApplicationUser có MaGV
            var maGV = user.UserName;

            if (string.IsNullOrEmpty(maGV))
            {
                TempData["Error"] = "Tài khoản chưa được liên kết với giảng viên.";
                return View(new List<LopHocPhan>());
            }

            var query = _context.LopHocPhans
                     .AsNoTracking()
                     .Include(x => x.MonHoc)
                     .Include(x => x.HocKy)
                     .Include(x => x.LichHocPhans)
                     .Where(x => x.PhanCongGiangViens
                     .Any(pc => pc.GiangVienId == maGV));

            if (maHocKy != null)
            {
                query = query.Where(x => x.MaHocKy == maHocKy);
            }
            else
            {
                query = query.Where(x => item.MaHocKy == x.MaHocKy.Value);
            }

            var data = await query
                .OrderBy(x => x.MaMH)
                .ThenBy(x => x.NhomTo)
                .ToListAsync();
            
            ViewBag.HocKys = await _context.HocKys
                .OrderByDescending(x => x.Id).Where(s=>s.Id==item.MaHocKy)
                .ToListAsync();

            ViewBag.MaHocKy = maHocKy;

            return View(data);
        }

        [HttpGet("lich-su-giang-day")]
        public async Task<IActionResult> IndexLichSu(int? maHocKy, string? key)
        {
            var user = await _userManager.GetUserAsync(User);
            DotMoiGiang dot = new DotMoiGiang();
            dot = _context.DotMoiGiangs.Where(s=>s.IsCompleted == false).FirstOrDefault();
            if (user == null)
            {
                return Unauthorized();
            }
            // Giả sử ApplicationUser có MaGV
            var maGV = user.UserName;

            if (string.IsNullOrEmpty(maGV))
            {
                TempData["Error"] = "Tài khoản chưa được liên kết với giảng viên.";
                return View(new List<LopHocPhan>());
            }
           

            var query = _context.LopHocPhans
                     .AsNoTracking()
                     .Include(x => x.MonHoc)
                     .Include(x => x.HocKy)
                     .Include(x => x.LichHocPhans)
                     .Where(x => x.PhanCongGiangViens
                     .Any(pc => pc.GiangVienId == maGV));
            if(dot !=null)
                query = query.Where(x => x.MaHocKy != dot.MaHocKy);

            if (maHocKy != null)
            {
                query = query.Where(x => x.MaHocKy == maHocKy);
            }
            if (!string.IsNullOrEmpty(key))
            {
                query = query.Where(x => x.TenMH.ToLower().Contains(key)|| x.MaMH.ToLower().Contains(key));
            }
            //else
            //{
            //    List<int> list = new List<int>();
            //    list = _context.DotMoiGiangs.Where(s => s.IsCompleted == true).Select(s => s.MaHocKy).ToList();
            //    query = query.Where(x => list.Contains(x.MaHocKy.Value));
            //}

            var data = await query
                .OrderBy(x => x.MaMH)
                .ThenBy(x => x.NhomTo)
                .ToListAsync();

            ViewBag.HocKys = await _context.HocKys
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            ViewBag.MaHocKy = maHocKy;
            ViewBag.key = key;

            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var maGV = user.UserName;

            var lop = await _context.LopHocPhans
                .AsNoTracking()
                .Include(x => x.MonHoc)
                .Include(x => x.HocKy)
                .Include(x => x.LichHocPhans)
                .Include(x => x.PhanCongGiangViens)
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.PhanCongGiangViens.Any(pc => pc.GiangVienId == maGV));

            if (lop == null)
                return NotFound();

            return PartialView("_DetailsLopHocPhan", lop);
        }


        #region -- thông tin giảng viên

        [HttpGet("thong-tin-giang-vien")]
        public async Task<IActionResult> IndexDetail()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var maGV = user.UserName;

            var giangVien = await _context.GiangViens
                .Include(x => x.HocVi)
                .Include(x => x.Nganh)
                .Include(x => x.ChungChis)
                .Include(x => x.GV_ChuyenMons)
                .Include(x => x.KinhNghiems)
                .FirstOrDefaultAsync(x => x.MaGV == maGV && x.TrangThai != 0);

            if (giangVien == null)
            {
                TempData["Error"] = "Tài khoản chưa được liên kết với hồ sơ giảng viên.";
                return RedirectToAction("Index", "Home");
            }

            return View(giangVien);
        }


        //cập nhật

        [HttpGet("cap-nhat-thong-tin")]
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var maGV = user.UserName;

            var gv = await _context.GiangViens
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.MaGV == maGV && x.TrangThai != 0);

            if (gv == null)
            {
                TempData["Error"] = "Tài khoản chưa được liên kết với hồ sơ giảng viên.";
                return RedirectToAction("Index", "Home");
            }

            var model = new GiangVienProfileUpdateViewModel
            {
                MaGV = gv.MaGV,
                HoTen = gv.HoTen,
                HinhAnh = gv.HinhAnh,

                CCCD = gv.CCCD,
                SoTaiKhoan = gv.SoTaiKhoan,
                TenNganHang = gv.TenNganHang,
                ChiNhanh = gv.ChiNhanh,

                MaHocVi = gv.MaHocVi,
                ChuyenNganhHocVi = gv.ChuyenNganhHocVi,
                NoiDaoTao = gv.NoiDaoTao,
                NamNhan = gv.NamNhan,
                FileMinhChungHocVi = gv.FileMinhChungHocVi,

                NganhId = gv.NganhId,
                SoHopDong = gv.SoHopDong,
                NgayKyHopDong = gv.NgayKyHopDong
            };

            await LoadProfileDropdowns(model.MaHocVi, model.NganhId);

            return View(model);
        }
        private async Task LoadProfileDropdowns(int? selectedHocVi, string? selectedNganh)
        {
            ViewBag.HocVis = await _context.HocVis
                .OrderBy(x => x.TenHocVi)
                .Select(x => new SelectListItem
                {
                    Value = x.MaHocVi.ToString(),
                    Text = x.TenHocVi,
                    Selected = selectedHocVi.HasValue && x.MaHocVi == selectedHocVi.Value
                })
                .ToListAsync();

            ViewBag.Nganhs = await _context.Nganhs
                .OrderBy(x => x.TenNganh)
                .Select(x => new SelectListItem
                {
                    Value = x.MaNganh,
                    Text = x.TenNganh,
                    Selected = x.MaNganh == selectedNganh
                })
                .ToListAsync();
        }
        [HttpPost("cap-nhat")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GiangVienProfileUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.HocVis = await _context.HocVis
                    .OrderBy(x => x.TenHocVi)
                    .ToListAsync();

                ViewBag.Nganhs = await _context.Nganhs
                    .OrderBy(x => x.TenNganh)
                    .ToListAsync();

                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var maGV = user.UserName;

            var gv = await _context.GiangViens
                .FirstOrDefaultAsync(x => x.MaGV == maGV && x.TrangThai != 0);

            if (gv == null)
            {
                TempData["Error"] = "Tài khoản chưa được liên kết với hồ sơ giảng viên.";
                return RedirectToAction("Index", "Home");
            }

            gv.HinhAnh = model.HinhAnh;

            gv.CCCD = model.CCCD;
            gv.SoTaiKhoan = model.SoTaiKhoan;
            gv.TenNganHang = model.TenNganHang;
            gv.ChiNhanh = model.ChiNhanh;

            gv.MaHocVi = model.MaHocVi;
            gv.ChuyenNganhHocVi = model.ChuyenNganhHocVi;
            gv.NoiDaoTao = model.NoiDaoTao;
            gv.NamNhan = model.NamNhan;
            gv.FileMinhChungHocVi = model.FileMinhChungHocVi;

            gv.NganhId = model.NganhId;
            gv.SoHopDong = model.SoHopDong;
            gv.NgayKyHopDong = model.NgayKyHopDong;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật thông tin cá nhân thành công.";
            return Redirect("/giang-vien/thong-tin-giang-vien");
        }

        #endregion
    }
}
