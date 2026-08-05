using DMSFITUEF.Data;
using DMSFITUEF.Models.ViewModels.moigiang;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class ThongKeMoiGiangController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ThongKeMoiGiangController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> ThongKePhanCong(int? maHocKy)
        {
            try
            {
                if (maHocKy == null)
                {
                    var hocKyMoiNhat = await _context.HocKys
                        .OrderByDescending(x => x.NamHoc)
                        .ThenByDescending(x => x.Id)
                        .FirstOrDefaultAsync();

                    if (hocKyMoiNhat != null)
                        maHocKy = hocKyMoiNhat.Id;
                }

                var query = _context.ImportTKBMoiGiangs.AsQueryable();

                if (maHocKy != null)
                    query = query.Where(x => x.MaHocKy == maHocKy);

                var imports = await query.ToListAsync();

                var lopHocPhans = await _context.LopHocPhans
                    .Include(x => x.PhanCongGiangViens)
                    .Where(x => x.MaHocKy == maHocKy)
                    .ToListAsync();

                var model = imports
                    .GroupBy(x => x.SheetName)
                    .Select(g =>
                    {
                        var tongLop = g.Count();

                        var daPhanCong = g.Count(item =>
                        {
                            var lop = lopHocPhans.FirstOrDefault(l =>
                                l.MaHocKy == item.MaHocKy &&
                                l.MaMH == item.MaMH &&
                                l.NhomTo == item.NhomTo);

                            return lop != null && lop.PhanCongGiangViens.Any();
                        });

                        return new ThongKePhanCongTheoNganhVM
                        {
                            SheetName = g.Key,
                            TongLop = tongLop,
                            DaPhanCong = daPhanCong,
                            ChuaPhanCong = tongLop - daPhanCong,
                            TenNganh = _context.Nganhs.Find(g.Key).TenNganh
                        };
                    })
                    .OrderBy(x => x.SheetName)
                    .ToList();

                ViewBag.HocKyList = await LoadHocKyList(maHocKy);
                ViewBag.MaHocKy = maHocKy;

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Không thể thống kê phân công: " + ex.Message;
                return View(new List<ThongKePhanCongTheoNganhVM>());
            }
        }
        private async Task<List<SelectListItem>> LoadHocKyList(int? selectedValue = null)
        {
            return await _context.HocKys
                .OrderByDescending(x => x.NamHoc)
                .ThenBy(x => x.TenHocKy)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.TenHocKy + " - " + x.NamHoc,
                    Selected = selectedValue != null && x.Id == selectedValue
                })
                .ToListAsync();
        }
    }
}
