using ClosedXML.Excel;
using DMSFITUEF.Data;
using DMSFITUEF.Models.moigiang;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DMSFITUEF.Controllers
{
    public class DemoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DemoController(ApplicationDbContext context)
        {
            _context = context;
        }
        #region -- demo 1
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
        public async Task<IActionResult> Index(
    int? maHocKy,
    string? sheetName,
    string? maMon,
      string? maGVPhanCong,
    string? exportMode)
        {

            exportMode ??= "ALL";

            if (exportMode == "BY_GV" && string.IsNullOrWhiteSpace(maGVPhanCong))
            {
                TempData["Error"] = "Vui lòng chọn giảng viên cần export.";
                return RedirectToAction(nameof(Index), new
                {
                    maHocKy,
                    sheetName,
                    maMon,
                    maGVPhanCong
                });
            }
            ViewBag.MaHocKy = maHocKy;
            ViewBag.SheetName = sheetName;
            ViewBag.MaMon = maMon;
            ViewBag.MaGVPhanCong = maGVPhanCong;

            ViewBag.HocKyList = await LoadHocKyList(maHocKy);

            ViewBag.SheetList = await _context.ImportTKBMoiGiangs
                .Where(x => maHocKy == null || x.MaHocKy == maHocKy)
                 .Select(x => new SelectListItem
                 {
                     Value = x.SheetName,
                     Text = x.MaNganh + " - " + x.TenNganh,
                     Selected = x.MaNganh == sheetName
                 })
                .Distinct()
                .OrderBy(x => x.Text)
                .ToListAsync();

            ViewBag.MonHocList = await _context.ImportTKBMoiGiangs
                .Where(x => maHocKy == null || x.MaHocKy == maHocKy)
                .Where(x => string.IsNullOrWhiteSpace(sheetName) || x.SheetName == sheetName)
                .Where(x => x.MaMH != null && x.MaMH != "")
                .GroupBy(x => new { x.MaMH, x.TenMH })
                .Select(g => new SelectListItem
                {
                    Value = g.Key.MaMH!,
                    Text = g.Key.MaMH + " - " + g.Key.TenMH,
                    Selected = g.Key.MaMH == maMon
                })
                .OrderBy(x => x.Value)
                .ToListAsync();

            var importsTheoHocKy = _context.ImportTKBMoiGiangs
    .Where(x => maHocKy == null || x.MaHocKy == maHocKy);

            var imports = await importsTheoHocKy.ToListAsync();

            var lopHocPhans = await _context.LopHocPhans
                .Include(x => x.PhanCongGiangViens)
                    .ThenInclude(x => x.GiangVien)
                .Where(x => maHocKy == null || x.MaHocKy == maHocKy)
                .ToListAsync();

            var importKeys = imports
                .Select(x => new { x.MaHocKy, x.MaMH, x.NhomTo })
                .ToList();

            var giangViensDuocMoi = lopHocPhans
                .Where(lhp => importKeys.Any(k =>
                    k.MaHocKy == lhp.MaHocKy &&
                    k.MaMH == lhp.MaMH &&
                    k.NhomTo == lhp.NhomTo))
                .SelectMany(x => x.PhanCongGiangViens)
                .Where(x => x.GiangVien != null)
                .Select(x => new SelectListItem
                {
                    Value = x.GiangVien.MaGV,
                    Text = x.GiangVien.MaGV + " - " + x.GiangVien.HoTen,
                    Selected = x.GiangVien.MaGV == maGVPhanCong
                })
                .GroupBy(x => x.Value)
                .Select(g => g.First())
                .OrderBy(x => x.Text)
                .ToList();

            ViewBag.GiangVienList = giangViensDuocMoi;

            return View();
        }
        //     public async Task<IActionResult> ExportKetQuaImport(
        //                                                         int? maHocKy,
        //                                                         string? sheetName,
        //                                                         string? maMon,
        //                                                         string? maGVPhanCong)
        //     {
        //         var templatePath = Path.Combine(
        //    Directory.GetCurrentDirectory(),
        //    "Template",
        //    "Template_Excel.xlsx"
        //);

        //         if (!System.IO.File.Exists(templatePath))
        //             return BadRequest("Không tìm thấy file template Excel.");

        //         var query = _context.ImportTKBMoiGiangs.AsQueryable();

        //         if (maHocKy !=null)
        //             query = query.Where(x => x.MaHocKy == maHocKy);

        //         if (!string.IsNullOrWhiteSpace(sheetName))
        //             query = query.Where(x => x.SheetName == sheetName);

        //         if (!string.IsNullOrWhiteSpace(maMon))
        //             query = query.Where(x => x.MaMH == maMon);

        //         var imports = await query.ToListAsync();

        //         var lopHocPhans = await _context.LopHocPhans
        //             .Include(x => x.PhanCongGiangViens)
        //                 .ThenInclude(x => x.GiangVien)
        //             .ToListAsync();

        //         using var workbook = new XLWorkbook(templatePath);

        //         var ws = workbook.Worksheet(1);

        //         // Dòng bắt đầu ghi dữ liệu trong template
        //         int row = 2;
        //         int stt = 1;

        //         foreach (var item in imports)
        //         {
        //             var lop = lopHocPhans.FirstOrDefault(x =>
        //                 x.MaHocKy == item.MaHocKy &&
        //                 x.MaMH == item.MaMH &&
        //                 x.NhomTo == item.NhomTo);

        //             var phanCongs = lop?.PhanCongGiangViens.ToList() ?? new();

        //             if (!string.IsNullOrWhiteSpace(maGVPhanCong))
        //             {
        //                 if (!phanCongs.Any(x => x.GiangVien.MaGV == maGVPhanCong))
        //                     continue;
        //             }

        //             var lichHoc = DeserializeJson<List<LichHocImportDto>>(item.DanhSachLichHocJson);
        //             var duLieuGoc = DeserializeJson<List<Dictionary<string, string?>>>(item.DuLieuGocJson);
        //             var firstRow = duLieuGoc.FirstOrDefault();

        //             var siSoDDK = GetValueFromDict(firstRow, "SiSoDDK");
        //             var tongSoSV = GetValueFromDict(firstRow, "TongSoSV");

        //             foreach (var lich in lichHoc)
        //             {
        //                 if (phanCongs.Any())
        //                 {
        //                     foreach (var pc in phanCongs)
        //                     {
        //                         ws.Cell(row, 1).Value = pc.GiangVien.MaGV;
        //                         ws.Cell(row, 2).Value = pc.GiangVien.HoTen;
        //                         ws.Cell(row, 3).Value = item.MaMH;
        //                         ws.Cell(row, 4).Value = item.TenMH;
        //                         ws.Cell(row, 5).Value = item.NhomTo;
        //                         ws.Cell(row, 6).Value = item.TenLop;
        //                         ws.Cell(row, 7).Value = siSoDDK;
        //                         ws.Cell(row, 8).Value = tongSoSV;
        //                         ws.Cell(row, 9).Value = lich.ThuKieuSo;
        //                         ws.Cell(row, 10).Value = lich.TietBD;
        //                         ws.Cell(row, 11).Value = lich.SoTiet;
        //                         ws.Cell(row, 12).Value = lich.GioHoc;
        //                         ws.Cell(row, 13).Value = lich.MaPH;
        //                         ws.Cell(row, 14).Value = lich.DSTuanHoc;
        //                         ws.Cell(row, 15).Value = lich.TenPH;
        //                         ws.Cell(row, 16).Value = lich.NgayBD;
        //                         ws.Cell(row, 17).Value = lich.NgayKT;
        //                         ws.Cell(row, 18).Value = lich.TuanBD;
        //                         ws.Cell(row, 19).Value = lich.TuanKT;
        //                         ws.Cell(row, 20).Value = lich.TongTietTKB;
        //                         ws.Cell(row, 21).Value = pc.GiangVien.User.Email;

        //                         row++;
        //                     }
        //                 }
        //                 else
        //                 {
        //                     ws.Cell(row, 1).Value = "";
        //                     ws.Cell(row, 2).Value = "";
        //                     ws.Cell(row, 3).Value = item.MaMH;
        //                     ws.Cell(row, 4).Value = item.TenMH;
        //                     ws.Cell(row, 5).Value = item.NhomTo;
        //                     ws.Cell(row, 6).Value = item.TenLop;
        //                     ws.Cell(row, 7).Value = siSoDDK;
        //                     ws.Cell(row, 8).Value = tongSoSV;
        //                     ws.Cell(row, 9).Value = lich.ThuKieuSo;
        //                     ws.Cell(row, 10).Value = lich.TietBD;
        //                     ws.Cell(row, 11).Value = lich.SoTiet;
        //                     ws.Cell(row, 12).Value = lich.GioHoc;
        //                     ws.Cell(row, 13).Value = lich.MaPH;
        //                     ws.Cell(row, 14).Value = lich.DSTuanHoc;
        //                     ws.Cell(row, 15).Value = lich.TenPH;
        //                     ws.Cell(row, 16).Value = lich.NgayBD;
        //                     ws.Cell(row, 17).Value = lich.NgayKT;
        //                     ws.Cell(row, 18).Value = lich.TuanBD;
        //                     ws.Cell(row, 19).Value = lich.TuanKT;
        //                     ws.Cell(row, 20).Value = lich.TongTietTKB;
        //                     ws.Cell(row, 21).Value = "";

        //                     row++;
        //                 }
        //             }
        //         }
        //         ws.Columns().AdjustToContents();

        //         using var stream = new MemoryStream();
        //         workbook.SaveAs(stream);

        //         var fileName = $"KetQuaMoiGiang_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

        //         return File(
        //             stream.ToArray(),
        //             "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        //             fileName
        //         );
        //     }
        private T DeserializeJson<T>(string? json) where T : new()
        {
            if (string.IsNullOrWhiteSpace(json))
                return new T();

            try
            {
                return JsonSerializer.Deserialize<T>(json) ?? new T();
            }
            catch
            {
                return new T();
            }
        }
        private string? GetValueFromDict(Dictionary<string, string?>? dict, string key)
        {
            if (dict == null)
                return null;

            return dict.TryGetValue(key, out var value) ? value : null;
        }
        #endregion

        #region -- demo 2
        public async Task<IActionResult> ExportKetQuaImportTemplate(
    int? maHocKy,
    string? sheetName,
    string? maMon,
    string? maGVPhanCong,
    string? exportMode)
        {
            if (maHocKy == null)
            {
                TempData["Error"] = "Vui lòng chọn học kỳ trước khi export.";
                return RedirectToAction(nameof(Index));
            }

            var templatePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Template",
                "Template_Excel.xlsx"
            );

            if (!System.IO.File.Exists(templatePath))
                return BadRequest("Không tìm thấy file template Excel.");

            var query = _context.ImportTKBMoiGiangs
                .Where(x => x.MaHocKy == maHocKy);

            if (!string.IsNullOrWhiteSpace(sheetName))
                query = query.Where(x => x.SheetName == sheetName);

            if (!string.IsNullOrWhiteSpace(maMon))
                query = query.Where(x => x.MaMH == maMon);

            var imports = await query
                .OrderBy(x => x.SheetName)
                .ThenBy(x => x.MaMH)
                .ThenBy(x => x.NhomTo)
                .ToListAsync();

            var lopHocPhans = await _context.LopHocPhans
                .Include(x => x.PhanCongGiangViens)
                    .ThenInclude(x => x.GiangVien)
                .Where(x => x.MaHocKy == maHocKy)
                .ToListAsync();

            using var workbook = new XLWorkbook(templatePath);

            var templateSheet = workbook.Worksheet(1);
            templateSheet.Name = "Template";

            var groups = imports
                .GroupBy(x => x.SheetName ?? "Khong_xac_dinh")
                .OrderBy(x => x.Key)
                .ToList();

            foreach (var group in groups)
            {
                var ws = templateSheet.CopyTo(SafeSheetName(group.Key));

                WriteExportDataToSheet(
                    ws,
                    group.ToList(),
                    lopHocPhans,
                    maGVPhanCong,
                    exportMode
                );
            }

            templateSheet.Delete();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            var fileName = $"TKB_MoiGiang_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName
            );
        }
        //    public async Task<IActionResult> ExportKetQuaImportTemplate(
        //int? maHocKy,
        //string? sheetName,
        //string? maMon,
        //string? maGVPhanCong,
        //string? exportMode)
        //    {
        //        if (maHocKy == null)
        //        {
        //            TempData["Error"] = "Vui lòng chọn học kỳ trước khi export.";
        //            return RedirectToAction(nameof(Index));
        //        }

        //        var templatePath = Path.Combine(
        //            Directory.GetCurrentDirectory(),
        //            "Template",
        //            "Template_Excel.xlsx"
        //        );

        //        if (!System.IO.File.Exists(templatePath))
        //            return BadRequest("Không tìm thấy file template Excel.");

        //        var query = _context.ImportTKBMoiGiangs
        //            .Where(x => x.MaHocKy == maHocKy);

        //        if (!string.IsNullOrWhiteSpace(sheetName))
        //            query = query.Where(x => x.SheetName == sheetName);

        //        if (!string.IsNullOrWhiteSpace(maMon))
        //            query = query.Where(x => x.MaMH == maMon);

        //        var imports = await query
        //            .OrderBy(x => x.SheetName)
        //            .ThenBy(x => x.MaMH)
        //            .ThenBy(x => x.NhomTo)
        //            .ToListAsync();

        //        var lopHocPhans = await _context.LopHocPhans
        //            .Include(x => x.PhanCongGiangViens)
        //                .ThenInclude(x => x.GiangVien)
        //            .Where(x => x.MaHocKy == maHocKy)
        //            .ToListAsync();

        //        using var workbook = new XLWorkbook(templatePath);

        //        var templateSheet = workbook.Worksheet(1);
        //        templateSheet.Name = "Template";

        //        var groups = imports
        //            .GroupBy(x => x.SheetName ?? "Khong_xac_dinh")
        //            .OrderBy(x => x.Key)
        //            .ToList();

        //        foreach (var group in groups)
        //        {
        //            var ws = templateSheet.CopyTo(SafeSheetName(group.Key));

        //            WriteExportDataToSheet(
        //                ws,
        //                group.ToList(),
        //                lopHocPhans,
        //                maGVPhanCong,
        //                exportMode
        //            );
        //        }

        //        templateSheet.Delete();

        //        using var stream = new MemoryStream();
        //        workbook.SaveAs(stream);

        //        var fileName = $"TKB_MoiGiang_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

        //        return File(
        //            stream.ToArray(),
        //            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        //            fileName
        //        );
        //    }
        private void WriteExportDataToSheet(
    IXLWorksheet ws,
    List<ImportTKBMoiGiang> imports,
    List<LopHocPhan> lopHocPhans,
    string? maGVPhanCong,
    string? exportMode)
        {
            int row = 2; // dòng 1 là header template

            foreach (var item in imports)
            {
                var lop = lopHocPhans.FirstOrDefault(x =>
                    x.MaHocKy == item.MaHocKy &&
                    x.MaMH == item.MaMH &&
                    x.NhomTo == item.NhomTo);

                var phanCongs = lop?.PhanCongGiangViens.ToList() ?? new();

                if (exportMode == "BY_GV")
                {
                    phanCongs = phanCongs
                        .Where(x => x.GiangVien.MaGV == maGVPhanCong)
                        .ToList();

                    if (!phanCongs.Any())
                        continue;
                }

                if (exportMode == "CHUA_PHAN_CONG")
                {
                    if (phanCongs.Any())
                        continue;
                }

                var lichHoc = DeserializeJson<List<LichHocImportDto>>(item.DanhSachLichHocJson);
                var duLieuGoc = DeserializeJson<List<Dictionary<string, string?>>>(item.DuLieuGocJson);
                var firstRow = duLieuGoc.FirstOrDefault();

                var siSoDDK = GetValueFromDict(firstRow, "SiSoDDK");
                var tongSoSV = GetValueFromDict(firstRow, "TongSoSV");

                foreach (var lich in lichHoc)
                {
                    if (phanCongs.Any())
                    {
                        foreach (var pc in phanCongs)
                        {
                            FillExportRow(ws, row, item, lich, siSoDDK, tongSoSV, pc);
                            row++;
                        }
                    }
                    else
                    {
                        FillExportRow(ws, row, item, lich, siSoDDK, tongSoSV, null);
                        row++;
                    }
                }
            }

            ws.Columns().AdjustToContents();
        }
        private void FillExportRow(
    IXLWorksheet ws,
    int row,
    ImportTKBMoiGiang item,
    LichHocImportDto lich,
    string? siSoDDK,
    string? tongSoSV,
    PhanCongGiangVien? pc)
        {
            ws.Cell(row, 1).Value = pc?.GiangVien?.MaGV ?? "";
            ws.Cell(row, 2).Value = pc?.GiangVien?.HoTen ?? "";
            ws.Cell(row, 3).Value = item.MaMH;
            ws.Cell(row, 4).Value = item.TenMH;
            ws.Cell(row, 5).Value = item.NhomTo;
            ws.Cell(row, 6).Value = item.TenLop;
            ws.Cell(row, 7).Value = siSoDDK;
            ws.Cell(row, 8).Value = tongSoSV;
            ws.Cell(row, 9).Value = lich.ThuKieuSo;
            ws.Cell(row, 10).Value = lich.TietBD;
            ws.Cell(row, 11).Value = lich.SoTiet;
            ws.Cell(row, 12).Value = lich.GioHoc;
            ws.Cell(row, 13).Value = lich.MaPH;
            ws.Cell(row, 14).Value = lich.DSTuanHoc;
            ws.Cell(row, 15).Value = lich.TenPH;
            ws.Cell(row, 16).Value = lich.NgayBD;
            ws.Cell(row, 17).Value = lich.NgayKT;
            ws.Cell(row, 18).Value = lich.TuanBD;
            ws.Cell(row, 19).Value = lich.TuanKT;
            ws.Cell(row, 20).Value = lich.TongTietTKB;
            ws.Cell(row, 21).Value = pc?.GiangVien.User?.Email ?? "";
        }
        private string SafeSheetName(string sheetName)
        {
            var invalidChars = new[] { "\\", "/", "?", "*", "[", "]", ":" };

            foreach (var c in invalidChars)
            {
                sheetName = sheetName.Replace(c, "-");
            }

            sheetName = sheetName.Trim();

            if (sheetName.Length > 31)
                sheetName = sheetName.Substring(0, 31);

            return string.IsNullOrWhiteSpace(sheetName) ? "Sheet" : sheetName;
        }
        #endregion

        #region -- xem trước dữ liệu

        [HttpGet]
        public async Task<IActionResult> PreviewExportKetQuaImport(
    int? maHocKy,
    string? sheetName,
    string? maMon,
    string? maGVPhanCong,
    string? exportMode)
        {
            if (maHocKy == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Vui lòng chọn học kỳ trước khi xem trước dữ liệu."
                });
            }

            exportMode ??= "ALL";

            var query = _context.ImportTKBMoiGiangs
                .Where(x => x.MaHocKy == maHocKy);

            if (!string.IsNullOrWhiteSpace(sheetName))
                query = query.Where(x => x.SheetName == sheetName);

            if (!string.IsNullOrWhiteSpace(maMon))
                query = query.Where(x => x.MaMH == maMon);

            var imports = await query
                .OrderBy(x => x.SheetName)
                .ThenBy(x => x.MaMH)
                .ThenBy(x => x.NhomTo)
                .ToListAsync();

            var lopHocPhans = await _context.LopHocPhans
                .Include(x => x.PhanCongGiangViens)
                    .ThenInclude(x => x.GiangVien)
                .Where(x => x.MaHocKy == maHocKy)
                .ToListAsync();

            var result = new List<object>();

            foreach (var item in imports)
            {
                var lop = lopHocPhans.FirstOrDefault(x =>
                    x.MaHocKy == item.MaHocKy &&
                    x.MaMH == item.MaMH &&
                    x.NhomTo == item.NhomTo);

                var phanCongs = lop?.PhanCongGiangViens.ToList() ?? new();

                if (exportMode == "BY_GV")
                {
                    phanCongs = phanCongs
                        .Where(x => x.GiangVien.MaGV == maGVPhanCong)
                        .ToList();

                    if (!phanCongs.Any())
                        continue;
                }

                if (exportMode == "CHUA_PHAN_CONG")
                {
                    if (phanCongs.Any())
                        continue;
                }

                result.Add(new
                {
                    item.SheetName,
                    item.MaMH,
                    item.TenMH,
                    item.NhomTo,
                    item.TenLop,
                    GiangVien = phanCongs.Any()
                        ? string.Join(", ", phanCongs.Select(x => x.GiangVien.MaGV + " - " + x.GiangVien.HoTen))
                        : "Chưa phân công"
                });
            }

            return Json(new
            {
                success = true,
                total = result.Count,
                items = result.Take(200)
            });
        }
        #endregion
    }
}
