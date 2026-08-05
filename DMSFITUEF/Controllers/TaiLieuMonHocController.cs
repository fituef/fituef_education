using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DMSFITUEF.Data;
using DMSFITUEF.Models.Academic;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.RegularExpressions;

namespace DMSFITUEF.Controllers
{
    public class TaiLieuMonHocController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TaiLieuMonHocController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
    string? TuKhoa,
    int? IdKhoaHoc,
    string? MaMon,
    int? NguonGoc,
     int? MaLoaiTaiLieu,
    int? TrangThai,
    int page = 1)
        {
            const int pageSize = 10;

            var query = _context.TaiLieuMonHocs
                                .Include(x => x.MonHoc)
                                    .ThenInclude(m => m.KhoaHoc)
                                .Include(x => x.LoaiTaiLieu)
                                .AsQueryable();

            // 🔎 Filter theo khóa
            if (IdKhoaHoc.HasValue)
                query = query.Where(x => x.MonHoc.MaKhoa == IdKhoaHoc);

            // 📘 Filter theo môn
            if (!string.IsNullOrEmpty(MaMon))
                query = query.Where(x => x.MaMon == MaMon);

            // 🔍 Từ khóa
            if (!string.IsNullOrWhiteSpace(TuKhoa))
            {
                TuKhoa = TuKhoa.Trim();
                query = query.Where(x =>
                    x.TenTaiLieu.Contains(TuKhoa) ||
                    x.MonHoc.TenMon.Contains(TuKhoa));
            }
            if (MaLoaiTaiLieu.HasValue)
                query = query.Where(x => x.MaLoaiTaiLieu == MaLoaiTaiLieu); // 🔥 FILTER
            if (NguonGoc.HasValue)
                query = query.Where(x => x.NguonGoc == NguonGoc);

            if (TrangThai.HasValue)
                query = query.Where(x => x.TrangThai == TrangThai);

            int totalRecord = await query.CountAsync();
            int totalPage = (int)Math.Ceiling(totalRecord / (double)pageSize);

            if (page < 1) page = 1;
            if (totalPage > 0 && page > totalPage) page = totalPage;

            var data = await query
                .OrderByDescending(x => x.TenTaiLieu)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // ViewBag
            ViewBag.TuKhoa = TuKhoa;
            ViewBag.IdKhoaHoc = IdKhoaHoc;
            ViewBag.MaMon = MaMon;
            ViewBag.MaLoaiTaiLieu = MaLoaiTaiLieu; // 🔥
            ViewBag.NguonGoc = NguonGoc;
            ViewBag.TrangThai = TrangThai;
            ViewBag.TotalRecord = totalRecord;
            ViewBag.PageSize = pageSize;
            ViewBag.CurrentPage = page;

            // Load khóa
            ViewBag.ListKhoaHoc = await _context.KhoaHocs
                                                 .Where(x => x.TrangThai == 1)
                                                 .OrderByDescending(x => x.TenKhoa)
                                                 .ToListAsync();

            // Load môn theo khóa nếu có
            if (IdKhoaHoc.HasValue)
            {
                ViewBag.ListMon = await _context.MonHocs
                                                .Where(x => x.MaKhoa == IdKhoaHoc && x.TrangThai == 1)
                                                .OrderBy(x => x.TenMon)
                                                .ToListAsync();
            }
            else
            {
                ViewBag.ListMon = new List<MonHoc>();
            }
            ViewBag.ListLoaiTaiLieu = await _context.LoaiTaiLieus
                                            .Where(x => x.TrangThai == 1)
                                            .OrderBy(x => x.TenLoai)
                                            .ToListAsync();

            return View(data);
        }
        [HttpGet]
        public async Task<IActionResult> GetMonByKhoa(int idKhoa)
        {
            var data = await _context.MonHocs
                .Where(x => x.MaKhoa == idKhoa && x.TrangThai == 1)
                .Select(x => new { x.Id,x.MaMon, x.TenMon })
                .ToListAsync();

            return Json(data);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TangLuotXem(int id)
        {
            try
            {
                var item = await _context.TaiLieuMonHocs
                                         .FirstOrDefaultAsync(x => x.Id == id);

                if (item == null)
                    return Json(new { success = false });

                item.SoLuotXem += 1;
                item.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    view = item.SoLuotXem
                });
            }
            catch
            {
                return Json(new { success = false });
            }
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.KhoaHocList = new SelectList(
                await _context.KhoaHocs
                              .Where(x => x.TrangThai == 1)
                              .OrderByDescending(x => x.TenKhoa)
                              .ToListAsync(),
                "Id",
                "TenKhoa");

            ViewBag.LoaiList = new SelectList(
                await _context.LoaiTaiLieus
                              .Where(x => x.TrangThai == 1)
                              .OrderBy(x => x.TenLoai)
                              .ToListAsync(),
                "Id",
                "TenLoai");

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
    TaiLieuMonHoc model,
    string MaKhoa,
    IFormFile? UploadFile)
        {
            try
            {
                // 🔥 VALIDATE file hoặc link
                if ((UploadFile == null || UploadFile.Length == 0)
                    && string.IsNullOrWhiteSpace(model.DuongDan))
                {
                    ModelState.AddModelError("",
                        "Phải upload file hoặc nhập link.");
                    ViewBag.KhoaHocList = new SelectList(
               await _context.KhoaHocs
                             .Where(x => x.TrangThai == 1)
                             .OrderByDescending(x => x.TenKhoa)
                             .ToListAsync(),
               "Id",
               "TenKhoa", MaKhoa);
                    ViewBag.LoaiList = new SelectList(
                   await _context.LoaiTaiLieus
                                 .Where(x => x.TrangThai == 1)
                                 .OrderBy(x => x.TenLoai)
                                 .ToListAsync(),
                   "Id",
                   "TenLoai", model.MaLoaiTaiLieu);
                    return View(model);
                }


                // 🔥 CHECK DUPLICATE
                bool isExist = await _context.TaiLieuMonHocs
                    .AnyAsync(x =>
                        x.MaMon == model.MaMon &&
                        x.TenTaiLieu.Trim().ToLower()
                        == model.TenTaiLieu.Trim().ToLower());

                if (isExist)
                {
                    ModelState.AddModelError("",
                        "Tài liệu đã tồn tại trong môn.");
                    ViewBag.KhoaHocList = new SelectList(
               await _context.KhoaHocs
                             .Where(x => x.TrangThai == 1)
                             .OrderByDescending(x => x.TenKhoa)
                             .ToListAsync(),
               "Id",
               "TenKhoa", MaKhoa);
                    ViewBag.LoaiList = new SelectList(
                   await _context.LoaiTaiLieus
                                 .Where(x => x.TrangThai == 1)
                                 .OrderBy(x => x.TenLoai)
                                 .ToListAsync(),
                   "Id",
                   "TenLoai", model.MaLoaiTaiLieu);
                    return View(model);
                }

                // 🔥 XỬ LÝ UPLOAD FILE
                if (UploadFile != null && UploadFile.Length > 0)
                {
                    var mon = await _context.MonHocs
                        .Include(x => x.KhoaHoc)
                        .FirstOrDefaultAsync(x => x.MaMon == model.MaMon);

                    string maKhoa = mon?.MaKhoa.ToString() ?? "Unknown";
                    string maMon = model.MaMon;

                    string tenFile = Path.GetFileNameWithoutExtension(UploadFile.FileName);
                    tenFile = RemoveVietnameseTone(tenFile);
                    tenFile = Regex.Replace(tenFile, @"[^a-zA-Z0-9_]", "_");

                    string ngay = DateTime.Now.ToString("ddMMyyyy");

                    string extension = Path.GetExtension(UploadFile.FileName);

                    string fileName =
                        $"{maKhoa}_{maMon}_{tenFile}_{ngay}{extension}";

                    string folderPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/uploads/tailieu");

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string filePath = Path.Combine(folderPath, fileName);

                    // 🔥 Nếu trùng tên → thêm random suffix
                    if (System.IO.File.Exists(filePath))
                    {
                        fileName =
                            $"{maKhoa}_{maMon}_{tenFile}_{ngay}_{Guid.NewGuid().ToString().Substring(0, 5)}{extension}";

                        filePath = Path.Combine(folderPath, fileName);
                    }

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await UploadFile.CopyToAsync(stream);
                    }

                    model.DuongDan = "/uploads/tailieu/" + fileName;
                }


                // 🔥 CHUẨN HÓA DATA
                model.TenTaiLieu = model.TenTaiLieu.Trim();
                model.SoLuotXem = 0;
                model.NgayTao = DateTime.Now;
                model.NgayCapNhat = DateTime.Now;

                _context.TaiLieuMonHocs.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("",
                    "Đã xảy ra lỗi. Vui lòng thử lại.");

                ViewBag.KhoaHocList = new SelectList(
                await _context.KhoaHocs
                              .Where(x => x.TrangThai == 1)
                              .OrderByDescending(x => x.TenKhoa)
                              .ToListAsync(),
                "Id",
                "TenKhoa", MaKhoa);
                ViewBag.LoaiList = new SelectList(
               await _context.LoaiTaiLieus
                             .Where(x => x.TrangThai == 1)
                             .OrderBy(x => x.TenLoai)
                             .ToListAsync(),
               "Id",
               "TenLoai", model.MaLoaiTaiLieu);
                return View(model);
            }
        } 
        [HttpGet]
        public async Task<IActionResult> CheckDuplicate(
    string maMon,
    string tenTaiLieu)
        {
            if (string.IsNullOrWhiteSpace(maMon)
                || string.IsNullOrWhiteSpace(tenTaiLieu))
            {
                return Json(new { exist = false });
            }

            tenTaiLieu = tenTaiLieu.Trim().ToLower();

            bool isExist = await _context.TaiLieuMonHocs
                .AnyAsync(x =>
                    x.MaMon == maMon &&
                    x.TenTaiLieu.ToLower() == tenTaiLieu);

            return Json(new { exist = isExist });
        }
        public async Task<IActionResult> Edit(int id)
        {
            var taiLieu = await _context.TaiLieuMonHocs
                .Include(x => x.MonHoc)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (taiLieu == null)
                return NotFound();

            // 🔥 Load danh sách khóa
            ViewBag.KhoaHocList = new SelectList(
                await _context.KhoaHocs
                    .Where(x => x.TrangThai == 1)
                    .OrderBy(x => x.TenKhoa)
                    .ToListAsync(),
                "Id",
                "TenKhoa");

            // 🔥 Load loại tài liệu
            ViewBag.LoaiList = new SelectList(
                await _context.LoaiTaiLieus
                    .Where(x => x.TrangThai == 1)
                    .OrderBy(x => x.TenLoai)
                    .ToListAsync(),
                "Id",
                "TenLoai",
                taiLieu.MaLoaiTaiLieu);

            ViewBag.MaKhoaHienTai = taiLieu.MonHoc?.MaKhoa;

            return View(taiLieu);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
    TaiLieuMonHoc model,
    string? MaKhoa,
    string? DuongDanCu,
    IFormFile? UploadFile)
        {
            try
            {
                var taiLieu = await _context.TaiLieuMonHocs
                    .FirstOrDefaultAsync(x => x.Id == model.Id);

                if (taiLieu == null)
                {
                    ModelState.AddModelError("",
                        "Không tồn tại!!!");
                    ViewBag.KhoaHocList = new SelectList(
               await _context.KhoaHocs
                             .Where(x => x.TrangThai == 1)
                             .OrderByDescending(x => x.TenKhoa)
                             .ToListAsync(),
               "Id",
               "TenKhoa", MaKhoa);
                    ViewBag.LoaiList = new SelectList(
                   await _context.LoaiTaiLieus
                                 .Where(x => x.TrangThai == 1)
                                 .OrderBy(x => x.TenLoai)
                                 .ToListAsync(),
                   "Id",
                   "TenLoai", model.MaLoaiTaiLieu);
                    return View(model); 
                }    
                  

                // 🔥 Validate: phải có file mới hoặc link hoặc đường dẫn cũ
                if ((UploadFile == null || UploadFile.Length == 0)
                    && string.IsNullOrWhiteSpace(model.DuongDan)
                    && string.IsNullOrWhiteSpace(DuongDanCu))
                {
                    ModelState.AddModelError("",
                        "Phải upload file hoặc nhập link.");

                    ViewBag.KhoaHocList = new SelectList(
               await _context.KhoaHocs
                             .Where(x => x.TrangThai == 1)
                             .OrderByDescending(x => x.TenKhoa)
                             .ToListAsync(),
               "Id",
               "TenKhoa", MaKhoa);
                    ViewBag.LoaiList = new SelectList(
                   await _context.LoaiTaiLieus
                                 .Where(x => x.TrangThai == 1)
                                 .OrderBy(x => x.TenLoai)
                                 .ToListAsync(),
                   "Id",
                   "TenLoai", model.MaLoaiTaiLieu);
                    return View(model);
                }

                // 🔥 Check duplicate (trừ chính nó)
                bool isExist = await _context.TaiLieuMonHocs
                    .AnyAsync(x =>
                        x.Id != model.Id &&
                        x.MaMon == model.MaMon &&
                        x.TenTaiLieu.Trim().ToLower()
                            == model.TenTaiLieu.Trim().ToLower());

                if (isExist)
                {
                    ModelState.AddModelError("",
                        "Tài liệu đã tồn tại trong môn.");

                    ViewBag.KhoaHocList = new SelectList(
              await _context.KhoaHocs
                            .Where(x => x.TrangThai == 1)
                            .OrderByDescending(x => x.TenKhoa)
                            .ToListAsync(),
              "Id",
              "TenKhoa", MaKhoa);
                    ViewBag.LoaiList = new SelectList(
                   await _context.LoaiTaiLieus
                                 .Where(x => x.TrangThai == 1)
                                 .OrderBy(x => x.TenLoai)
                                 .ToListAsync(),
                   "Id",
                   "TenLoai", model.MaLoaiTaiLieu);
                    return View(model);
                }

                // =============================
                // 🔥 XỬ LÝ FILE
                // =============================
                if (UploadFile != null && UploadFile.Length > 0)
                {
                    var mon = await _context.MonHocs
                        .Include(x => x.KhoaHoc)
                        .FirstOrDefaultAsync(x => x.MaMon == model.MaMon);

                    string maKhoa = mon?.MaKhoa.ToString() ?? "Unknown";
                    string maMon = model.MaMon;

                    string tenFile = Path.GetFileNameWithoutExtension(UploadFile.FileName);
                    tenFile = RemoveVietnameseTone(tenFile);
                    tenFile = Regex.Replace(tenFile, @"[^a-zA-Z0-9_]", "_");

                    string ngay = DateTime.Now.ToString("ddMMyyyy");

                    string extension = Path.GetExtension(UploadFile.FileName);

                    string fileName =
                        $"{maKhoa}_{maMon}_{tenFile}_{ngay}{extension}";

                    string folderPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/uploads/tailieu");

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    // 🔥 Xóa file cũ nếu có và là file nội bộ
                    if (!string.IsNullOrWhiteSpace(taiLieu.DuongDan)
                        && taiLieu.DuongDan.StartsWith("/uploads"))
                    {
                        string oldPath = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            taiLieu.DuongDan.TrimStart('/'));

                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }

                    string filePath = Path.Combine(folderPath, fileName);

                    // 🔥 Nếu trùng tên → thêm random suffix
                    if (System.IO.File.Exists(filePath))
                    {
                        fileName =
                            $"{maKhoa}_{maMon}_{tenFile}_{ngay}_{Guid.NewGuid().ToString().Substring(0, 5)}{extension}";

                        filePath = Path.Combine(folderPath, fileName);
                    }

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await UploadFile.CopyToAsync(stream);
                    }


                    model.DuongDan = "/uploads/tailieu/" + fileName;
                } 
                else
                {
                    // 🔥 Nếu không upload file mới
                    // Ưu tiên link mới nếu nhập
                    if (!string.IsNullOrWhiteSpace(model.DuongDan))
                        taiLieu.DuongDan = model.DuongDan.Trim();
                    else
                        taiLieu.DuongDan = DuongDanCu;
                }

                // =============================
                // 🔥 CẬP NHẬT DỮ LIỆU
                // =============================

                taiLieu.MaMon = model.MaMon;
                taiLieu.TenTaiLieu = model.TenTaiLieu.Trim();
                taiLieu.MaLoaiTaiLieu = model.MaLoaiTaiLieu;
                taiLieu.NguonGoc = model.NguonGoc;
                taiLieu.MoTa = model.MoTa;
                taiLieu.TrangThai = model.TrangThai;
                taiLieu.DuongDan = model.DuongDan;

                taiLieu.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("",
                    "Đã xảy ra lỗi. Vui lòng thử lại.");

                ViewBag.KhoaHocList = new SelectList(
               await _context.KhoaHocs
                             .Where(x => x.TrangThai == 1)
                             .OrderByDescending(x => x.TenKhoa)
                             .ToListAsync(),
               "Id",
               "TenKhoa", MaKhoa);
                ViewBag.LoaiList = new SelectList(
               await _context.LoaiTaiLieus
                             .Where(x => x.TrangThai == 1)
                             .OrderBy(x => x.TenLoai)
                             .ToListAsync(),
               "Id",
               "TenLoai", model.MaLoaiTaiLieu);
                return View(model);
            }
        }


        // AJAX Soft Delete / Restore
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int status)
        {
            try
            {
                var item = await _context.TaiLieuMonHocs.FirstOrDefaultAsync(x => x.Id == id);
                if (item == null)
                    return Json(new { success = false, message = "Không tìm thấy tài liệu." });

                item.TrangThai = status;
                item.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Cập nhật trạng thái thành công." });
            }
            catch
            {
                return Json(new { success = false, message = "Không thể cập nhật trạng thái." });
            }
        }
        private string RemoveVietnameseTone(string text)
        {
            string[] arr1 = new string[] { "á","à","ả","ã","ạ","ă","ắ","ằ","ẳ","ẵ","ặ","â","ấ","ầ","ẩ","ẫ","ậ",
                                   "đ",
                                   "é","è","ẻ","ẽ","ẹ","ê","ế","ề","ể","ễ","ệ",
                                   "í","ì","ỉ","ĩ","ị",
                                   "ó","ò","ỏ","õ","ọ","ô","ố","ồ","ổ","ỗ","ộ","ơ","ớ","ờ","ở","ỡ","ợ",
                                   "ú","ù","ủ","ũ","ụ","ư","ứ","ừ","ử","ữ","ự",
                                   "ý","ỳ","ỷ","ỹ","ỵ" };

            string[] arr2 = new string[] { "a","a","a","a","a","a","a","a","a","a","a","a","a","a","a","a","a",
                                   "d",
                                   "e","e","e","e","e","e","e","e","e","e","e",
                                   "i","i","i","i","i",
                                   "o","o","o","o","o","o","o","o","o","o","o","o","o","o","o","o","o",
                                   "u","u","u","u","u","u","u","u","u","u","u",
                                   "y","y","y","y","y" };

            for (int i = 0; i < arr1.Length; i++)
                text = text.Replace(arr1[i], arr2[i]);

            return text;
        }
    }
}
