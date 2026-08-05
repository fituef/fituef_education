using DMSFITUEF.Data;
using DMSFITUEF.Models;
using DMSFITUEF.Models.Academic;
using DMSFITUEF.Models.Profile;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class GiangVienController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public GiangVienController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> Index(
            string? TuKhoa,
            string? NganhId,
            int? MaHocVi,
            string? UserId,
            int? TrangThai,
            int page = 1)
        {
            try
            {
                const int pageSize = 10;

                var query = _context.GiangViens
                    .Include(x => x.HocVi)
                    .Include(x => x.Nganh)
                    .Include(x => x.User)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(TuKhoa))
                {
                    string keyword = TuKhoa.Trim();
                    query = query.Where(x =>
                        x.MaGV.Contains(keyword) ||
                        x.HoTen.Contains(keyword) ||
                        (x.CCCD != null && x.CCCD.Contains(keyword)) ||
                        (x.SoTaiKhoan != null && x.SoTaiKhoan.Contains(keyword)) ||
                        (x.TenNganHang != null && x.TenNganHang.Contains(keyword)));
                }

                if (!string.IsNullOrWhiteSpace(NganhId))
                    query = query.Where(x => x.NganhId == NganhId);

                if (MaHocVi.HasValue)
                    query = query.Where(x => x.MaHocVi == MaHocVi);

                if (!string.IsNullOrWhiteSpace(UserId))
                    query = query.Where(x => x.UserId == UserId);

                if (TrangThai.HasValue)
                    query = query.Where(x => x.TrangThai == TrangThai.Value);

                int totalRecord = await query.CountAsync();

                var data = await query
                    .OrderBy(x => x.MaGV)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                ViewBag.TuKhoa = TuKhoa;
                ViewBag.NganhId = NganhId;
                ViewBag.MaHocVi = MaHocVi;
                ViewBag.UserId = UserId;
                ViewBag.TrangThai = TrangThai;
                ViewBag.TotalRecord = totalRecord;
                ViewBag.PageSize = pageSize;
                ViewBag.CurrentPage = page;

                ViewBag.DSNganh = await _context.Nganhs
                    .OrderBy(x => x.TenNganh)
                    .ToListAsync();

                ViewBag.DSHocVi = await _context.HocVis
                    .OrderBy(x => x.TenHocVi)
                    .ToListAsync();

                ViewBag.DSNguoiDung = await _context.Users
                    .OrderBy(x => x.UserName)
                    .ToListAsync();

                return View(data);
            }
            catch
            {
                ViewBag.TuKhoa = TuKhoa;
                ViewBag.NganhId = NganhId;
                ViewBag.MaHocVi = MaHocVi;
                ViewBag.UserId = UserId;
                ViewBag.TrangThai = TrangThai;
                ViewBag.TotalRecord = 0;
                ViewBag.PageSize = 10;
                ViewBag.CurrentPage = 1;

                ViewBag.DSNganh = new List<Nganh>();
                ViewBag.DSHocVi = new List<HocVi>();
                ViewBag.DSNguoiDung = new List<ApplicationUser>();

                return View(new List<GiangVien>());
            }
        }

        public IActionResult Create()
        {
            ViewBag.HocViList = new SelectList(_context.HocVis.OrderBy(x => x.TenHocVi), "MaHocVi", "TenHocVi");
            ViewBag.NganhList = new SelectList(_context.Nganhs.OrderBy(x => x.TenNganh), "MaNganh", "TenNganh");
            ViewBag.NguoiDungList = new SelectList(
                _context.Users.OrderBy(x => x.UserName).Select(x => new
                {
                    x.Id,
                    HienThi = x.UserName + (x.Email != null ? " - " + x.Email : "")
                }),
                "Id",
                "HienThi"
            );

            return View(new GiangVien());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            GiangVien model,
            IFormFile? HinhAnhFile,
            IFormFile? FileMinhChungHocViFile)
        {
            try
            {
                model.MaGV = model.MaGV?.Trim() ?? string.Empty;
                model.HoTen = model.HoTen?.Trim() ?? string.Empty;
                model.CCCD = model.CCCD?.Trim();
                model.SoTaiKhoan = model.SoTaiKhoan?.Trim();
                model.TenNganHang = model.TenNganHang?.Trim();
                model.ChiNhanh = model.ChiNhanh?.Trim();
                model.ChuyenNganhHocVi = model.ChuyenNganhHocVi?.Trim();
                model.NoiDaoTao = model.NoiDaoTao?.Trim();
                model.SoHopDong = model.SoHopDong?.Trim();
                model.NgayKyHopDong = model.NgayKyHopDong;

                if (string.IsNullOrWhiteSpace(model.MaGV))
                    ModelState.AddModelError("MaGV", "Vui lòng nhập mã giảng viên.");

                if (await _context.GiangViens.AnyAsync(x => x.MaGV == model.MaGV))
                    ModelState.AddModelError("MaGV", "Mã giảng viên đã tồn tại.");

                if (model.MaHocVi.HasValue)
                {
                    bool hocViExists = await _context.HocVis.AnyAsync(x => x.MaHocVi == model.MaHocVi.Value);
                    if (!hocViExists)
                        ModelState.AddModelError("MaHocVi", "Học vị không tồn tại.");
                }

                if (!string.IsNullOrWhiteSpace(model.NganhId))
                {
                    bool nganhExists = await _context.Nganhs.AnyAsync(x => x.MaNganh == model.NganhId);
                    if (!nganhExists)
                        ModelState.AddModelError("NganhId", "Ngành không tồn tại.");
                }

                if (!string.IsNullOrWhiteSpace(model.UserId))
                {
                    bool userExists = await _context.Users.AnyAsync(x => x.Id == model.UserId);
                    if (!userExists)
                        ModelState.AddModelError("UserId", "Tài khoản không tồn tại.");

                    bool duplicatedUser = await _context.GiangViens.AnyAsync(x => x.UserId == model.UserId);
                    if (duplicatedUser)
                        ModelState.AddModelError("UserId", "Tài khoản này đã được gắn với giảng viên khác.");
                }

                if (!ModelState.IsValid)
                {
                    await LoadHocVi(model.MaHocVi);
                    await LoadNganh(model.NganhId);
                    await LoadNguoiDung(model.UserId);
                    return View(model);
                }

                model.HinhAnh = await SaveFileAsync(HinhAnhFile, "uploads/giangviens/images");
                model.FileMinhChungHocVi = await SaveFileAsync(FileMinhChungHocViFile, "uploads/giangviens/minhchung");

                model.NgayTao = DateTime.Now;
                model.NgayCapNhat = DateTime.Now;
                if (model.TrangThai != 0) model.TrangThai = 1;

                _context.GiangViens.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Lỗi thực hiện. Vui lòng thử lại sau!!!");
                await LoadHocVi(model.MaHocVi);
                await LoadNganh(model.NganhId);
                await LoadNguoiDung(model.UserId);
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var model = await _context.GiangViens
                .FirstOrDefaultAsync(x => x.MaGV == id);

            if (model == null)
                return NotFound();

            ViewBag.HocViList = new SelectList(
                _context.HocVis.OrderBy(x => x.TenHocVi),
                "MaHocVi",
                "TenHocVi",
                model.MaHocVi
            );

            ViewBag.NganhList = new SelectList(
                _context.Nganhs.OrderBy(x => x.TenNganh),
                "MaNganh",
                "TenNganh",
                model.NganhId
            );

            var usedUserIds = await _context.GiangViens
                .Where(x => !string.IsNullOrWhiteSpace(x.UserId) && x.MaGV != model.MaGV)
                .Select(x => x.UserId!)
                .Distinct()
                .ToListAsync();

            ViewBag.NguoiDungList = new SelectList(
                _context.Users
                    .Where(x => !usedUserIds.Contains(x.Id) || x.Id == model.UserId)
                    .OrderBy(x => x.UserName)
                    .Select(x => new
                    {
                        x.Id,
                        HienThi = x.UserName + (x.Email != null ? " - " + x.Email : "")
                    }),
                "Id",
                "HienThi",
                model.UserId
            );

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, GiangVien model, IFormFile? HinhAnhFile, IFormFile? FileMinhChungHocViFile)
        {
            if (id != model.MaGV)
                return NotFound();

            try
            {
                var giangVien = await _context.GiangViens.FirstOrDefaultAsync(x => x.MaGV == id);
                if (giangVien == null)
                    return NotFound();

                model.MaGV = model.MaGV?.Trim() ?? string.Empty;
                model.HoTen = model.HoTen?.Trim() ?? string.Empty;
                model.CCCD = model.CCCD?.Trim();
                model.SoTaiKhoan = model.SoTaiKhoan?.Trim();
                model.TenNganHang = model.TenNganHang?.Trim();
                model.ChiNhanh = model.ChiNhanh?.Trim();
                model.ChuyenNganhHocVi = model.ChuyenNganhHocVi?.Trim();
                model.NoiDaoTao = model.NoiDaoTao?.Trim();
                model.SoHopDong = model.SoHopDong?.Trim();
                model.NgayKyHopDong = model.NgayKyHopDong;

                if (string.IsNullOrWhiteSpace(model.HoTen))
                    ModelState.AddModelError("HoTen", "Vui lòng nhập họ tên.");

                if (!string.IsNullOrWhiteSpace(model.NganhId))
                {
                    bool nganhExists = await _context.Nganhs.AnyAsync(x => x.MaNganh == model.NganhId);
                    if (!nganhExists)
                        ModelState.AddModelError("NganhId", "Ngành không tồn tại.");
                }

                if (model.MaHocVi.HasValue)
                {
                    bool hocViExists = await _context.HocVis.AnyAsync(x => x.MaHocVi == model.MaHocVi.Value);
                    if (!hocViExists)
                        ModelState.AddModelError("MaHocVi", "Học vị không tồn tại.");
                }

                if (!string.IsNullOrWhiteSpace(model.UserId))
                {
                    bool userExists = await _context.Users.AnyAsync(x => x.Id == model.UserId);
                    if (!userExists)
                        ModelState.AddModelError("UserId", "Tài khoản không tồn tại.");

                    bool duplicatedUser = await _context.GiangViens.AnyAsync(x => x.MaGV != id && x.UserId == model.UserId);
                    if (duplicatedUser)
                        ModelState.AddModelError("UserId", "Tài khoản này đã được gắn với giảng viên khác.");
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.HocViList = new SelectList(
                        _context.HocVis.OrderBy(x => x.TenHocVi),
                        "MaHocVi",
                        "TenHocVi",
                        model.MaHocVi
                    );

                    ViewBag.NganhList = new SelectList(
                        _context.Nganhs.OrderBy(x => x.TenNganh),
                        "MaNganh",
                        "TenNganh",
                        model.NganhId
                    );

                    var usedUserIdsInvalid = await _context.GiangViens
                        .Where(x => !string.IsNullOrWhiteSpace(x.UserId) && x.MaGV != id)
                        .Select(x => x.UserId!)
                        .Distinct()
                        .ToListAsync();

                    ViewBag.NguoiDungList = new SelectList(
                        _context.Users
                            .Where(x => !usedUserIdsInvalid.Contains(x.Id) || x.Id == model.UserId)
                            .OrderBy(x => x.UserName)
                            .Select(x => new
                            {
                                x.Id,
                                HienThi = x.UserName + (x.Email != null ? " - " + x.Email : "")
                            }),
                        "Id",
                        "HienThi",
                        model.UserId
                    );

                    if (string.IsNullOrWhiteSpace(model.HinhAnh))
                        model.HinhAnh = giangVien.HinhAnh;

                    if (string.IsNullOrWhiteSpace(model.FileMinhChungHocVi))
                        model.FileMinhChungHocVi = giangVien.FileMinhChungHocVi;

                    return View(model);
                }

                if (HinhAnhFile != null && HinhAnhFile.Length > 0)
                {
                    if (!string.IsNullOrWhiteSpace(giangVien.HinhAnh))
                    {
                        string oldImagePath = Path.Combine(_environment.WebRootPath, giangVien.HinhAnh.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
                        if (System.IO.File.Exists(oldImagePath))
                            System.IO.File.Delete(oldImagePath);
                    }

                    string imageFolder = Path.Combine(_environment.WebRootPath, "uploads/giangviens/images");
                    if (!Directory.Exists(imageFolder))
                        Directory.CreateDirectory(imageFolder);

                    string imageFileName = Guid.NewGuid() + Path.GetExtension(HinhAnhFile.FileName);
                    string imagePath = Path.Combine(imageFolder, imageFileName);

                    using (var stream = new FileStream(imagePath, FileMode.Create))
                    {
                        await HinhAnhFile.CopyToAsync(stream);
                    }

                    giangVien.HinhAnh = "/uploads/giangviens/images/" + imageFileName;
                }

                if (FileMinhChungHocViFile != null && FileMinhChungHocViFile.Length > 0)
                {
                    if (!string.IsNullOrWhiteSpace(giangVien.FileMinhChungHocVi))
                    {
                        string oldFilePath = Path.Combine(_environment.WebRootPath, giangVien.FileMinhChungHocVi.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
                        if (System.IO.File.Exists(oldFilePath))
                            System.IO.File.Delete(oldFilePath);
                    }

                    string fileFolder = Path.Combine(_environment.WebRootPath, "uploads/giangviens/minhchung");
                    if (!Directory.Exists(fileFolder))
                        Directory.CreateDirectory(fileFolder);

                    string fileName = Guid.NewGuid() + Path.GetExtension(FileMinhChungHocViFile.FileName);
                    string filePath = Path.Combine(fileFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await FileMinhChungHocViFile.CopyToAsync(stream);
                    }

                    giangVien.FileMinhChungHocVi = "/uploads/giangviens/minhchung/" + fileName;
                }

                giangVien.HoTen = model.HoTen;
                giangVien.CCCD = model.CCCD;
                giangVien.SoTaiKhoan = model.SoTaiKhoan;
                giangVien.TenNganHang = model.TenNganHang;
                giangVien.ChiNhanh = model.ChiNhanh;
                giangVien.MaHocVi = model.MaHocVi;
                giangVien.ChuyenNganhHocVi = model.ChuyenNganhHocVi;
                giangVien.NoiDaoTao = model.NoiDaoTao;
                giangVien.NamNhan = model.NamNhan;
                giangVien.UserId = model.UserId;
                giangVien.NganhId = model.NganhId;
                giangVien.TrangThai = model.TrangThai;
                giangVien.NgayCapNhat = DateTime.Now;
                giangVien.SoHopDong = model.SoHopDong;
                giangVien.NgayKyHopDong = model.NgayKyHopDong;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi. Vui lòng thử lại sau!!!");

                ViewBag.HocViList = new SelectList(
                    _context.HocVis.OrderBy(x => x.TenHocVi),
                    "MaHocVi",
                    "TenHocVi",
                    model.MaHocVi
                );

                ViewBag.NganhList = new SelectList(
                    _context.Nganhs.OrderBy(x => x.TenNganh),
                    "MaNganh",
                    "TenNganh",
                    model.NganhId
                );

                var usedUserIdsCatch = await _context.GiangViens
                    .Where(x => !string.IsNullOrWhiteSpace(x.UserId) && x.MaGV != id)
                    .Select(x => x.UserId!)
                    .Distinct()
                    .ToListAsync();

                ViewBag.NguoiDungList = new SelectList(
                    _context.Users
                        .Where(x => !usedUserIdsCatch.Contains(x.Id) || x.Id == model.UserId)
                        .OrderBy(x => x.UserName)
                        .Select(x => new
                        {
                            x.Id,
                            HienThi = x.UserName + (x.Email != null ? " - " + x.Email : "")
                        }),
                    "Id",
                    "HienThi",
                    model.UserId
                );

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id, int status)
        {
            try
            {
                var giangVien = await _context.GiangViens.FirstOrDefaultAsync(x => x.MaGV == id);
                if (giangVien == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy giảng viên."
                    });
                }

                giangVien.TrangThai = status;
                giangVien.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = status == 1
                        ? "Kích hoạt giảng viên thành công."
                        : "Tạm ngưng giảng viên thành công."
                });
            }
            catch
            {
                return Json(new
                {
                    success = false,
                    message = "Không thể cập nhật trạng thái giảng viên."
                });
            }
        }

        private async Task LoadHocVi(object? selectedValue = null)
        {
            var dsHocVi = await _context.HocVis
                .OrderBy(x => x.TenHocVi)
                .Select(x => new
                {
                    x.MaHocVi,
                    HienThi = x.TenHocVi
                })
                .ToListAsync();

            ViewBag.HocViList = new SelectList(dsHocVi, "MaHocVi", "HienThi", selectedValue);
        }

        private async Task LoadNganh(object? selectedValue = null)
        {
            var dsNganh = await _context.Nganhs
                .OrderBy(x => x.TenNganh)
                .Select(x => new
                {
                    x.MaNganh,
                    HienThi = x.TenNganh
                })
                .ToListAsync();

            ViewBag.NganhList = new SelectList(dsNganh, "Id", "HienThi", selectedValue);
        }

        private async Task LoadNguoiDung(object? selectedValue = null, string? currentMaGV = null)
        {
            var usedUserIdsQuery = _context.GiangViens
                .Where(x => !string.IsNullOrWhiteSpace(x.UserId));

            if (!string.IsNullOrWhiteSpace(currentMaGV))
                usedUserIdsQuery = usedUserIdsQuery.Where(x => x.MaGV != currentMaGV);

            var usedUserIds = await usedUserIdsQuery
                .Select(x => x.UserId!)
                .Distinct()
                .ToListAsync();

            var dsNguoiDung = await _context.Users
                .Where(x => !usedUserIds.Contains(x.Id) || x.Id == (string?)selectedValue)
                .OrderBy(x => x.UserName)
                .Select(x => new
                {
                    x.Id,
                    HienThi = x.UserName + (x.Email != null ? " - " + x.Email : "")
                })
                .ToListAsync();

            ViewBag.NguoiDungList = new SelectList(dsNguoiDung, "Id", "HienThi", selectedValue);
        }

        private async Task<string?> SaveFileAsync(IFormFile? file, string folder)
        {
            if (file == null || file.Length == 0) return null;

            string extension = Path.GetExtension(file.FileName);
            string fileName = $"{Guid.NewGuid()}{extension}";
            string uploadFolder = Path.Combine(_environment.WebRootPath, folder);

            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);

            string filePath = Path.Combine(uploadFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return "/" + folder.Replace("\\", "/") + "/" + fileName;
        }

        private void DeletePhysicalFile(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return;

            string fullPath = Path.Combine(_environment.WebRootPath, relativePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));

            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }
    }
}