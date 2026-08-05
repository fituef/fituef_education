using DMSFITUEF.Data;
using DMSFITUEF.Models;
using DMSFITUEF.Models.HomeDashboard;
using DMSFITUEF.Models.moigiang;
using DMSFITUEF.Models.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace DMSFITUEF.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = user != null
                ? await _userManager.GetRolesAsync(user)
                : new List<string>();

            bool isLanhDao =
                roles.Contains("FACULTY_ADMIN") ||
                roles.Contains("FACULTY_DEAN") ||
                roles.Contains("FACULTY_VICE_DEAN") ||
                roles.Contains("FACULTY_CHIEF_SECRETARY");

            if (isLanhDao)
            {
                return await DashboardLanhDao(user, roles);
            }

            return await DashboardMacDinh(user, roles);
        }

        private async Task<IActionResult> DashboardMacDinh(
    ApplicationUser? user,
    IList<string> roles)
        {
            var maGV = user?.UserName;

            var giangVien = string.IsNullOrWhiteSpace(maGV)
                ? null
                : await _context.GiangViens
                    .FirstOrDefaultAsync(x => x.MaGV == maGV);

            var dotMoiGiangDangMo = await _context.DotMoiGiangs
                .Where(x => x.TrangThai != 0 && x.IsActive)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();

            var hocKyHienTai = dotMoiGiangDangMo == null
                ? await _context.HocKys.OrderByDescending(x => x.Id).FirstOrDefaultAsync()
                : await _context.HocKys.FirstOrDefaultAsync(x => x.Id == dotMoiGiangDangMo.MaHocKy);

            var maHocKy = hocKyHienTai?.Id;

            var dangKyMonDays = await _context.DangKyMonDays
                .Include(x => x.MonHoc)
                .Where(x =>
                    x.TrangThai != 0 &&
                    x.MaGV == maGV &&
                    (maHocKy == null || x.MaHocKy == maHocKy))
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            var phanCongs = await _context.PhanCongGiangViens
                .Include(x => x.LopHocPhan)
                .ThenInclude(x => x.MonHoc)
                .Where(x =>
                    x.GiangVienId == maGV &&
                    (maHocKy == null || x.LopHocPhan.MaHocKy == maHocKy))
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            var model = new HomeDashboardViewModel
            {
                HoTenNguoiDung = giangVien != null
                    ? $"{giangVien.HoTen} - {giangVien.MaGV}"
                    : user?.UserName ?? "Người dùng",

                VaiTro = roles.Any()
                    ? string.Join(", ", roles)
                    : "Chưa có vai trò",

                HocKyHienTai = hocKyHienTai == null
                    ? "Chưa có học kỳ"
                    : $"{hocKyHienTai.TenHocKy} - {hocKyHienTai.NamHoc}",

                DotMoiGiangDangMo = dotMoiGiangDangMo == null
                    ? "Chưa có"
                    : dotMoiGiangDangMo.TenDot,

                TongDangKyMonDay = dangKyMonDays.Count,
                TongLopDaPhanCong = phanCongs.Count,
                TongMonHoc = dangKyMonDays.Select(x => x.MaMon).Distinct().Count(),
                TongLopHocPhan = phanCongs.Count
            };

            model.MonDaDangKy = dangKyMonDays
                .Take(8)
                .Select(x => new DashboardMonDangKyItem
                {
                    MaMon = x.MaMon,
                    TenMon = x.MonHoc != null ? x.MonHoc.TenMon : "",
                    SoNamKinhNghiem = x.SoNamKinhNghiem
                })
                .ToList();

            model.LopDaPhanCongGanDay = phanCongs
                .Take(8)
                .Select(x => new DashboardClassItem
                {
                    Id = x.LopHocPhanId,
                    MaMH = x.LopHocPhan.MaMH,
                    TenMH = x.LopHocPhan.MonHoc != null
                        ? x.LopHocPhan.MonHoc.TenMon
                        : x.LopHocPhan.TenMH,
                    NhomTo = x.LopHocPhan.NhomTo,
                    TenLop = x.LopHocPhan.TenLop
                })
                .ToList();

            return View("Index", model);
        }


        #region  --- XAC DINH LANH DOA

        private async Task<IActionResult> DashboardLanhDao(
    ApplicationUser? user,
    IList<string> roles)
        {

            var dotMoiGiangDangMo = await _context.DotMoiGiangs
             .Include(x => x.HocKy)
             .Where(x => x.TrangThai != 0 && x.IsActive)
             .OrderByDescending(x => x.Id)
             .FirstOrDefaultAsync();
            if (dotMoiGiangDangMo == null)
            {
                dotMoiGiangDangMo = new DotMoiGiang();
            }

            var hocKyMoiNhat = await _context.HocKys
                .Where(s => dotMoiGiangDangMo == null || s.HienTai == true)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();


            var queryLop = _context.ImportTKBMoiGiangs.AsQueryable();

            if (hocKyMoiNhat != null)
            {
                queryLop = queryLop.Where(x => x.MaHocKy == hocKyMoiNhat.Id);
            }

            var tongLop = await queryLop.CountAsync();

            var tongLopDaPhanCong = await _context.LopHocPhans.Where(s=>s.MaHocKy == dotMoiGiangDangMo.MaHocKy || dotMoiGiangDangMo.MaHocKy ==0)
                .CountAsync(x => x.PhanCongGiangViens.Any());


            var tongDotMoiGiang = await _context.DotMoiGiangs
    .CountAsync(x => x.TrangThai != 0);

            var tongLopTrongDotDangMo = hocKyMoiNhat == null
                ? 0
                : await _context.ImportTKBMoiGiangs
                    .CountAsync(x => x.MaHocKy == hocKyMoiNhat.Id);

            var tongGiangVienDaDangKy = hocKyMoiNhat == null
                ? 0
                : await _context.DangKyMonDays
                    .Where(x => x.TrangThai != 0 && x.MaHocKy == hocKyMoiNhat.Id)
                    .Select(x => x.MaGV)
                    .Distinct()
                    .CountAsync();

            var tongGiangVienChuaDangKy = await _context.GiangViens
                .CountAsync(x => x.TrangThai != 0) - tongGiangVienDaDangKy;

            var tongMonCoSlide = await _context.MonHocs
                .CountAsync(x => x.TrangThai != 0 && x.Slide == 1);

            var tongMonCoGiaoTrinh = await _context.MonHocs
                .CountAsync(x => x.TrangThai != 0 && x.GiaoTrinhUEF == 1);

            var tyLePhanCong = tongLop == 0
                ? 0
                : Math.Round((decimal)tongLopDaPhanCong * 100 / tongLop, 2);

            var rawChartData = await _context.ImportTKBMoiGiangs
                    .Where(x => x.MaHocKy != null)
                    .GroupBy(x => x.MaHocKy)
                    .Select(g => new
                    {
                        MaHocKy = g.Key,
                        SoLuongHocPhan = g.Count()
                    })
                    .OrderByDescending(x => x.MaHocKy)
                    .Take(10)
                    .ToListAsync();

            var hocKyIds = rawChartData
                .Select(x => x.MaHocKy)
                .ToList();

            var hocKys = await _context.HocKys
                .Where(x => hocKyIds.Contains(x.Id))
                .ToListAsync();

            var bieuDoHocPhanTheoHocKy = rawChartData
                .Select(x =>
                {
                    var hk = hocKys.FirstOrDefault(h => h.Id == x.MaHocKy);

                    return new HocPhanTheoHocKyChartItem
                    {
                        HocKy = hk == null
                            ? "HK " + x.MaHocKy
                            : hk.TenHocKy + " - " + hk.NamHoc,

                        SoLuongHocPhan = x.SoLuongHocPhan
                    };
                })
                .Reverse()
                .ToList();

            GiangVien item = new GiangVien();
            item = _context.GiangViens.Where(s => s.MaGV == user.UserName).FirstOrDefault();

            var model = new HomeDashboardViewModel
            {
                HoTenNguoiDung = item.HoTen + " - " + item.MaGV,

                VaiTro = roles.Any()
                    ? string.Join(", ", roles)
                    : "Chưa có vai trò",

                HocKyHienTai = hocKyMoiNhat == null
                    ? "Chưa có học kỳ"
                    : $"{hocKyMoiNhat.TenHocKy} - {hocKyMoiNhat.NamHoc}",

                TongGiangVien = await _context.GiangViens
                    .CountAsync(x => x.TrangThai != 0),

                TongMonHoc = await _context.MonHocs
                    .CountAsync(x => x.TrangThai != 0),

                TongLopHocPhan = tongLop,

                TongLopDaPhanCong = tongLopDaPhanCong,

                TongLopChuaPhanCong = tongLop - tongLopDaPhanCong,
                maHK = dotMoiGiangDangMo.MaHocKy,

                TongDangKyMonDay = hocKyMoiNhat == null
                    ? await _context.DangKyMonDays.CountAsync(x => x.TrangThai != 0)
                    : await _context.DangKyMonDays.CountAsync(x =>
                        x.TrangThai != 0 && x.MaHocKy == hocKyMoiNhat.Id),
                TongDotMoiGiang = tongDotMoiGiang,
                TongLopTrongDotDangMo = tongLopTrongDotDangMo,
                TongGiangVienDaDangKy = tongGiangVienDaDangKy,
                TongGiangVienChuaDangKy = tongGiangVienChuaDangKy,
                TongMonCoSlide = tongMonCoSlide,
                TongMonCoGiaoTrinh = tongMonCoGiaoTrinh,
                TyLePhanCong = tyLePhanCong,
                BieuDoHocPhanTheoHocKy = bieuDoHocPhanTheoHocKy
            };

            return View("IndexLanhDao", model);
        }

        #endregion


        [HttpGet]
        [Route("thong-bao-loi")]
        public IActionResult ThongBaoLoi()
        {
            ViewBag.ErrorMessage = TempData["ErrorMessage"]?.ToString()
                                   ?? "Hệ thống đang gặp sự cố. Hãy truy cập lại sau.";
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

}