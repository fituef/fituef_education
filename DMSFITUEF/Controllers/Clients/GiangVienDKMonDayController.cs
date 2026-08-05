using DMSFITUEF.Data;
using DMSFITUEF.Models;
using DMSFITUEF.Models.Academic;
using DMSFITUEF.Models.moigiang;
using DMSFITUEF.Models.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers.Clients
{
    [Authorize(Roles = "FACULTY_LECTURER,FACULTY_ADJUNCT_LECTURER")]
    [Route("giang-vien/dang-ky-mon-day")]
    public class GiangVienDKMonDayController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;


        private IActionResult RedirectToSystemError()
        {
            TempData["ErrorMessage"] = "Hệ thống đang gặp sự cố. Hãy truy cập lại sau.";
            return RedirectToAction("ThongBaoLoi", "Home");
        }
        private IActionResult ChuaDenDot()
        {
            TempData["ErrorMessage"] = "Chưa đến đợt đăng ký. Vui lòng quay lại sau!";
            TempData["NotAvalibale"] = "THÔNG BÁO";
            return RedirectToAction("ThongBaoLoi", "Home");
        }
        public GiangVienDKMonDayController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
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
        [HttpGet("danh-sach", Name = "gvdkmonday_danhsach")]
        public async Task<IActionResult> Index(string? TuKhoa, string? MaMon, string? MaNganh, int? MaHocKy, int? TrangThai, int page = 1)
        {
            var giangVien = await GetGiangVienDangNhap();

            if (giangVien == null)
            {
                TempData["Error"] = "Tài khoản chưa được liên kết với giảng viên.";
                return View(new List<DangKyMonDay>());
            }

            const int pageSize = 10;

            var dsMonDuocGan = _context.GiangVienMonHocs
                                .Where(x => x.MaGV == giangVien.MaGV && x.TrangThai == 1)
                                .Select(x => x.MaMon);


            var query = _context.DangKyMonDays
                .Include(x => x.MonHoc)
                .Include(x => x.MonHoc.Nganh)
                .Include(x => x.HocKy)
                .Include(x => x.GiangVien)
                .Where(x => x.MaGV == giangVien.MaGV && dsMonDuocGan.Contains(x.MaMon))
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(TuKhoa))
            {
                var keyword = TuKhoa.Trim();
                query = query.Where(x =>
                    x.MaMon.Contains(keyword) ||
                    x.GhiChu.Contains(keyword) ||
                    x.MonHoc.TenMon.Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(MaNganh))
                query = query.Where(x => x.MonHoc.MaNganh == MaNganh);

            if (!string.IsNullOrWhiteSpace(MaMon))
                query = query.Where(x => x.MaMon == MaMon);

            if (MaHocKy.HasValue)
                query = query.Where(x => x.MaHocKy == MaHocKy.Value);

            if (TrangThai.HasValue)
                query = query.Where(x => x.TrangThai == TrangThai.Value);

            var totalRecord = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.NgayCapNhat)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            await LoadCommonData(giangVien.MaGV, MaNganh, MaHocKy, MaMon, null, 0);

            ViewBag.GiangVien = giangVien;
            ViewBag.TuKhoa = TuKhoa;
            ViewBag.MaNganh = MaNganh;
            ViewBag.MaMon = MaMon;
            ViewBag.MaHocKy = MaHocKy;
            ViewBag.TrangThai = TrangThai;
            ViewBag.TotalRecord = totalRecord;
            ViewBag.PageSize = pageSize;
            ViewBag.CurrentPage = page;

            return View(data);
        }
        [HttpGet("dang-ky")]
        public async Task<IActionResult> Create()
        {
            DotMoiGiang dotmoigiang = _context.DotMoiGiangs.Where(s => s.TrangThai == 1 && s.IsActive == true).FirstOrDefault();
            if (dotmoigiang == null)
            {
                return ChuaDenDot();
            }
            var giangVien = await GetGiangVienDangNhap();

            if (giangVien == null)
            {
                TempData["Error"] = "Tài khoản chưa được liên kết với giảng viên.";
                return RedirectToAction(nameof(Index));
            }

            var model = new DangKyMonDay
            {
                MaGV = giangVien.MaGV,
                TrangThai = 1
            };

            await LoadCommonData(giangVien.MaGV, null, null, null, null, 1);

            ViewBag.GiangVien = giangVien;
            ViewBag.SelectedMaNganh = "";

            return View(model);
        }
        [HttpPost("dang-ky")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DangKyMonDay model, string? MaNganh, List<string> MaMons)
        {
            try
            {
                DotMoiGiang dotmoigiang = _context.DotMoiGiangs.Where(s => s.TrangThai == 1 && s.IsActive == true).FirstOrDefault();
                if (dotmoigiang == null)
                {
                    return ChuaDenDot();
                }
                var giangVien = await GetGiangVienDangNhap();

                if (giangVien == null)
                {
                    TempData["Error"] = "Tài khoản chưa được liên kết với giảng viên.";
                    return RedirectToAction(nameof(Index));
                }

                model.MaGV = giangVien.MaGV;
                model.GhiChu = model.GhiChu?.Trim() ?? "";

                MaMons = MaMons?
                            .Where(x => !string.IsNullOrWhiteSpace(x))
                            .Distinct()
                            .ToList() ?? new List<string>();

                if (string.IsNullOrWhiteSpace(MaNganh))
                    ModelState.AddModelError("", "Vui lòng chọn ngành.");

                if (!MaMons.Any())
                    ModelState.AddModelError("", "Vui lòng chọn ít nhất một môn học.");

                if (!await _context.HocKys.AnyAsync(x => x.Id == model.MaHocKy))
                    ModelState.AddModelError("", "Học kỳ không tồn tại.");

                // Danh sách môn được gán
                var monDuocGan = await _context.GiangVienMonHocs
                    .Where(x =>
                        x.MaGV == giangVien.MaGV &&
                        x.MaNganh == MaNganh &&
                        x.TrangThai == 1)
                    .Select(x => x.MaMon)
                    .ToListAsync();

                if (MaMons.Any(x => !monDuocGan.Contains(x)))
                    ModelState.AddModelError("", "Có môn học không thuộc ngành đã chọn.");

                // Kiểm tra trùng
                var monDaDangKy = await _context.DangKyMonDays
                    .Where(x =>
                        x.MaGV == giangVien.MaGV &&
                        x.MaHocKy == model.MaHocKy &&
                        MaMons.Contains(x.MaMon))
                    .Select(x => x.MaMon + "-" + x.MonHoc.TenMon)
                    .ToListAsync();

                if (monDaDangKy.Any())
                {
                    ModelState.AddModelError("",
                        $"Các môn sau đã đăng ký: {string.Join(", ", monDaDangKy)}");
                    await LoadCommonData(giangVien.MaGV, null, null, null, null, 1);

                    ViewBag.GiangVien = giangVien;
                    ViewBag.SelectedMaNganh = "";
                    return View(model);
                }

                var now = DateTime.Now;

                foreach (var maMon in MaMons)
                {
                    _context.DangKyMonDays.Add(new DangKyMonDay
                    {
                        MaGV = giangVien.MaGV,
                        MaMon = maMon,
                        MaHocKy = model.MaHocKy,
                        SoNamKinhNghiem = model.SoNamKinhNghiem,
                        GhiChu = model.GhiChu,
                        TrangThai = model.TrangThai,
                        NgayTao = now,
                        NgayCapNhat = now
                    });
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = "Đăng ký môn dạy thành công.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return RedirectToSystemError();
            }
        }

        [HttpGet("cap-nhat/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var dotMoiGiang = await _context.DotMoiGiangs
                    .FirstOrDefaultAsync(x => x.TrangThai == 1 && x.IsActive == true);

                if (dotMoiGiang == null)
                    return ChuaDenDot();

                var giangVien = await GetGiangVienDangNhap();

                if (giangVien == null)
                {
                    TempData["Error"] = "Tài khoản chưa được liên kết với giảng viên.";
                    return RedirectToAction(nameof(Index));
                }

                var dangKy = await _context.DangKyMonDays
                    .Include(x => x.MonHoc)
                    .FirstOrDefaultAsync(x => x.Id == id && x.MaGV == giangVien.MaGV);

                if (dangKy == null)
                    return NotFound();

                string selectedMaNganh = dangKy.MonHoc?.MaNganh ?? "";

                await LoadEditData(
                    giangVien.MaGV,
                    selectedMaNganh,
                    dangKy.MaHocKy,
                    dangKy.MaMon,
                    dangKy.Id
                );

                bool daDuocPhanCong = await _context.PhanCongGiangViens.AnyAsync(x =>
                    x.GiangVienId == dangKy.MaGV &&
                    x.LopHocPhan.MaMH == dangKy.MaMon &&
                    x.LopHocPhan.MaHocKy == dangKy.MaHocKy);

                ViewBag.GiangVien = giangVien;
                ViewBag.SelectedMaNganh = selectedMaNganh;
                ViewBag.DaDuocPhanCong = daDuocPhanCong;

                return View(dangKy);
            }
            catch
            {
                return RedirectToSystemError();
            }
        }

        [HttpPost("cap-nhat/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DangKyMonDay model, string? MaNganh)
        {
            try
            {
                var dotMoiGiang = await _context.DotMoiGiangs
                    .FirstOrDefaultAsync(x => x.TrangThai == 1 && x.IsActive == true);

                if (dotMoiGiang == null)
                    return ChuaDenDot();

                var giangVien = await GetGiangVienDangNhap();

                if (giangVien == null)
                {
                    TempData["Error"] = "Tài khoản chưa được liên kết với giảng viên.";
                    return RedirectToAction(nameof(Index));
                }

                var dangKy = await _context.DangKyMonDays
                    .FirstOrDefaultAsync(x => x.Id == id && x.MaGV == giangVien.MaGV);

                if (dangKy == null)
                    return NotFound();

                bool daDuocPhanCong = await _context.PhanCongGiangViens.AnyAsync(x =>
                    x.GiangVienId == dangKy.MaGV &&
                    x.LopHocPhan.MaMH == dangKy.MaMon &&
                    x.LopHocPhan.MaHocKy == dangKy.MaHocKy);

                if (daDuocPhanCong)
                {
                    ModelState.AddModelError("", "Không thể cập nhật vì môn dạy này đã được phân công.");
                }

                model.MaGV = giangVien.MaGV;
                model.MaMon = model.MaMon?.Trim() ?? "";
                model.GhiChu = model.GhiChu?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(MaNganh))
                    ModelState.AddModelError("", "Vui lòng chọn ngành.");

                if (string.IsNullOrWhiteSpace(model.MaMon))
                    ModelState.AddModelError("", "Vui lòng chọn môn học.");

                if (!await _context.HocKys.AnyAsync(x => x.Id == model.MaHocKy))
                    ModelState.AddModelError("", "Học kỳ không tồn tại.");

                bool monDuocGan = await _context.GiangVienMonHocs.AnyAsync(x =>
                    x.MaGV == giangVien.MaGV &&
                    x.MaNganh == MaNganh &&
                    x.MaMon == model.MaMon &&
                    x.TrangThai == 1);

                if (!monDuocGan)
                    ModelState.AddModelError("", "Môn học không thuộc danh sách môn được phân công.");

                bool isDuplicate = await _context.DangKyMonDays.AnyAsync(x =>
                    x.Id != id &&
                    x.MaGV == giangVien.MaGV &&
                    x.MaHocKy == model.MaHocKy &&
                    x.MaMon == model.MaMon);

                if (isDuplicate)
                    ModelState.AddModelError("", "Bạn đã đăng ký môn này trong học kỳ đã chọn.");


                dangKy.MaHocKy = model.MaHocKy;
                dangKy.MaMon = model.MaMon;
                dangKy.SoNamKinhNghiem = model.SoNamKinhNghiem;
                dangKy.TrangThai = model.TrangThai;
                dangKy.GhiChu = model.GhiChu;
                dangKy.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Cập nhật đăng ký môn dạy thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToSystemError();
            }
        }
        private async Task LoadEditData(
    string maGV,
    string? selectedMaNganh,
    int? selectedMaHocKy,
    string? selectedMaMon,
    int? currentId)
        {
            var dsHocKy = await _context.HocKys
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new
                {
                    x.Id,
                    HienThi = x.TenHocKy + " - " + x.NamHoc
                })
                .ToListAsync();

            ViewBag.DSHocKy = new SelectList(dsHocKy, "Id", "HienThi", selectedMaHocKy);

            var dsNganh = await _context.GiangVienNganhs
                .Where(x => x.MaGV == maGV && x.TrangThai == 1)
                .Join(_context.Nganhs,
                    gvN => gvN.MaNganh,
                    n => n.MaNganh,
                    (gvN, n) => new
                    {
                        n.MaNganh,
                        HienThi = n.MaNganh + " - " + n.TenNganh
                    })
                .Distinct()
                .OrderBy(x => x.MaNganh)
                .ToListAsync();

            ViewBag.NganhList = new SelectList(dsNganh, "MaNganh", "HienThi", selectedMaNganh);

            var dsMonHoc = new List<object>();

            if (!string.IsNullOrWhiteSpace(selectedMaNganh) && selectedMaHocKy.HasValue)
            {
                var monDaDangKyKhac = await _context.DangKyMonDays
                    .Where(x =>
                        x.MaGV == maGV &&
                        x.MaHocKy == selectedMaHocKy.Value &&
                        x.Id != currentId)
                    .Select(x => x.MaMon)
                    .ToListAsync();

                dsMonHoc = await _context.GiangVienMonHocs
                    .Where(x =>
                        x.MaGV == maGV &&
                        x.MaNganh == selectedMaNganh &&
                        x.TrangThai == 1 &&
                        (
                            x.MaMon == selectedMaMon ||
                            !monDaDangKyKhac.Contains(x.MaMon)
                        ))
                    .Join(_context.MonHocs,
                        gvmh => gvmh.MaMon,
                        mh => mh.MaMon,
                        (gvmh, mh) => new
                        {
                            mh.MaMon,
                            HienThi = mh.MaMon + " - " + mh.TenMon
                        })
                    .Distinct()
                    .OrderBy(x => x.MaMon)
                    .Cast<object>()
                    .ToListAsync();
            }

            ViewBag.DSMonHoc = new SelectList(dsMonHoc, "MaMon", "HienThi", selectedMaMon);
        }

        [HttpGet("lay-mon-hoc-edit")]
        public async Task<IActionResult> GetMonHocEdit(string? maNganh, int? maHocKy, int id)
        {
            var giangVien = await GetGiangVienDangNhap();

            if (giangVien == null || string.IsNullOrWhiteSpace(maNganh) || !maHocKy.HasValue)
                return Json(new List<object>());

            var current = await _context.DangKyMonDays
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.MaGV == giangVien.MaGV);

            if (current == null)
                return Json(new List<object>());

            var monDaDangKyKhac = await _context.DangKyMonDays
                .AsNoTracking()
                .Where(x =>
                    x.MaGV == giangVien.MaGV &&
                    x.MaHocKy == maHocKy.Value &&
                    x.Id != id)
                .Select(x => x.MaMon)
                .ToListAsync();

            var data = await _context.GiangVienMonHocs
                .AsNoTracking()
                .Where(x =>
                    x.MaGV == giangVien.MaGV &&
                    x.MaNganh == maNganh &&
                    x.TrangThai == 1)
                .Join(_context.MonHocs,
                    gvmh => gvmh.MaMon,
                    mh => mh.MaMon,
                    (gvmh, mh) => new
                    {
                        value = mh.MaMon,
                        text = mh.MaMon + " - " + mh.TenMon
                    })
                .Where(x =>
                    x.value == current.MaMon ||
                    !monDaDangKyKhac.Contains(x.value))
                .Distinct()
                .OrderBy(x => x.value)
                .ToListAsync();

            return Json(data);
        }

        [HttpGet("lay-mon-hoc")]
        public async Task<IActionResult> GetMonHocByFilter(string? maNganh)
        {
            var giangVien = await GetGiangVienDangNhap();

            DotMoiGiang dotmoigiang = _context.DotMoiGiangs.Where(s => s.TrangThai == 1 && s.IsActive == true).FirstOrDefault();
            if (dotmoigiang == null)
                dotmoigiang = new DotMoiGiang();


            if (giangVien == null)
                return Json(new List<object>());

            var query = _context.GiangVienMonHocs
                .Where(x => x.MaGV == giangVien.MaGV && x.TrangThai == 1 && x.MaNganh == maNganh);


            List<string> list = new List<string>();
            list = _context.DangKyMonDays.Where(s => s.MaGV == giangVien.MaGV && s.MaHocKy == dotmoigiang.MaHocKy).Select(s => s.MaMon).ToList();

            var data = await query
                .Join(_context.MonHocs,
                    gvmh => gvmh.MaMon,
                    mh => mh.MaMon,
                    (gvmh, mh) => new
                    {
                        value = mh.MaMon,
                        text = mh.MaMon + " - " + mh.TenMon
                    })
                .Distinct().Where(s => !list.Contains(s.value))
                .OrderBy(x => x.value)
                .ToListAsync();

            return Json(data);
        }
        [HttpGet("lay-mon-hoc-index")]
        public async Task<IActionResult> GetMonHocByFilter2(string? maNganh)
        {
            var giangVien = await GetGiangVienDangNhap();

            DotMoiGiang dotmoigiang = _context.DotMoiGiangs.Where(s => s.TrangThai == 1 && s.IsActive == true).FirstOrDefault();
            if (dotmoigiang == null)
                dotmoigiang = new DotMoiGiang();


            if (giangVien == null)
                return Json(new List<object>());

            var query = _context.GiangVienMonHocs
                .Where(x => x.MaGV == giangVien.MaGV && x.TrangThai == 1 && x.MaNganh == maNganh);


            List<string> list = new List<string>();
            list = _context.DangKyMonDays.Where(s => s.MaGV == giangVien.MaGV && s.MaHocKy == dotmoigiang.MaHocKy).Select(s => s.MaMon).ToList();

            var data = await query
                .Join(_context.MonHocs,
                    gvmh => gvmh.MaMon,
                    mh => mh.MaMon,
                    (gvmh, mh) => new
                    {
                        value = mh.MaMon,
                        text = mh.MaMon + " - " + mh.TenMon
                    })
                .Distinct()
                .OrderBy(x => x.value)
                .ToListAsync();

            return Json(data);
        }

        private async Task LoadCommonData(
    string maGV,
    string? maNganh,
    int? maHocKy,
    string? maMon,
    List<string>? selectedMaMons = null, int? type = 0)
        {
            var dsNganh = await _context.GiangVienNganhs
                .Where(x => x.MaGV == maGV && x.TrangThai == 1)
                .Join(_context.Nganhs,
                    gvN => gvN.MaNganh,
                    n => n.MaNganh,
                    (gvN, n) => new
                    {
                        n.MaNganh,
                        HienThi = n.MaNganh + " - " + n.TenNganh
                    })
                .Distinct()
                .OrderBy(x => x.MaNganh)
                .ToListAsync();

            ViewBag.NganhList = new SelectList(
                dsNganh,
                "MaNganh",
                "HienThi",
                maNganh
            );
            DotMoiGiang dotmoigiang = _context.DotMoiGiangs.Where(s => s.TrangThai == 1 && s.IsActive == true).FirstOrDefault();
            if (dotmoigiang == null)
                dotmoigiang = new DotMoiGiang();

            ViewBag.DSHocKy = new SelectList(
                await _context.HocKys
                    .OrderByDescending(x => x.Id)
                    .Select(x => new
                    {
                        x.Id,
                        HienThi = x.TenHocKy + " - " + x.NamHoc
                    }).Where(s => s.Id == dotmoigiang.MaHocKy || type == 0)
                    .ToListAsync(),
                "Id",
                "HienThi",
                maHocKy
            );

            List<string> list = new List<string>();
            list = _context.DangKyMonDays.Where(s => s.MaGV == maGV && s.MaHocKy == dotmoigiang.MaHocKy).Select(s => s.MaMon).ToList();

            var monHocQuery = _context.GiangVienMonHocs
                .Where(x => x.MaGV == maGV && x.TrangThai == 1 && x.MaNganh == maNganh);

            var dsMonHoc = await monHocQuery
                .Join(_context.MonHocs,
                    gvmh => gvmh.MaMon,
                    mh => mh.MaMon,
                    (gvmh, mh) => new
                    {
                        mh.MaMon,
                        HienThi = mh.MaMon + " - " + mh.TenMon
                    }).Where(s => !list.Contains(s.MaMon) || type==0)
                .Distinct()
                .OrderBy(x => x.MaMon)
                .ToListAsync();

            ViewBag.DSMonHoc = new SelectList(
                dsMonHoc,
                "MaMon",
                "HienThi",
                maMon
            );
        }
        [HttpPost("xoa/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var giangVien = await GetGiangVienDangNhap();

                if (giangVien == null)
                    return Unauthorized();

                var dangKy = await _context.DangKyMonDays
                    .FirstOrDefaultAsync(x => x.Id == id && x.MaGV == giangVien.MaGV);

                if (dangKy == null)
                    return NotFound();

                bool daDuocPhanCong = await _context.PhanCongGiangViens.AnyAsync(x =>
                   x.GiangVienId == dangKy.MaGV &&
                   x.LopHocPhan.MaMH == dangKy.MaMon &&
                   x.LopHocPhan.MaHocKy == dangKy.MaHocKy);

                if (daDuocPhanCong)
                {
                    TempData["Error"] = "Không thể xóa vì môn dạy này đã được phân công.";
                    return RedirectToAction(nameof(Edit), new { id });
                }

                _context.DangKyMonDays.Remove(dangKy);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Xóa đăng ký môn dạy thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToSystemError();
            }
        }
    }
}