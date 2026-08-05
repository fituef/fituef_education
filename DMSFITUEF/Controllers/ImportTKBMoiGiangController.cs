using ClosedXML.Excel;
using DMSFITUEF.Data;
using DMSFITUEF.Models.Academic;
using DMSFITUEF.Models.moigiang;
using DMSFITUEF.Models.Profile;
using DMSFITUEF.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DMSFITUEF.Controllers
{
    public class ImportTKBMoiGiangController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ImportTKBMoiGiangController(ApplicationDbContext context)
        {
            _context = context;
        }
        private async Task<List<SelectListItem>> LoadHocKyList()
        {
            return await _context.HocKys
                .OrderByDescending(x => x.NamHoc)
                .ThenBy(x => x.TenHocKy)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.TenHocKy + " - " + x.NamHoc
                })
                .ToListAsync();
        }
        public async Task<IActionResult> Index()
        {
            var model = new ImportTKBMoiGiangViewModel
            {
                HocKyList = await LoadHocKyList()
            };

            return View(model);
        }

        private static string NormalizeMaNganh(string? value)
        {
            return (value ?? string.Empty).Trim().ToUpperInvariant();
        }

        private async Task<Dictionary<string, string>> BuildNganhLookupAsync()
        {
            return await _context.Nganhs
                .AsNoTracking()
                .Where(x => !string.IsNullOrWhiteSpace(x.MaNganh))
                .ToDictionaryAsync(
                    x => NormalizeMaNganh(x.MaNganh),
                    x => x.TenNganh ?? string.Empty
                );
        }
        public async Task<IActionResult> Import(ImportTKBMoiGiangViewModel model)
        {
            if (!model.HocKyId.HasValue)
            {
                TempData["Error"] = "Vui lòng chọn học kỳ.";
                return RedirectToAction(nameof(Index));
            }

            if (model.FileExcel == null || model.FileExcel.Length == 0)
            {
                TempData["Error"] = "Vui lòng chọn file Excel.";
                return RedirectToAction(nameof(Index));
            }

            var fileName = Path.GetFileName(model.FileExcel.FileName);
            var allRows = new List<TKBMoiGiangRowDto>();
            var errors = new List<string>();

            var nganhLookup = await BuildNganhLookupAsync();
            if (!nganhLookup.Any())
            {
                TempData["Error"] = "Danh mục ngành đang trống, không thể import.";
                return RedirectToAction(nameof(Index));
            }

            using var stream = new MemoryStream();
            await model.FileExcel.CopyToAsync(stream);
            stream.Position = 0;

            using var workbook = new XLWorkbook(stream);

            foreach (var worksheet in workbook.Worksheets)
            {
                var range = worksheet.RangeUsed();
                if (range == null) continue;

                string sheetName = worksheet.Name?.Trim() ?? string.Empty;
                string maNganh = NormalizeMaNganh(sheetName);

                if (string.IsNullOrWhiteSpace(maNganh))
                {
                    errors.Add("Có sheet không có tên ngành hợp lệ.");
                    continue;
                }

                if (!nganhLookup.TryGetValue(maNganh, out string tenNganh))
                {
                    errors.Add($"Sheet '{sheetName}' không khớp với mã ngành trong danh mục.");
                    continue;
                }

                var rows = range.RowsUsed().ToList();
                if (rows.Count <= 1) continue;

                var headerRow = rows.First();

                var headers = headerRow.Cells()
                    .Select((cell, index) => new
                    {
                        Index = index + 1,
                        Name = NormalizeColumnName(cell.GetValue<string>())
                    })
                    .Where(x => !string.IsNullOrWhiteSpace(x.Name))
                    .ToList();

                foreach (var row in rows.Skip(1))
                {
                    var dto = new TKBMoiGiangRowDto();

                    foreach (var header in headers)
                    {
                        dto.Columns[header.Name!] = GetCellValue(row.Cell(header.Index));
                    }

                    dto.Columns["SheetName"] = sheetName;
                    dto.Columns["FileName"] = fileName;
                    dto.Columns["MaNganh"] = maNganh;
                    dto.Columns["TenNganh"] = tenNganh;

                    var maMH = dto.Get("MaMH");
                    var nhomTo = dto.Get("NhomTo");
                    var tenHP = dto.Get("TeHP", "TenHP", "TenMH");

                    if (string.IsNullOrWhiteSpace(maMH) &&
                        string.IsNullOrWhiteSpace(nhomTo) &&
                        string.IsNullOrWhiteSpace(tenHP))
                    {
                        continue;
                    }

                    allRows.Add(dto);
                }
            }

            if (errors.Any())
            {
                TempData["Error"] = string.Join(" | ", errors);
                return RedirectToAction(nameof(Index));
            }

            var groupedData = allRows
                .GroupBy(x => new
                {
                    MaMH = x.Get("MaMH"),
                    NhomTo = x.Get("NhomTo"),
                    TenMH = x.Get("TeHP", "TenHP", "TenMH"),
                    MaNganh = x.Get("MaNganh"),
                    TenNganh = x.Get("TenNganh"),
                    SheetName = x.Get("SheetName")
                })
                .Select(g =>
                {
                    var first = g.First();

                    var danhSachGiangVien = g
                        .Select(x => new
                        {
                            MaNV = x.Get("MaNV"),
                            TenDayDuNV = x.Get("TenDayDuNV", "HoTenGV", "TenGV"),
                            Email = x.Get("DC_Eml1LLNV", "Email")
                        })
                        .Where(x => !string.IsNullOrWhiteSpace(x.MaNV))
                        .DistinctBy(x => x.MaNV)
                        .ToList();

                    var danhSachLichHoc = g
                        .Select(x => new
                        {
                            ThuKieuSo = x.Get("ThuKieuSo"),
                            TietBD = x.Get("TietBD"),
                            SoTiet = x.Get("SoTiet"),
                            GioHoc = x.Get("GioHoc"),
                            MaPH = x.Get("MaPH"),
                            TenPH = x.Get("TenPH"),
                            DSTuanHoc = x.Get("DSTuanHoc"),
                            NgayBD = x.Get("NgayBD"),
                            NgayKT = x.Get("NgayKT"),
                            TuanBD = x.Get("TuanBD"),
                            TuanKT = x.Get("TuanKT"),
                            TongTietTKB = x.Get("TONGTIETTKB", "TongTietTKB")
                        })
                        .ToList();

                    var tenLop = g
                        .Select(x => x.Get("TenLop"))
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Distinct()
                        .ToList();

                    return new ImportTKBMoiGiang
                    {
                        MaHocKy = model.HocKyId.Value,

                        MaMH = g.Key.MaMH,
                        TenMH = g.Key.TenMH,
                        NhomTo = g.Key.NhomTo,
                        TenLop = string.Join(", ", tenLop),

                        MaNganh = g.Key.MaNganh,
                        TenNganh = g.Key.TenNganh,

                        DanhSachGiangVienJson = JsonSerializer.Serialize(danhSachGiangVien),
                        DanhSachLichHocJson = JsonSerializer.Serialize(danhSachLichHoc),
                        DuLieuGocJson = JsonSerializer.Serialize(g.Select(x => x.Columns).ToList()),

                        SheetName = g.Key.SheetName,
                        FileName = fileName,
                        NgayImport = DateTime.Now,
                        DaXuLy = false
                    };
                })
                .ToList();

            if (groupedData.Any())
            {
                _context.ImportTKBMoiGiangs.AddRange(groupedData);
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = $"Import thành công {groupedData.Count} lớp học phần.";

            return RedirectToAction(nameof(KetQuaImport), new
            {
                maHocKy = model.HocKyId.Value.ToString(),
                fileName = fileName
            });
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Import(ImportTKBMoiGiangViewModel model)
        //{
        //    if (!model.HocKyId.HasValue)
        //    {
        //        TempData["Error"] = "Vui lòng chọn học kỳ.";
        //        return RedirectToAction(nameof(Index));
        //    }

        //    if (model.FileExcel == null || model.FileExcel.Length == 0)
        //    {
        //        TempData["Error"] = "Vui lòng chọn file Excel.";
        //        return RedirectToAction(nameof(Index));
        //    }

        //    var fileName = Path.GetFileName(model.FileExcel.FileName);
        //    var allRows = new List<TKBMoiGiangRowDto>();

        //    using var stream = new MemoryStream();
        //    await model.FileExcel.CopyToAsync(stream);
        //    stream.Position = 0;

        //    using var workbook = new XLWorkbook(stream);

        //    foreach (var worksheet in workbook.Worksheets)
        //    {
        //        var range = worksheet.RangeUsed();
        //        if (range == null) continue;

        //        var rows = range.RowsUsed().ToList();
        //        if (rows.Count <= 1) continue;

        //        var headerRow = rows.First();

        //        var headers = headerRow.Cells()
        //            .Select((cell, index) => new
        //            {
        //                Index = index + 1,
        //                Name = NormalizeColumnName(cell.GetValue<string>())
        //            })
        //            .Where(x => !string.IsNullOrWhiteSpace(x.Name))
        //            .ToList();

        //        foreach (var row in rows.Skip(1))
        //        {
        //            var dto = new TKBMoiGiangRowDto();

        //            foreach (var header in headers)
        //            {
        //                dto.Columns[header.Name!] = GetCellValue(row.Cell(header.Index));
        //            }

        //            dto.Columns["SheetName"] = worksheet.Name;
        //            dto.Columns["FileName"] = fileName;

        //            var maMH = dto.Get("MaMH");
        //            var nhomTo = dto.Get("NhomTo");
        //            var tenHP = dto.Get("TeHP", "TenHP", "TenMH");

        //            if (string.IsNullOrWhiteSpace(maMH) &&
        //                string.IsNullOrWhiteSpace(nhomTo) &&
        //                string.IsNullOrWhiteSpace(tenHP))
        //            {
        //                continue;
        //            }

        //            allRows.Add(dto);
        //        }
        //    }

        //    var groupedData = allRows
        //        .GroupBy(x => new
        //        {
        //            MaMH = x.Get("MaMH"),
        //            NhomTo = x.Get("NhomTo"),
        //            TenMH = x.Get("TeHP", "TenHP", "TenMH")
        //        })
        //        .Select(g =>
        //        {
        //            var first = g.First();

        //            var danhSachGiangVien = g
        //                .Select(x => new
        //                {
        //                    MaNV = x.Get("MaNV"),
        //                    TenDayDuNV = x.Get("TenDayDuNV", "HoTenGV", "TenGV"),
        //                    Email = x.Get("DC_Eml1LLNV", "Email")
        //                })
        //                .Where(x => !string.IsNullOrWhiteSpace(x.MaNV))
        //                .DistinctBy(x => x.MaNV)
        //                .ToList();

        //            var danhSachLichHoc = g
        //                .Select(x => new
        //                {
        //                    ThuKieuSo = x.Get("ThuKieuSo"),
        //                    TietBD = x.Get("TietBD"),
        //                    SoTiet = x.Get("SoTiet"),
        //                    GioHoc = x.Get("GioHoc"),
        //                    MaPH = x.Get("MaPH"),
        //                    TenPH = x.Get("TenPH"),
        //                    DSTuanHoc = x.Get("DSTuanHoc"),
        //                    NgayBD = x.Get("NgayBD"),
        //                    NgayKT = x.Get("NgayKT"),
        //                    TuanBD = x.Get("TuanBD"),
        //                    TuanKT = x.Get("TuanKT"),
        //                    TongTietTKB = x.Get("TONGTIETTKB", "TongTietTKB")
        //                })
        //                .ToList();

        //            var tenLop = g
        //                .Select(x => x.Get("TenLop"))
        //                .Where(x => !string.IsNullOrWhiteSpace(x))
        //                .Distinct()
        //                .ToList();

        //            return new ImportTKBMoiGiang
        //            {
        //                MaHocKy = model.HocKyId.Value.ToString(),

        //                MaMH = g.Key.MaMH,
        //                TenMH = g.Key.TenMH,
        //                NhomTo = g.Key.NhomTo,
        //                TenLop = string.Join(", ", tenLop),

        //                DanhSachGiangVienJson = JsonSerializer.Serialize(danhSachGiangVien),
        //                DanhSachLichHocJson = JsonSerializer.Serialize(danhSachLichHoc),
        //                DuLieuGocJson = JsonSerializer.Serialize(g.Select(x => x.Columns).ToList()),

        //                SheetName = first.Get("SheetName"),
        //                FileName = fileName,
        //                NgayImport = DateTime.Now,
        //                DaXuLy = false
        //            };
        //        })
        //        .ToList();

        //    if (groupedData.Any())
        //    {
        //        _context.ImportTKBMoiGiangs.AddRange(groupedData);
        //        await _context.SaveChangesAsync();
        //    }

        //    TempData["Success"] = $"Import thành công {groupedData.Count} lớp học phần.";

        //    return RedirectToAction(nameof(KetQuaImport), new
        //    {
        //        maHocKy = model.HocKyId.Value.ToString(),
        //        fileName = fileName
        //    });
        //}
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
        //    public async Task<IActionResult> KetQuaImport(string? maHocKy, string? fileName, string? sheetName)
        //    {
        //        var query = _context.ImportTKBMoiGiangs.AsQueryable();

        //        if (!string.IsNullOrWhiteSpace(maHocKy))
        //            query = query.Where(x => x.MaHocKy == maHocKy);

        //        if (!string.IsNullOrWhiteSpace(fileName))
        //            query = query.Where(x => x.FileName.Contains(fileName));

        //        if (!string.IsNullOrWhiteSpace(sheetName))
        //            query = query.Where(x => x.SheetName == sheetName);

        //        ViewBag.HocKyList = await LoadHocKyList(maHocKy);
        //        ViewBag.FileName = fileName;
        //        ViewBag.SheetName = sheetName;

        //        ViewBag.SheetList = await _context.ImportTKBMoiGiangs
        //            .Where(x => string.IsNullOrWhiteSpace(maHocKy) || x.MaHocKy == maHocKy)
        //            .Where(x => string.IsNullOrWhiteSpace(fileName) || x.FileName.Contains(fileName))
        //            .Select(x => x.SheetName)
        //            .Where(x => x != null && x != "")
        //            .Distinct()
        //            .OrderBy(x => x)
        //            .ToListAsync();

        //        var data = await query
        //            .OrderByDescending(x => x.SheetName)
        //            .ThenBy(x => x.MaMH)
        //            .ThenBy(x => x.NhomTo)
        //            .ThenBy(x => x.NgayImport)
        //            .ToListAsync();
        //        var hocKyDict = await _context.HocKys
        //.ToDictionaryAsync(x => x.Id.ToString(), x => x.TenHocKy + " - " + x.NamHoc);

        //        ViewBag.HocKyDict = hocKyDict;
        //        return View(data);
        //    }
        public async Task<IActionResult> KetQuaImport(
    int? maHocKy,
    string? fileName,
    string? sheetName,
    string? maMon,
    string? maGVPhanCong)
        {
            try
            {
                var query = _context.ImportTKBMoiGiangs.AsQueryable();

                if (maHocKy != null)
                    query = query.Where(x => x.MaHocKy == maHocKy);

                if (!string.IsNullOrWhiteSpace(fileName))
                    query = query.Where(x => x.FileName != null && x.FileName.Contains(fileName));

                if (!string.IsNullOrWhiteSpace(sheetName))
                    query = query.Where(x => x.SheetName == sheetName);

                if (!string.IsNullOrWhiteSpace(maMon))
                    query = query.Where(x => x.MaMH == maMon);

                ViewBag.HocKyList = await LoadHocKyList(maHocKy);
                ViewBag.FileName = fileName;
                ViewBag.SheetName = sheetName;
                ViewBag.MaMon = maMon;
                ViewBag.MaGVPhanCong = maGVPhanCong;

                ViewBag.SheetList = await _context.ImportTKBMoiGiangs
                    .Where(x => maHocKy == null || x.MaHocKy == maHocKy)
                    .Where(x => string.IsNullOrWhiteSpace(fileName) || (x.FileName != null && x.FileName.Contains(fileName)))
                    .Select(x => x.SheetName)
                    .Where(x => x != null && x != "")
                    .Distinct()
                    .OrderBy(x => x)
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



                var imports = await query
                    .OrderByDescending(x => x.SheetName)
                    .ThenBy(x => x.MaMH)
                    .ThenBy(x => x.NhomTo)
                    .ThenByDescending(x => x.NgayImport)
                    .ToListAsync();

                var hocKyDict = await _context.HocKys
                    .ToDictionaryAsync(
                        x => x.Id.ToString(),
                        x => x.TenHocKy + " - " + x.NamHoc
                    );

                var lopHocPhans = await _context.LopHocPhans
                    .Include(x => x.PhanCongGiangViens)
                        .ThenInclude(x => x.GiangVien)
                    .ToListAsync();


                var lopKeys = imports
    .Select(x => new
    {
        x.MaHocKy,
        x.MaMH,
        x.NhomTo
    })
    .ToList();

                var maGVPhanCongTrongLanImport = lopHocPhans
                    .Where(lhp => lopKeys.Any(k =>
                        k.MaHocKy == lhp.MaHocKy &&
                        k.MaMH == lhp.MaMH &&
                        k.NhomTo == lhp.NhomTo))
                    .SelectMany(lhp => lhp.PhanCongGiangViens)
                    .Where(pc => pc.GiangVien != null)
                    .Select(pc => pc.GiangVien.MaGV)
                    .Distinct()
                    .ToList();

                ViewBag.GiangVienList = lopHocPhans
                    .SelectMany(lhp => lhp.PhanCongGiangViens)
                    .Where(pc => pc.GiangVien != null)
                    .Where(pc => maGVPhanCongTrongLanImport.Contains(pc.GiangVien.MaGV))
                    .Select(pc => new SelectListItem
                    {
                        Value = pc.GiangVien.MaGV,
                        Text = pc.GiangVien.MaGV + " - " + pc.GiangVien.HoTen,
                        Selected = pc.GiangVien.MaGV == maGVPhanCong
                    })
                    .GroupBy(x => x.Value)
                    .Select(g => g.First())
                    .OrderBy(x => x.Text)
                    .ToList();
                var model = imports.Select(item =>
                {
                    var lichHoc = DeserializeJson<List<LichHocImportDto>>(item.DanhSachLichHocJson);

                    var capThu = string.Join(", ",
                        lichHoc
                            .Select(x => x.ThuKieuSo)
                            .Distinct());

                    var tietBD = string.Join(", ",
                        lichHoc
                            .Select(x => x.TietBD)
                            .Distinct());

                    var lopHocPhan = lopHocPhans.FirstOrDefault(x =>
                        x.MaHocKy == item.MaHocKy &&
                        x.MaMH == item.MaMH &&
                        x.NhomTo == item.NhomTo);

                    var gvPhanCongText = "";
                    var gvPhanCongMaList = new List<string>();

                    if (lopHocPhan != null && lopHocPhan.PhanCongGiangViens.Any())
                    {
                        gvPhanCongMaList = lopHocPhan.PhanCongGiangViens
                            .Where(pc => pc.GiangVien != null)
                            .Select(pc => pc.GiangVien.MaGV)
                            .Distinct()
                            .ToList();

                        gvPhanCongText = string.Join("<br/>",
                            lopHocPhan.PhanCongGiangViens
                                .Where(pc => pc.GiangVien != null)
                                .Select(pc =>
                                    $"{pc.GiangVien.MaGV} - {pc.GiangVien.HoTen} ({pc.VaiTro})"));
                    }

                    return new KetQuaImportMoiGiangVM
                    {
                        Id = item.Id,
                        MaHocKy = item.MaHocKy,
                        TenHocKy = item.MaHocKy != null && hocKyDict.ContainsKey(item.MaHocKy.ToString())
                            ? hocKyDict[item.MaHocKy.ToString()]
                            : item.MaHocKy.ToString(),

                        MaMH = item.MaMH,
                        TenMH = item.TenMH,
                        NhomTo = item.NhomTo,
                        TenLop = item.TenLop,
                        SheetName = item.SheetName,
                        TenNganh = item.TenNganh,
                        NgayImport = item.NgayImport,
                        DaXuLy = item.DaXuLy,

                        CapThu = capThu,
                        TietBatDau = tietBD,
                        GiangVienPhanCong = gvPhanCongText,
                        MaGiangVienPhanCongList = gvPhanCongMaList
                    };
                }).ToList();

                if (!string.IsNullOrWhiteSpace(maGVPhanCong))
                {
                    model = model
                        .Where(x => x.MaGiangVienPhanCongList.Contains(maGVPhanCong))
                        .ToList();
                }

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Không thể tải kết quả import: " + ex.Message;
                return View(new List<KetQuaImportMoiGiangVM>());
            }
        }
        private string NormalizeColumnName(string? name)
        {
            return string.IsNullOrWhiteSpace(name)
                ? string.Empty
                : name.Trim()
                      .Replace(" ", "")
                      .Replace("\n", "")
                      .Replace("\r", "");
        }

        private string? GetCellValue(IXLCell cell)
        {
            if (cell == null || cell.IsEmpty())
                return null;

            if (cell.DataType == XLDataType.DateTime)
                return cell.GetDateTime().ToString("dd/MM/yyyy");

            if (cell.DataType == XLDataType.Number)
            {
                var number = cell.GetDouble();

                if (number > 30000 && number < 60000)
                {
                    try
                    {
                        return DateTime.FromOADate(number).ToString("dd/MM/yyyy");
                    }
                    catch
                    {
                        return number.ToString();
                    }
                }

                return number % 1 == 0
                    ? ((int)number).ToString()
                    : number.ToString();
            }

            var value = cell.GetValue<string>()?.Trim();

            return string.IsNullOrWhiteSpace(value) ? null : value;
        }
        public async Task<IActionResult> Details(int id)
        {
            var import = await _context.ImportTKBMoiGiangs
                .FirstOrDefaultAsync(x => x.Id == id);

            if (import == null)
                return NotFound();

            var model = new ImportTKBMoiGiangDetailViewModel
            {
                Import = import,
                DanhSachGiangVien = DeserializeJson<List<GiangVienImportDto>>(import.DanhSachGiangVienJson),
                DanhSachLichHoc = DeserializeJson<List<LichHocImportDto>>(import.DanhSachLichHocJson).OrderBy(s => s.TenPH).ToList(),
                DuLieuGoc = DeserializeJson<List<Dictionary<string, string?>>>(import.DuLieuGocJson)
            };

            var lopHocPhan = await _context.LopHocPhans
                .Include(x => x.PhanCongGiangViens)
                    .ThenInclude(x => x.GiangVien)
                .FirstOrDefaultAsync(x =>
                    x.MaHocKy == import.MaHocKy &&
                    x.MaMH == import.MaMH &&
                    x.NhomTo == import.NhomTo);

            if (lopHocPhan != null)
            {
                model.DanhSachGiangVienDaPhanCong = lopHocPhan.PhanCongGiangViens
                    .Select(x => new GiangVienPhanCongDto
                    {
                        MaGiangVien = x.GiangVien.MaGV,
                        HoTen = x.GiangVien.HoTen,
                        VaiTro = x.VaiTro
                    })
                    .ToList();
            }

            return View(model);
        }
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XuLyImportSangLopHocPhan(int id)
        {
            var import = await _context.ImportTKBMoiGiangs
                .FirstOrDefaultAsync(x => x.Id == id);

            if (import == null)
                return NotFound();

            try
            {
                var danhSachGiangVien =
                    DeserializeJson<List<GiangVienImportDto>>(import.DanhSachGiangVienJson);

                var danhSachLichHoc =
                    DeserializeJson<List<LichHocImportDto>>(import.DanhSachLichHocJson);

                var duLieuGoc =
                    DeserializeJson<List<Dictionary<string, string?>>>(import.DuLieuGocJson);

                var lopHocPhan = await _context.LopHocPhans
                    .FirstOrDefaultAsync(x =>
                        x.MaHocKy == import.MaHocKy &&
                        x.MaMH == import.MaMH &&
                        x.NhomTo == import.NhomTo);

                if (lopHocPhan == null)
                {
                    var firstRow = duLieuGoc.FirstOrDefault();

                    var hocKy = await _context.HocKys
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == import.MaHocKy);

                    lopHocPhan = new LopHocPhan
                    {
                        MaHocKy = import.MaHocKy,
                        MaMH = import.MaMH,
                        TenMH = import.TenMH,
                        NhomTo = import.NhomTo,
                        TenLop = import.TenLop,

                        MaDotPhuLuc = XacDinhDotPhuLuc(
                            hocKy?.TenHocKy,
                            import.NhomTo),

                        SiSoDangKy = GetIntFromDict(firstRow, "SiSoDDK"),
                        TongSoSinhVien = GetIntFromDict(firstRow, "TongSoSV"),
                        NgayTao = DateTime.Now
                    };

                    _context.LopHocPhans.Add(lopHocPhan);
                    await _context.SaveChangesAsync();
                }

                foreach (var lich in danhSachLichHoc)
                {
                    int tbd = Convert.ToInt32(lich.TietBD);
                    int stc = Convert.ToInt32(lich.SoTiet);
                    var daCoLich = await _context.LichHocPhans.AnyAsync(x =>
                        x.LopHocPhanId == lopHocPhan.Id &&
                        x.ThuKieuSo == lich.ThuKieuSo &&
                        x.TietBD == tbd &&
                        x.SoTiet == stc &&
                        x.MaPH == lich.MaPH &&
                        x.DSTuanHoc == lich.DSTuanHoc);

                    if (!daCoLich)
                    {
                        _context.LichHocPhans.Add(new LichHocPhan
                        {
                            LopHocPhanId = lopHocPhan.Id,
                            ThuKieuSo = lich.ThuKieuSo,
                            TietBD = Convert.ToInt32(lich.TietBD),
                            SoTiet = Convert.ToInt32(lich.SoTiet),
                            GioHoc = lich.GioHoc,
                            MaPH = lich.MaPH,
                            TenPH = lich.TenPH,
                            DSTuanHoc = lich.DSTuanHoc,
                            NgayBD = lich.NgayBD,
                            NgayKT = lich.NgayKT,
                            TuanBD = lich.TuanBD,
                            TuanKT = lich.TuanKT,
                            TongTietTKB = Convert.ToInt32(lich.TongTietTKB)
                        });
                    }
                }

                foreach (var gvImport in danhSachGiangVien)
                {
                    if (string.IsNullOrWhiteSpace(gvImport.MaNV))
                        continue;

                    var giangVien = await _context.GiangViens
                        .FirstOrDefaultAsync(x => x.MaGV == gvImport.MaNV);

                    if (giangVien == null)
                    {
                        giangVien = new GiangVien
                        {
                            MaGV = gvImport.MaNV,
                            HoTen = gvImport.TenDayDuNV,
                            TrangThai = 1
                        };

                        _context.GiangViens.Add(giangVien);
                        await _context.SaveChangesAsync();
                    }

                    var daPhanCong = await _context.PhanCongGiangViens.AnyAsync(x =>
                        x.LopHocPhanId == lopHocPhan.Id &&
                        x.GiangVienId == giangVien.MaGV);

                    if (!daPhanCong)
                    {
                        _context.PhanCongGiangViens.Add(new PhanCongGiangVien
                        {
                            LopHocPhanId = lopHocPhan.Id,
                            GiangVienId = giangVien.MaGV,
                            VaiTro = XacDinhVaiTroGiangVien(gvImport.MaNV, duLieuGoc),
                            NgayPhanCong = DateTime.Now
                        });
                    }
                }

                import.DaXuLy = true;
                import.LoiXuLy = null;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Đã tạo lớp học phần, lịch học và phân công giảng viên.";
            }
            catch (Exception ex)
            {
                import.DaXuLy = false;
                import.LoiXuLy = ex.Message;

                await _context.SaveChangesAsync();

                TempData["Error"] = "Xử lý thất bại: " + ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }
        private int? GetIntFromDict(Dictionary<string, string?>? dict, string key)
        {
            if (dict == null)
                return null;

            if (!dict.TryGetValue(key, out var value))
                return null;

            if (int.TryParse(value, out var result))
                return result;

            return null;
        }

        private string XacDinhVaiTroGiangVien(
            string maNV,
            List<Dictionary<string, string?>> duLieuGoc)
        {
            var rows = duLieuGoc
                .Where(x =>
                    x.ContainsKey("MaNV") &&
                    x["MaNV"] == maNV)
                .ToList();

            var coLT = rows.Any(x =>
                x.ContainsKey("TenPH") &&
                x["TenPH"] != null &&
                x["TenPH"]!.Contains("LT", StringComparison.OrdinalIgnoreCase));

            var coTH = rows.Any(x =>
                x.ContainsKey("TenPH") &&
                x["TenPH"] != null &&
                (
                    x["TenPH"]!.Contains("TH", StringComparison.OrdinalIgnoreCase) ||
                    x["TenPH"]!.Contains("Máy tính", StringComparison.OrdinalIgnoreCase) ||
                    x["TenPH"]!.Contains("MT", StringComparison.OrdinalIgnoreCase) ||
                    x["TenPH"]!.Contains("Thực hành", StringComparison.OrdinalIgnoreCase)
                ));

            if (coLT && coTH)
                return "LT_TH";

            if (coLT)
                return "LT";

            if (coTH)
                return "TH";

            return "PhuTrach";
        }
        private int? XacDinhCaHoc(string? tietBD, string? soTiet)
        {
            if (!int.TryParse(tietBD, out var tiet))
                return null;

            if (!int.TryParse(soTiet, out var soTietInt))
                soTietInt = 1;

            // Tùy quy ước trường bạn
            // Ca 1: tiết 1-3
            // Ca 2: tiết 4-6
            // Ca 3: tiết 7-9
            // Ca 4: tiết 10-12

            if (tiet >= 1 && tiet <= 3)
                return 1;

            if (tiet >= 4 && tiet <= 6)
                return 2;

            if (tiet >= 7 && tiet <= 9)
                return 3;

            if (tiet >= 10 && tiet <= 12)
                return 4;

            return null;
        }
        public async Task<IActionResult> ChonGiangVien(int id)
        {
            var import = await _context.ImportTKBMoiGiangs
                .FirstOrDefaultAsync(x => x.Id == id);

            if (import == null)
                return NotFound();

            if (import.MaHocKy == null)
            {
                TempData["Error"] = "Dữ liệu import chưa có học kỳ.";
                return RedirectToAction(nameof(Details), new { id });
            }

            if (!int.TryParse(import.MaHocKy.ToString(), out int hocKyId))
            {
                TempData["Error"] = "Mã học kỳ trong dữ liệu import không hợp lệ.";
                return RedirectToAction(nameof(Details), new { id });
            }
            

            var danhSachLichHoc =
                DeserializeJson<List<LichHocImportDto>>(import.DanhSachLichHocJson);

            var coThucHanh = danhSachLichHoc.Any(x =>
                !string.IsNullOrWhiteSpace(x.TenPH) &&
                (
                    x.TenPH.Contains("TH", StringComparison.OrdinalIgnoreCase) ||
                    x.TenPH.Contains("MT", StringComparison.OrdinalIgnoreCase) ||
                    x.TenPH.Contains("Máy tính", StringComparison.OrdinalIgnoreCase) ||
                    x.TenPH.Contains("Thực hành", StringComparison.OrdinalIgnoreCase)
                ));

            var thuList = danhSachLichHoc
                .Select(x => x.ThuKieuSo)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();

            var caList = danhSachLichHoc
                .Select(x => XacDinhCaHoc(x.TietBD, x.SoTiet))
                .Where(x => x.HasValue)
                .Select(x => x!.Value)
                .Distinct()
                .ToList();

            var maGVTheoMon = await _context.DangKyMonDays
                .Where(x =>
                    x.MaHocKy == hocKyId &&
                    x.MaMon == import.MaMH)
                .Select(x => x.MaGV)
                .Distinct()
                .ToListAsync();

            var maGVTheoLich = await _context.DangKyLichDays
                .Include(x => x.CapThu)
                .Where(x =>
                    x.MaHocKy == hocKyId &&
                    maGVTheoMon.Contains(x.MaGV))
                .Where(x =>
                    thuList.Any(key => x.CapThu.MaCapThu.ToString().Contains(key)) &&
                    caList.Contains(x.CaHocId))
                .Select(x => x.MaGV)
                .Distinct()
                .ToListAsync();
            var lopHocPhanHienTai = await _context.LopHocPhans
                .FirstOrDefaultAsync(x =>
                    x.MaHocKy == import.MaHocKy &&
                    x.MaMH == import.MaMH &&
                    x.NhomTo == import.NhomTo);
            try
            {
                var phanCongCungHocKy = await _context.PhanCongGiangViens
                 .Include(x => x.GiangVien)
                 .Include(x => x.LopHocPhan)
                     .ThenInclude(x => x.LichHocPhans)
                 .Where(x =>
                     x.LopHocPhan.MaHocKy == import.MaHocKy &&
                     maGVTheoLich.Contains(x.GiangVien.MaGV))
                 .Where(x =>
                     lopHocPhanHienTai == null ||
                     x.LopHocPhanId != lopHocPhanHienTai.Id)
                 .ToListAsync();

                var maGVDaBiTrungLich = phanCongCungHocKy
                    .Where(pc => pc.LopHocPhan.LichHocPhans.Any(lh =>
                    {
                        var caHoc = XacDinhCaHoc(lh.TietBD.ToString(), lh.SoTiet.ToString());

                        return thuList.Contains(lh.ThuKieuSo) &&
                                caHoc.HasValue &&
                                caList.Contains(caHoc.Value);
                    }))
                    .Select(pc => pc.GiangVien.MaGV)
                    .Distinct()
                    .ToList();
                var maGVHopLe = maGVTheoLich
   .Where(maGV => !maGVDaBiTrungLich.Contains(maGV))
   .ToList();
                var giangVienList = await _context.GiangViens
        .Where(x => maGVHopLe.Contains(x.MaGV))
        .OrderBy(x => x.HoTen)
        .Select(x => new SelectListItem
        {
            Value = x.MaGV,
            Text = x.HoTen + " - " + x.MaGV
        })
        .ToListAsync();

                string? ghiChu = null;

                if (!maGVTheoMon.Any())
                {
                    ghiChu = "Chưa có giảng viên nào đăng ký dạy môn này trong học kỳ đã chọn.";
                }
                else if (!maGVTheoLich.Any())
                {
                    ghiChu = "Có giảng viên đăng ký môn này, nhưng chưa có giảng viên nào đăng ký lịch dạy trùng với lịch lớp.";
                }
                else if (!maGVHopLe.Any())
                {
                    ghiChu = "Các giảng viên phù hợp đã được phân công lớp khác trùng lịch trong học kỳ này.";
                }

                var model = new PhanCongImportViewModel
                {
                    ImportId = import.Id,
                    MaHocKy = import.MaHocKy,
                    MaMH = import.MaMH,
                    TenMH = import.TenMH,
                    NhomTo = import.NhomTo,
                    TenLop = import.TenLop,
                    CoThucHanh = coThucHanh,
                    GiangVienList = giangVienList,
                    GhiChuLocGiangVien = ghiChu
                };
                return View(model);
            }
            catch (Exception ex)
            {
                return View(import);
            }



        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChonGiangVien(PhanCongImportViewModel model)
        {
            var import = await _context.ImportTKBMoiGiangs
                .FirstOrDefaultAsync(x => x.Id == model.ImportId);

            if (import == null)
                return NotFound();

            if (model.GiangVienLyThuyetId == null)
            {
                TempData["Error"] = "Vui lòng chọn giảng viên lý thuyết.";
                return RedirectToAction(nameof(ChonGiangVien), new { id = model.ImportId });
            }
            var hocKy = await _context.HocKys
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == import.MaHocKy);
            var danhSachLichHoc =
                DeserializeJson<List<LichHocImportDto>>(import.DanhSachLichHocJson);

            var duLieuGoc =
                DeserializeJson<List<Dictionary<string, string?>>>(import.DuLieuGocJson);

            var firstRow = duLieuGoc.FirstOrDefault();

            var lopHocPhan = await _context.LopHocPhans
                .Include(x => x.LichHocPhans)
                .Include(x => x.PhanCongGiangViens)
                .FirstOrDefaultAsync(x =>
                    x.MaHocKy == import.MaHocKy &&
                    x.MaMH == import.MaMH &&
                    x.NhomTo == import.NhomTo);

            if (lopHocPhan == null)
            {
                lopHocPhan = new LopHocPhan
                {
                    MaHocKy = import.MaHocKy,
                    MaMH = import.MaMH,
                    NgayTao = DateTime.Now
                };

                _context.LopHocPhans.Add(lopHocPhan);
            }

            lopHocPhan.TenMH = import.TenMH;
            lopHocPhan.NhomTo = import.NhomTo;
            lopHocPhan.TenLop = import.TenLop;
            lopHocPhan.MaDotPhuLuc = XacDinhDotPhuLuc(
                            hocKy?.TenHocKy,
                            import.NhomTo);
            lopHocPhan.SiSoDangKy = GetIntFromDict(firstRow, "SiSoDDK");
            lopHocPhan.TongSoSinhVien = GetIntFromDict(firstRow, "TongSoSV");

            if (lopHocPhan.LichHocPhans.Any())
                _context.LichHocPhans.RemoveRange(lopHocPhan.LichHocPhans);

            if (lopHocPhan.PhanCongGiangViens.Any())
                _context.PhanCongGiangViens.RemoveRange(lopHocPhan.PhanCongGiangViens);

            foreach (var lich in danhSachLichHoc)
            {
                _context.LichHocPhans.Add(new LichHocPhan
                {
                    LopHocPhan = lopHocPhan,
                    ThuKieuSo = lich.ThuKieuSo,
                    TietBD = Convert.ToInt32(lich.TietBD),
                    SoTiet = Convert.ToInt32(lich.SoTiet),
                    GioHoc = lich.GioHoc,
                    MaPH = lich.MaPH,
                    TenPH = lich.TenPH,
                    DSTuanHoc = lich.DSTuanHoc,
                    NgayBD = lich.NgayBD,
                    NgayKT = lich.NgayKT,
                    TuanBD = lich.TuanBD,
                    TuanKT = lich.TuanKT,
                    TongTietTKB = Convert.ToInt32(lich.TongTietTKB)
                });
            }

            if (!model.CoThucHanh)
            {
                _context.PhanCongGiangViens.Add(new PhanCongGiangVien
                {
                    LopHocPhan = lopHocPhan,
                    GiangVienId = model.GiangVienLyThuyetId,
                    VaiTro = "LT",
                    NgayPhanCong = DateTime.Now
                });
            }
            else
            {
                if (model.GiangVienThucHanhId == null)
                {
                    TempData["Error"] = "Lớp có thực hành, vui lòng chọn giảng viên thực hành.";
                    return RedirectToAction(nameof(ChonGiangVien), new { id = model.ImportId });
                }

                if (model.GiangVienLyThuyetId == model.GiangVienThucHanhId)
                {
                    _context.PhanCongGiangViens.Add(new PhanCongGiangVien
                    {
                        LopHocPhan = lopHocPhan,
                        GiangVienId = model.GiangVienLyThuyetId,
                        VaiTro = "LT_TH",
                        NgayPhanCong = DateTime.Now
                    });
                }
                else
                {
                    _context.PhanCongGiangViens.Add(new PhanCongGiangVien
                    {
                        LopHocPhan = lopHocPhan,
                        GiangVienId = model.GiangVienLyThuyetId,
                        VaiTro = "LT",
                        NgayPhanCong = DateTime.Now
                    });

                    _context.PhanCongGiangViens.Add(new PhanCongGiangVien
                    {
                        LopHocPhan = lopHocPhan,
                        GiangVienId = model.GiangVienThucHanhId,
                        VaiTro = "TH",
                        NgayPhanCong = DateTime.Now
                    });
                }
            }

            import.DaXuLy = true;
            import.LoiXuLy = null;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã tạo/cập nhật lớp học phần và phân công giảng viên.";
            return RedirectToAction(nameof(Details), new { id = import.Id });
        }
        private string XacDinhDotPhuLuc(string? tenHocKy, string? nhomTo)
        {
            var maHocKyRutGon = LayMaHocKyRutGon(tenHocKy);

            // Học kỳ hè chỉ có 1 đợt
            if (maHocKyRutGon == "HKHE")
                return "HKHE";

            if (string.IsNullOrWhiteSpace(nhomTo))
                return maHocKyRutGon;

            var prefix = nhomTo.Trim().Substring(0, 1).ToUpper();

            return prefix switch
            {
                "A" => maHocKyRutGon + "A",
                "B" => maHocKyRutGon + "B",
                _ => maHocKyRutGon
            };
        }

        private string LayMaHocKyRutGon(string? tenHocKy)
        {
            if (string.IsNullOrWhiteSpace(tenHocKy))
                return "HK";

            var value = tenHocKy.Trim().ToUpper();

            if (value.Contains("HÈ") || value.Contains("HE"))
                return "HKHE";

            if (value.Contains("1"))
                return "HK1";

            if (value.Contains("2"))
                return "HK2";

            return "HK";
        }
    }
}
