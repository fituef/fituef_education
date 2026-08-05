using DMSFITUEF.Data;
using DMSFITUEF.Models.Academic;
using DMSFITUEF.Models.moigiang;
using DMSFITUEF.Models.phuluchopdong;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.IO.Compression;

namespace DMSFITUEF.Controllers
{
    public class PhuLucHopDongController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly PlhdExportService _plhdExportService;
        private readonly IWebHostEnvironment _env;
        public PhuLucHopDongController(
            ApplicationDbContext db,
            PlhdExportService plhdExportService,
            IWebHostEnvironment env)
        {
            _db = db;
            _plhdExportService = plhdExportService;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> GetDotPhuLucByHocKy(int maHocKy)
        {
            var dots = await _db.LopHocPhans
                .AsNoTracking()
                .Where(x => x.MaHocKy == maHocKy)
                .Where(x => x.MaDotPhuLuc != null && x.MaDotPhuLuc != "")
                .Select(x => x.MaDotPhuLuc!)
                .Distinct()
                .OrderBy(x => x)
                .Select(x => new
                {
                    value = x,
                    text = x
                })
                .ToListAsync();

            return Json(dots);
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? maHocKy, string? maDotPhuLuc)
        {
            ViewBag.HocKys = await _db.HocKys
        .AsNoTracking()
        .OrderByDescending(x => x.NamHoc)
        .ThenBy(x => x.TenHocKy)
        .Select(x => new SelectListItem
        {
            Value = x.Id.ToString(),
            Text = x.TenHocKy + " - " + x.NamHoc,
            Selected = maHocKy.HasValue && x.Id == maHocKy.Value
        })
        .ToListAsync();

            ViewBag.MaHocKy = maHocKy;
            

            if (!maHocKy.HasValue)
            {
                ViewBag.DotPhuLucList = new List<SelectListItem>();
                return View(new List<PlhdGiangVienExportVm>());
            }

            ViewBag.DotPhuLucList = await _db.LopHocPhans
                .AsNoTracking()
                .Where(x => x.MaHocKy == maHocKy.Value)
                .Where(x => x.MaDotPhuLuc != null && x.MaDotPhuLuc != "")
                .Select(x => x.MaDotPhuLuc!)
                .Distinct()
                .OrderBy(x => x)
                .Select(x => new SelectListItem
                {
                    Value = x,
                    Text = x,
                    Selected = x == maDotPhuLuc
                })
                .ToListAsync();

            if (string.IsNullOrWhiteSpace(maDotPhuLuc))
            {
                return View(new List<PlhdGiangVienExportVm>());
            }

            var phanCongs = await _db.PhanCongGiangViens
                .AsNoTracking()
                .Include(x => x.GiangVien)
                    .ThenInclude(x => x.HocVi)
                .Include(x => x.LopHocPhan)
                    .ThenInclude(x => x.LichHocPhans)
                .Include(x => x.LopHocPhan)
                    .ThenInclude(x => x.HocKy)
                .Where(x =>
                    x.GiangVien != null &&
                    x.LopHocPhan != null &&
                    x.LopHocPhan.MaHocKy == maHocKy.Value &&
                    x.LopHocPhan.MaDotPhuLuc == maDotPhuLuc)
                .ToListAsync();

            var data = phanCongs
                .Where(x => x.GiangVien != null && x.LopHocPhan != null)
                .GroupBy(x => new
                {
                    MaHocKy = x.LopHocPhan!.MaHocKy,
                    TenHocKy = x.LopHocPhan.HocKy != null
                        ? x.LopHocPhan.HocKy.TenHocKy + " - " + x.LopHocPhan.HocKy.NamHoc
                        : "",
                    MaGV = x.GiangVien!.MaGV,
                    HoTen = x.GiangVien.HoTen,
                    HocHamHocVi = x.GiangVien.HocVi != null
                        ? x.GiangVien.HocVi.TenHocVi
                        : ""
                })
                .Select(g =>
                {
                    var lopHocPhans = g
                        .Where(x => x.LopHocPhan != null)
                        .Select(x => x.LopHocPhan!)
                        .GroupBy(x => x.Id)
                        .Select(x => x.First())
                        .ToList();

                    var tongSoTiet = lopHocPhans
                        .SelectMany(x => x.LichHocPhans ?? new List<LichHocPhan>())
                        .Sum(x => x.TongTietTKB ?? x.SoTiet);

                    return new PlhdGiangVienExportVm
                    {
                        MaHocKy = g.Key.MaHocKy.Value,
                        TenHocKy = g.Key.TenHocKy,
                        MaGV = g.Key.MaGV,
                        HoTen = g.Key.HoTen,
                        HocHamHocVi = g.Key.HocHamHocVi,
                        SoLopPhanCong = lopHocPhans.Count,
                        TongSoTiet = tongSoTiet.Value
                    };
                })
                .OrderBy(x => x.HoTen)
                .ToList();
            ViewBag.MaDotPhuLuc = maDotPhuLuc;
            return View(data);
        }
         
        public async Task<IActionResult> Export(int maHocKy, string maDotPhuLuc, string? maGV = null)
        {
            if (maHocKy <= 0)
            {
                TempData["Error"] = "Vui lòng chọn học kỳ.";
                return RedirectToAction(nameof(Index));
            }
            HocKy hKy = new HocKy();
            hKy = _db.HocKys.Find(maHocKy);
            //var templatePath = Path.Combine(
            //    _env.WebRootPath,
            //    "Template",
            //    "Template_PLHD_AutoFill.docx"
            //);

            //if (!System.IO.File.Exists(templatePath))
            //{
            //    TempData["Error"] = "Không tìm thấy file template PLHĐ.";
            //    return RedirectToAction(nameof(Index));
            //}

            //var outputRoot = Path.Combine(
            //    _env.WebRootPath,
            //    "exports",
            //    "plhd",
            //    maHocKy.ToString(),
            //    DateTime.Now.ToString("yyyyMMddHHmmss")
            //);

            //var resultFolder = await _plhdExportService
            //    .ExportManyByGiangVienAsync(maHocKy, templatePath, outputRoot);

            //var zipPath = resultFolder + ".zip";

            //if (System.IO.File.Exists(zipPath))
            //    System.IO.File.Delete(zipPath);

            //ZipFile.CreateFromDirectory(resultFolder, zipPath);

            //var fileBytes = await System.IO.File.ReadAllBytesAsync(zipPath);

            //return File(
            //    fileBytes,
            //    "application/zip",
            //    $"PLHD_HocKy_{maHocKy}.zip"
            //);
            var bieuMau = await _db.DotMoiGiangs
        .FirstOrDefaultAsync(x =>
            x.IsActive && x.MaHocKy == maHocKy);

            if (bieuMau == null)
            {
                TempData["Error"] = "Chưa có biểu mẫu phụ lục hợp đồng đang sử dụng.";
                return RedirectToAction(nameof(Index), new {maHocKy, maDotPhuLuc});
            }
            var templatePath = Path.Combine(
               _env.WebRootPath,
               bieuMau.TemplateFilePath.TrimStart('/')
           );

            var outputRoot = Path.Combine(
                _env.WebRootPath,
                "exports",
                "plhd",
                maHocKy+ hKy.NamHoc,
                DateTime.Now.ToString("yyyyMMddHHmmss"));

            
            var resultFolder = await _plhdExportService
                .ExportManyByGiangVienAsync(maHocKy,maDotPhuLuc, templatePath, outputRoot, maGV);

            var zipPath = resultFolder + ".zip";

            if (System.IO.File.Exists(zipPath))
                System.IO.File.Delete(zipPath);

            ZipFile.CreateFromDirectory(resultFolder, zipPath);

            var fileBytes = await System.IO.File.ReadAllBytesAsync(zipPath);

            return File(
                fileBytes,
                "application/zip",
                $"PLHD_HocKy_{maDotPhuLuc}_{hKy.NamHoc}.zip");
        }
    }
}