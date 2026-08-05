using DMSFITUEF.Data;
using DMSFITUEF.Models.Academic;
using DMSFITUEF.Models.Profile;
using DMSFITUEF.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class DangKyMonDayController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DangKyMonDayController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Create()
        {
            try
            {
                var model = new DangKyMonDay();

                await LoadGiangVien();
                await LoadNganh();
                await LoadMonHoc(null, null);
                await LoadHocKy();

                ViewBag.SelectedMaNganh = "";

                return View(model);
            }
            catch
            {
                await LoadGiangVien();
                await LoadNganh();
                await LoadMonHoc(null, null);
                await LoadHocKy();
                ViewBag.SelectedMaNganh = "";

                return View(new DangKyMonDay());
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DangKyMonDay model, string? MaNganh)
        {
            try
            {
                model.MaGV = model.MaGV?.Trim() ?? string.Empty;
                model.MaMon = model.MaMon?.Trim() ?? string.Empty;
                model.GhiChu = model.GhiChu?.Trim() ?? string.Empty;

                bool giangVienExists = await _context.GiangViens.AnyAsync(x => x.MaGV == model.MaGV);
                if (!giangVienExists)
                {
                    ModelState.AddModelError("", "Giảng viên không tồn tại.");
                    await LoadGiangVien(model.MaGV);
                    await LoadNganh(MaNganh);
                    await LoadMonHoc(MaNganh, model.MaMon);
                    await LoadHocKy(model.MaHocKy);
                    ViewBag.SelectedMaNganh = MaNganh ?? "";
                    return View(model);
                }

                bool monHocExists = await _context.MonHocs.AnyAsync(x =>
                    x.MaMon == model.MaMon &&
                    x.MaNganh == MaNganh);
                bool hocKyExists = await _context.HocKys.AnyAsync(x => x.Id == model.MaHocKy);
                if (!hocKyExists)
                {
                    ModelState.AddModelError("", "Học kỳ không tồn tại.");
                    await LoadGiangVien(model.MaGV);
                    await LoadNganh(MaNganh);
                    await LoadMonHoc(MaNganh, model.MaMon);
                    await LoadHocKy(model.MaHocKy);
                    ViewBag.SelectedMaNganh = MaNganh ?? "";
                    return View(model);
                }
                if (!monHocExists)
                {
                    ModelState.AddModelError("", "Môn học không thuộc ngành đã chọn.");
                    await LoadGiangVien(model.MaGV);
                    await LoadNganh(MaNganh);
                    await LoadMonHoc(MaNganh, model.MaMon);
                    await LoadHocKy(model.MaHocKy);
                    ViewBag.SelectedMaNganh = MaNganh ?? "";
                    return View(model);
                }

                bool isDuplicate = await _context.DangKyMonDays.AnyAsync(x =>
                                                                     x.MaGV == model.MaGV &&
                                                                     x.MaMon == model.MaMon &&
                                                                     x.MaHocKy == model.MaHocKy);

                if (isDuplicate)
                {
                    ModelState.AddModelError("", "Đăng ký môn dạy đã tồn tại.");
                    await LoadGiangVien(model.MaGV);
                    await LoadNganh(MaNganh);
                    await LoadMonHoc(MaNganh, model.MaMon);
                    await LoadHocKy(model.MaHocKy);
                    ViewBag.SelectedMaNganh = MaNganh ?? "";
                    return View(model);
                }

                model.NgayTao = DateTime.Now;
                model.NgayCapNhat = DateTime.Now;

                _context.DangKyMonDays.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index), new
                {
                    MaHocKy = model.MaHocKy,
                    MaNganh = MaNganh,
                    MaGV = model.MaGV
                });
            }
            catch
            {
                ModelState.AddModelError("", "Lỗi thực hiện. Vui lòng thử lại sau!!!");
                await LoadGiangVien(model.MaGV);
                await LoadNganh(MaNganh);
                await LoadMonHoc(MaNganh, model.MaMon);
                await LoadHocKy(model.MaHocKy);
                ViewBag.SelectedMaNganh = MaNganh ?? "";
                return View(model);
            }
        }
        public async Task<IActionResult> Index(string? TuKhoa, string? MaGV, string? MaMon, string? MaNganh, int? MaHocKy, int? TrangThai, int page = 1)
        {
            try
            {
                const int pageSize = 10;

                var query = _context.DangKyMonDays
                    .Include(x => x.GiangVien)
                    .Include(x => x.MonHoc)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(TuKhoa))
                {
                    string keyword = TuKhoa.Trim();
                    query = query.Where(x =>
                        x.MaGV.Contains(keyword) ||
                        x.MaMon.Contains(keyword) ||
                        x.GhiChu.Contains(keyword) ||
                        (x.GiangVien != null && x.GiangVien.HoTen.Contains(keyword)) ||
                        (x.MonHoc != null && x.MonHoc.TenMon.Contains(keyword)));
                }

                if (!string.IsNullOrWhiteSpace(MaNganh))
                    query = query.Where(x => x.MonHoc.MaNganh == MaNganh);

                if (!string.IsNullOrWhiteSpace(MaGV))
                    query = query.Where(x => x.MaGV == MaGV);

                if (!string.IsNullOrWhiteSpace(MaMon))
                    query = query.Where(x => x.MaMon == MaMon);
                if (MaHocKy.HasValue)
                    query = query.Where(x => x.MaHocKy == MaHocKy.Value);
                if (TrangThai.HasValue)
                    query = query.Where(x => x.TrangThai == TrangThai.Value);

                var rawData = await query
                    .OrderBy(x => x.MaGV)
                    .ThenBy(x => x.MaMon)
                    .ToListAsync();

                var groupedData = rawData
                    .GroupBy(x => new
                    {
                        x.MaGV,
                        HoTen = x.GiangVien != null ? x.GiangVien.HoTen : "",
                        x.MaHocKy
                    })
                    //.GroupBy(x => new
                    //{
                    //    x.MaGV,
                    //    HoTen = x.GiangVien != null ? x.GiangVien.HoTen : ""
                    //})
                    .Select(g => new DangKyMonDayGiangVienIndexVM
                    {
                        MaGV = g.Key.MaGV,
                        HoTen = g.Key.HoTen,
                        MaHocKy = g.Key.MaHocKy,
                        DanhSachMonHoc = string.Join("<br/>",
                            g.Select(x => x.MaMon + (x.MonHoc != null ? " - " + x.MonHoc.TenMon : ""))
                             .Distinct()
                             .OrderBy(x => x)),
                        SoMon = g.Select(x => x.MaMon).Distinct().Count(),
                        SoDangKy = g.Count()
                    })
                    .OrderBy(x => x.MaGV)
                    .ToList();

                int totalRecord = groupedData.Count;

                var data = groupedData
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var dsNganh = await _context.Nganhs
                    .OrderBy(x => x.MaNganh)
                    .ToListAsync();

                var dsMonHocQuery = _context.MonHocs.AsQueryable();
                if (!string.IsNullOrWhiteSpace(MaNganh))
                    dsMonHocQuery = dsMonHocQuery.Where(x => x.MaNganh == MaNganh);

                var maGVQuery = _context.DangKyMonDays
                    .Include(x => x.MonHoc)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(MaNganh))
                    maGVQuery = maGVQuery.Where(x => x.MonHoc.MaNganh == MaNganh);

                var dsMaGV = await maGVQuery
                    .Select(x => x.MaGV)
                    .Distinct()
                    .ToListAsync();

                var dsGiangVien = await _context.GiangViens
                    .Where(x => dsMaGV.Contains(x.MaGV))
                    .OrderBy(x => x.MaGV)
                    .ToListAsync();

                ViewBag.TuKhoa = TuKhoa;
                ViewBag.MaGV = MaGV;
                ViewBag.MaMon = MaMon;
                ViewBag.MaNganh = MaNganh;
                ViewBag.TrangThai = TrangThai;
                ViewBag.TotalRecord = totalRecord;
                ViewBag.PageSize = pageSize;
                ViewBag.CurrentPage = page;
                ViewBag.MaHocKy = MaHocKy;
                await LoadHocKy(MaHocKy);
                ViewBag.DSNganh = dsNganh;
                ViewBag.DSGiangVien = dsGiangVien;
                ViewBag.DSMonHoc = await dsMonHocQuery
                    .OrderBy(x => x.MaMon)
                    .ToListAsync();

                return View(data);
            }
            catch
            {
                ViewBag.TuKhoa = TuKhoa;
                ViewBag.MaGV = MaGV;
                ViewBag.MaMon = MaMon;
                ViewBag.MaNganh = MaNganh;
                ViewBag.TrangThai = TrangThai;
                ViewBag.TotalRecord = 0;
                ViewBag.PageSize = 10;
                ViewBag.CurrentPage = 1;

                ViewBag.DSNganh = new List<Nganh>();
                ViewBag.DSGiangVien = new List<GiangVien>();
                ViewBag.DSMonHoc = new List<MonHoc>();
                ViewBag.MaHocKy = MaHocKy;
                ViewBag.DSHocKy = new SelectList(new List<object>());
                return View(new List<DangKyMonDayGiangVienIndexVM>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetChiTietByGiangVien(string maGV, string? maNganh, string? maMon, int? maHocKy, int? trangThai)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maGV))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Mã giảng viên không hợp lệ."
                    });
                }

                var query = _context.DangKyMonDays
                    .Include(x => x.GiangVien)
                    .Include(x => x.MonHoc)
                    .Where(x => x.MaGV == maGV)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(maNganh))
                    query = query.Where(x => x.MonHoc.MaNganh == maNganh);

                if (!string.IsNullOrWhiteSpace(maMon))
                    query = query.Where(x => x.MaMon == maMon);
                if (maHocKy.HasValue)
                    query = query.Where(x => x.MaHocKy == maHocKy.Value);
                if (trangThai.HasValue)
                    query = query.Where(x => x.TrangThai == trangThai.Value);

                var data = await query
                    .OrderBy(x => x.MaMon)
                    .Select(x => new
                    {
                        id = x.Id,
                        maMon = x.MaMon,
                        tenMon = x.MonHoc != null ? x.MonHoc.TenMon : "",
                        soNamKinhNghiem = x.SoNamKinhNghiem,
                        ghiChu = x.GhiChu,
                        trangThai = x.TrangThai,
                        trangThaiText = x.TrangThai == 1 ? "HOẠT ĐỘNG" : "TẠM NGƯNG",
                        trangThaiColor = x.TrangThai == 1 ? "#009688" : "darkred",
                        ngayCapNhat = x.NgayCapNhat.ToString("dd/MM/yyyy HH:mm"),
                        hoTen = x.GiangVien != null ? x.GiangVien.HoTen : ""
                    })
                    .ToListAsync();

                return Json(new
                {
                    success = true,
                    maGV = maGV,
                    hoTen = data.FirstOrDefault()?.hoTen ?? "",
                    items = data
                });
            }
            catch
            {
                return Json(new
                {
                    success = false,
                    message = "Không thể tải chi tiết đăng ký môn dạy."
                });
            }
        }


        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var dangKy = await _context.DangKyMonDays.FirstOrDefaultAsync(x => x.Id == id);
                if (dangKy == null) return NotFound();

                string selectedMaNganh = "";

                var monHoc = await _context.MonHocs
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.MaMon == dangKy.MaMon);

                if (monHoc != null)
                    selectedMaNganh = monHoc.MaNganh ?? "";

                await LoadGiangVien(dangKy.MaGV);
                await LoadNganh(selectedMaNganh);
                await LoadMonHoc(selectedMaNganh, dangKy.MaMon);
                await LoadHocKy(dangKy.MaHocKy);
                ViewBag.SelectedMaNganh = selectedMaNganh;

                return View(dangKy);
            }
            catch
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DangKyMonDay model, string? MaNganh)
        {
            try
            {
                model.MaGV = model.MaGV?.Trim() ?? string.Empty;
                model.MaMon = model.MaMon?.Trim() ?? string.Empty;
                model.GhiChu = model.GhiChu?.Trim() ?? string.Empty;

                var dangKy = await _context.DangKyMonDays.FirstOrDefaultAsync(x => x.Id == id);
                if (dangKy == null) return NotFound();

                bool giangVienExists = await _context.GiangViens.AnyAsync(x => x.MaGV == model.MaGV);
                if (!giangVienExists)
                {
                    ModelState.AddModelError("", "Giảng viên không tồn tại.");
                    model.Id = id;
                    await LoadGiangVien(model.MaGV);
                    await LoadNganh(MaNganh);
                    await LoadMonHoc(MaNganh, model.MaMon);
                    await LoadHocKy(model.MaHocKy);
                    ViewBag.SelectedMaNganh = MaNganh ?? "";
                    return View(model);
                }

                bool monHocExists = await _context.MonHocs.AnyAsync(x =>
                    x.MaMon == model.MaMon &&
                    x.MaNganh == MaNganh);

                if (!monHocExists)
                {
                    ModelState.AddModelError("", "Môn học không thuộc ngành đã chọn.");
                    model.Id = id;
                    await LoadGiangVien(model.MaGV);
                    await LoadNganh(MaNganh);
                    await LoadMonHoc(MaNganh, model.MaMon);
                    await LoadHocKy(model.MaHocKy);
                    ViewBag.SelectedMaNganh = MaNganh ?? "";
                    return View(model);
                }
                bool hocKyExists = await _context.HocKys.AnyAsync(x => x.Id == model.MaHocKy);
                if (!hocKyExists)
                {
                    ModelState.AddModelError("", "Học kỳ không tồn tại.");
                    model.Id = id;
                    await LoadGiangVien(model.MaGV);
                    await LoadNganh(MaNganh);
                    await LoadMonHoc(MaNganh, model.MaMon);
                    await LoadHocKy(model.MaHocKy);
                    ViewBag.SelectedMaNganh = MaNganh ?? "";
                    return View(model);
                }

                bool isDuplicate = await _context.DangKyMonDays.AnyAsync(x =>
                                                                         x.MaGV == model.MaGV &&
                                                                         x.MaMon == model.MaMon &&
                                                                         x.MaHocKy == model.MaHocKy && x.Id != model.Id);

                if (isDuplicate)
                {
                    ModelState.AddModelError("", "Đăng ký môn dạy đã tồn tại.");
                    model.Id = id;
                    await LoadGiangVien(model.MaGV);
                    await LoadNganh(MaNganh);
                    await LoadMonHoc(MaNganh, model.MaMon);
                    await LoadHocKy(model.MaHocKy);
                    ViewBag.SelectedMaNganh = MaNganh ?? "";
                    return View(model);
                }

                dangKy.MaGV = model.MaGV;
                dangKy.MaMon = model.MaMon;
                dangKy.SoNamKinhNghiem = model.SoNamKinhNghiem;
                dangKy.GhiChu = model.GhiChu;
                dangKy.TrangThai = model.TrangThai;
                dangKy.MaHocKy = model.MaHocKy;
                dangKy.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new
                {
                    MaHocKy = model.MaHocKy,
                    MaNganh = MaNganh,
                    MaGV = model.MaGV
                });
            }
            catch
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng thử lại sau!!!");
                model.Id = id;
                await LoadGiangVien(model.MaGV);
                await LoadNganh(MaNganh);
                await LoadMonHoc(MaNganh, model.MaMon);
                await LoadHocKy(model.MaHocKy);
                ViewBag.SelectedMaNganh = MaNganh ?? "";
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMonHocByFilter(string? maNganh)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maNganh))
                    return Json(new List<object>());

                var data = await _context.MonHocs
                    .Where(x => x.MaNganh == maNganh)
                    .OrderBy(x => x.MaMon)
                    .Select(x => new
                    {
                        value = x.MaMon,
                        text = x.MaMon + " - " + x.TenMon
                    })
                    .ToListAsync();

                return Json(data);
            }
            catch
            {
                return Json(new List<object>());
            }
        }

        private async Task LoadGiangVien(object? selectedValue = null)
        {
            var dsGiangVien = await _context.GiangViens
                .OrderBy(x => x.MaGV)
                .Select(x => new
                {
                    x.MaGV,
                    HienThi = x.MaGV + " - " + x.HoTen
                })
                .ToListAsync();

            ViewBag.DSGiangVien = new SelectList(dsGiangVien, "MaGV", "HienThi", selectedValue);
        }

        private async Task LoadNganh(object? selectedValue = null)
        {
            var dsNganh = await _context.Nganhs
                .OrderBy(x => x.MaNganh)
                .Select(x => new
                {
                    x.MaNganh,
                    HienThi = x.MaNganh + " - " + x.TenNganh
                })
                .ToListAsync();

            ViewBag.NganhList = new SelectList(dsNganh, "MaNganh", "HienThi", selectedValue);
        }

        private async Task LoadKhoa(object? selectedValue = null)
        {
            var dsKhoa = await _context.KhoaHocs
                .OrderBy(x => x.Id)
                .Select(x => new
                {
                    x.Id,
                    HienThi = x.Id + " - " + x.TenKhoa
                })
                .ToListAsync();

            ViewBag.KhoaList = new SelectList(dsKhoa, "Id", "HienThi", selectedValue);
        }
        private async Task LoadHocKy(object? selectedValue = null)
        {
            var dsHocKy = await _context.HocKys
                .OrderByDescending(x => x.Id)
                .Select(x => new
                {
                    x.Id,
                    HienThi = x.TenHocKy + " - " + x.NamHoc
                })
                .ToListAsync();

            ViewBag.DSHocKy = new SelectList(dsHocKy, "Id", "HienThi", selectedValue);
        }
        private async Task LoadMonHoc(string? maNganh = null, object? selectedValue = null)
        {
            var query = _context.MonHocs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(maNganh))
                query = query.Where(x => x.MaNganh == maNganh);


            var dsMonHoc = await query
                .OrderBy(x => x.MaMon)
                .Select(x => new
                {
                    x.MaMon,
                    HienThi = x.MaMon + " - " + x.TenMon
                })
                .ToListAsync();

            ViewBag.DSMonHoc = new SelectList(dsMonHoc, "MaMon", "HienThi", selectedValue);
        }
        [HttpGet]
        public async Task<IActionResult> GetFilterDataByNganh(string? maNganh)
        {
            try
            {
                var monHocQuery = _context.MonHocs
                  .Include(x => x.KhoaHoc)
                  .AsQueryable();
                var giangVienQuery = _context.GiangViens.AsQueryable();

                if (!string.IsNullOrWhiteSpace(maNganh))
                {
                    monHocQuery = monHocQuery.Where(x => x.MaNganh == maNganh);
                    giangVienQuery = giangVienQuery.Where(x => x.NganhId == maNganh);
                }

                var monHocs = await monHocQuery
                    .OrderByDescending(x => x.MaKhoa)
                    .Select(x => new
                    {
                        value = x.MaMon,
                        text = x.MaMon + " - " + x.TenMon +
       (x.KhoaHoc != null ? " - " + x.KhoaHoc.TenKhoa : "")
                    })
                    .ToListAsync();

                var giangViens = await giangVienQuery
                    .OrderBy(x => x.MaGV)
                    .Select(x => new
                    {
                        value = x.MaGV,
                        text = x.MaGV + " - " + x.HoTen
                    })
                    .ToListAsync();

                return Json(new
                {
                    monHocs,
                    giangViens
                });
            }
            catch
            {
                return Json(new
                {
                    monHocs = new List<object>(),
                    giangViens = new List<object>()
                });
            }
        }
    }
}