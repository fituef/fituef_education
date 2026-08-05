using DMSFITUEF.Models.moigiang;
using DMSFITUEF.Models.phuluchopdong;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using DMSFITUEF.Models.Profile;

namespace DMSFITUEF.Data
{
    public sealed class PlhdExportService
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public PlhdExportService(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        private static List<LichHocPhan> GetLichHocPhanTheoVaiTro(
    IEnumerable<LichHocPhan> lichHocPhans,
    string vaiTro)
        {
            var list = lichHocPhans.ToList();

            if (string.Equals(vaiTro, "LT", StringComparison.OrdinalIgnoreCase))
            {
                return list
                    .Where(x => GetLoaiTiet(x.TenPH) == "LT")
                    .ToList();
            }

            if (string.Equals(vaiTro, "TH", StringComparison.OrdinalIgnoreCase))
            {
                return list
                    .Where(x => GetLoaiTiet(x.TenPH) == "TH")
                    .ToList();
            }

            if (string.Equals(vaiTro, "LT_TH", StringComparison.OrdinalIgnoreCase))
            {
                return list
                    .Where(x =>
                        GetLoaiTiet(x.TenPH) == "LT" ||
                        GetLoaiTiet(x.TenPH) == "TH")
                    .ToList();
            }

            return list;
        }

        public async Task<string> ExportManyByGiangVienAsync(
            int maHocKy, string maDotPhuLuc,
            string templatePath,
            string outputRoot, string? maGV = null)
        {
            Directory.CreateDirectory(outputRoot);

            var hocKy = await _db.HocKys
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == maHocKy);

            var phanCongs = await _db.PhanCongGiangViens
                .AsNoTracking()
                .Include(x => x.GiangVien)
                    .ThenInclude(x => x.HocVi)
                .Include(x => x.LopHocPhan)
                    .ThenInclude(x => x.LichHocPhans)
                .Where(x =>
                    x.GiangVienId != null &&
                    x.LopHocPhanId != null &&
                    x.LopHocPhan != null &&
                    x.GiangVien != null &&
                    x.LopHocPhan.MaHocKy == maHocKy &&
                    x.LopHocPhan.MaDotPhuLuc == maDotPhuLuc)
                .ToListAsync();
            if (!string.IsNullOrWhiteSpace(maGV))
            {
                phanCongs = phanCongs.Where(x => x.GiangVien!.MaGV == maGV).ToList();
            }
            var groups = phanCongs
                .Where(x => x.GiangVien != null && x.LopHocPhan != null && x.GiangVien.NgayKyHopDong !=null)
                .GroupBy(x => new
                {
                    MaGV = x.GiangVien!.MaGV ?? "",
                    SoHopDong = x.GiangVien!.SoHopDong ?? "",
                    NgayKyHopDong = x.GiangVien!.NgayKyHopDong.Value.ToString("dd/MM/yyyy") ?? "",
                    HoTen = x.GiangVien.HoTen ?? "",
                    HocHamHocVi = x.GiangVien.HocVi != null
                        ? x.GiangVien.HocVi.TenHocVi
                        : ""
                })
                .Where(g => !string.IsNullOrWhiteSpace(g.Key.MaGV));

            foreach (var gvGroup in groups)
            {
                var rows = gvGroup
                .Where(x => x.LopHocPhan != null)
                .GroupBy(x => new
                {
                    MaMH = x.LopHocPhan!.MaMH ?? "",
                    TenMH = x.LopHocPhan.TenMH ?? "",
                    NhomTo = x.LopHocPhan.NhomTo ?? "",
                    TenLop = x.LopHocPhan.TenLop ?? ""
                })
                .Select((g, index) =>
                {
                    var lop = g.FirstOrDefault(x => x.LopHocPhan != null)?.LopHocPhan;

                    if (lop == null)
                        return null;

                    var vaiTro = g.First().VaiTro ?? "";

                    var lichHocPhans = GetLichHocPhanTheoVaiTro(
                        lop.LichHocPhans ?? new List<LichHocPhan>(),
                        vaiTro);

                    var tietLT = lichHocPhans
                        .Where(x => GetLoaiTiet(x.TenPH) == "LT")
                        .Sum(x => GetSoTiet(x));

                    var tietTH = lichHocPhans
                        .Where(x => GetLoaiTiet(x.TenPH) == "TH" || GetLoaiTiet(x.TenPH) == "Máy tính")
                        .Sum(x => GetSoTiet(x));

                    var tietKhac = lichHocPhans
                        .Where(x => GetLoaiTiet(x.TenPH) == "Khac")
                        .Sum(x => GetSoTiet(x));

                    return new PlhdCourseRow
                    {
                        STT = index + 1,
                        TenHocPhan = lop.TenMH ?? "",
                        MaHocPhan = lop.MaMH ?? "",
                        MaLopHocPhan = lop.NhomTo ?? lop.TenLop ?? "",
                        SoLuongSinhVien = lop.TongSoSinhVien ?? lop.SiSoDangKy ?? 0,
                        TietLT = tietLT,
                        TietTH = tietTH,
                        TietKhac = tietKhac,
                        ThoiGianGiangDay = FormatThoiGian(lichHocPhans)
                    };
                })
                .Where(x => x != null)
                .Select(x => x!)
                .ToList();
                DotMoiGiang itemmg = new DotMoiGiang();
                itemmg = _db.DotMoiGiangs.Where(x => x.MaHocKy == maHocKy && x.IsActive == true).FirstOrDefault();
                var model = new PlhdDocumentModel
                {
                    SoPhuLuc = itemmg.SoPhuLuc,
                    VietTatDonVi = itemmg.TenDVVietTat,
                    MaHocKy = maDotPhuLuc +"-" + hocKy?.NamHoc,
                    NgayLap = DateTime.Today,
                    SoHopDong = gvGroup.Key.SoHopDong,
                    NgayHopDong = gvGroup.Key.NgayKyHopDong,
                    HoTenGiangVien = gvGroup.Key.HoTen ?? "",
                    HocHamHocVi = gvGroup.Key.HocHamHocVi ?? "",
                    HanNopDeThi = itemmg.NgayNopDeThi.Value.ToString("dd/MM/yyyy"),
                    TruongDonViMoiGiang = itemmg.TruongDonVi,
                    HieuTruong = itemmg.HieuTruong,
                    Rows = rows
                };

                var fileName = $"PLHD_{maDotPhuLuc}_{SafeFileName(gvGroup.Key.MaGV+"-"+gvGroup.Key.HoTen)}.docx";
                var docxPath = Path.Combine(outputRoot, fileName);

                File.Copy(templatePath, docxPath, true);

                FillTemplate(docxPath, model);
            }

            return outputRoot;
        }

        private static string GetLoaiTiet(string? tenHP)
        {
            if (string.IsNullOrWhiteSpace(tenHP))
                return "Khac";

            var value = tenHP.Trim().ToUpper();

            if (value.Contains("LT")|| value.Contains("HỘI HỌA") || value.Contains("PD"))
                return "LT";

            if (value.Contains("TH") || value.Contains("MÁY TÍNH"))
                return "TH";

            return "Khac";
        }

        private static int GetSoTiet(LichHocPhan row)
        {
            return row.TongTietTKB ?? row.TongTietTKB.Value;
        }


        private static void FillTemplate(string docxPath, PlhdDocumentModel model)
        {
            using var doc = WordprocessingDocument.Open(docxPath, true);
            var body = doc.MainDocumentPart!.Document.Body!;

            FillCourseRows(body, model.Rows);

            ReplaceText(body, new Dictionary<string, string>
            {
                ["{{SoPhuLuc}}"] = model.SoPhuLuc?.ToString() ?? "",
                ["{{VietTatDonVi}}"] = model.VietTatDonVi ?? "",
                ["{{MaHocKy}}"] = model.MaHocKy,
                ["{{NgayLap_Ngay}}"] = model.NgayLap.Day.ToString("00"),
                ["{{NgayLap_Thang}}"] = model.NgayLap.Month.ToString("00"),
                ["{{NgayLap_Nam}}"] = model.NgayLap.Year.ToString(),
                ["{{SoHopDong}}"] = model.SoHopDong,
                ["{{NgayHopDong}}"] = model.NgayHopDong,
                ["{{HoTenGiangVien}}"] = model.HoTenGiangVien,
                ["{{HocHamHocVi}}"] = model.HocHamHocVi,
                ["{{HanNopDeThi}}"] = model.HanNopDeThi,
                ["{{TongCong_TongTiet}}"] = model.Rows.Sum(x => x.TongTiet).ToString(),
                ["{{TongCong_TietLT}}"] = model.Rows.Sum(x => x.TietLT).ToString(),
                ["{{TongCong_TietTH}}"] = model.Rows.Sum(x => x.TietTH).ToString(),
                ["{{TongCong_TietKhac}}"] = model.Rows.Sum(x => x.TietKhac).ToString(),
                ["{{TruongDonViMoiGiang}}"] = model.TruongDonViMoiGiang,
                ["{{HieuTruong}}"] = model.HieuTruong
            });

            doc.MainDocumentPart.Document.Save();
        }
        private static string FormatThoiGian(IEnumerable<LichHocPhan> lichHocPhans)
        {
            var dates = lichHocPhans
                .Select(x => new
                {
                    NgayBD = ParseDate(x.NgayBD),
                    NgayKT = ParseDate(x.NgayKT)
                })
                .Where(x => x.NgayBD.HasValue && x.NgayKT.HasValue)
                .ToList();

            if (!dates.Any())
                return "Từ .../.../.... đến .../.../....";

            var bd = dates.Min(x => x.NgayBD!.Value);
            var kt = dates.Max(x => x.NgayKT!.Value);

            return $"Từ {bd:dd/MM/yyyy} đến {kt:dd/MM/yyyy}";
        }
        private static DateTime? ParseDate(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            var formats = new[]
            {
        "dd/MM/yyyy",
        "d/M/yyyy",
        "dd-MM-yyyy",
        "d-M-yyyy",
        "yyyy-MM-dd",
        "MM/dd/yyyy",
        "M/d/yyyy"
    };

            if (DateTime.TryParseExact(
                value.Trim(),
                formats,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out var date))
            {
                return date;
            }

            if (DateTime.TryParse(value, out date))
                return date;

            return null;
        }
        private static void FillCourseRows(Body body, List<PlhdCourseRow> rows)
        {
            var templateRow = body.Descendants<TableRow>()
                .FirstOrDefault(r => r.InnerText.Contains("{{STT}}"));

            if (templateRow == null)
                return;

            foreach (var item in rows)
            {
                var newRow = (TableRow)templateRow.CloneNode(true);

                ReplaceText(newRow, new Dictionary<string, string>
                {
                    ["{{STT}}"] = item.STT.ToString(),
                    ["{{TenHocPhan}}"] = item.TenHocPhan,
                    ["{{MaHocPhan}}"] = item.MaHocPhan,
                    ["{{MaLopHocPhan}}"] = item.MaLopHocPhan,
                    ["{{SoLuongSinhVien}}"] = item.SoLuongSinhVien.ToString(),
                    ["{{TongTiet}}"] = item.TongTiet.ToString(),
                    ["{{TietLT}}"] = item.TietLT.ToString(),
                    ["{{TietTH}}"] = item.TietTH.ToString(),
                    ["{{TietKhac}}"] = item.TietKhac.ToString(),
                    ["{{ThoiGianGiangDay}}"] = item.ThoiGianGiangDay
                });

                templateRow.Parent!.InsertBefore(newRow, templateRow);
            }

            templateRow.Remove();
        }

        private static void ReplaceText(OpenXmlElement root, Dictionary<string, string> map)
        {
            foreach (var text in root.Descendants<Text>())
            {
                foreach (var kv in map)
                {
                    if (text.Text.Contains(kv.Key))
                        text.Text = text.Text.Replace(kv.Key, kv.Value ?? "");
                }
            }
        }

        private static void ConvertDocxToPdf(string docxPath, string outputDir)
        {
            var soffice = OperatingSystem.IsWindows()
                ? "soffice.exe"
                : "libreoffice";

            var psi = new ProcessStartInfo
            {
                FileName = soffice,
                Arguments = $"--headless --convert-to pdf --outdir \"{outputDir}\" \"{docxPath}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var p = Process.Start(psi)!;
            p.WaitForExit();

            if (p.ExitCode != 0)
                throw new InvalidOperationException($"Convert PDF failed: {p.StandardError.ReadToEnd()}");
        }

        private static string SafeFileName(string value)
        {
            foreach (var c in Path.GetInvalidFileNameChars())
                value = value.Replace(c, '_');

            return value;
        }
    }
}