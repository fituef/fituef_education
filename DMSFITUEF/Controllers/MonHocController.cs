using DMSFITUEF.Data;
using DMSFITUEF.Models.Academic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMSFITUEF.Controllers
{
    public class MonHocController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MonHocController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index(string? TuKhoa, int? TrangThai, int? MaKhoa, int? CoSlide, int? CoGiaoTrinh, int? LoaiMon, int? NhomHocPhanId, int page = 1)
        {
            const int pageSize = 10;

            var query = _context.MonHocs
                .Include(x => x.KhoaHoc).Include(x => x.NhomHocPhan)   // ⭐ THÊM
                .AsQueryable();

            // ================= SEARCH =================
            if (!string.IsNullOrEmpty(TuKhoa))
            {
                query = query.Where(x =>
                    x.MaMon.Contains(TuKhoa) ||
                    x.TenMon.Contains(TuKhoa));
            }

            // ================= TRẠNG THÁI =================
            if (TrangThai.HasValue)
                query = query.Where(x => x.TrangThai == TrangThai);

            // ================= KHÓA HỌC =================
            if (MaKhoa.HasValue)
                query = query.Where(x => x.MaKhoa == MaKhoa);

            // ================= FILTER SLIDE =================
            if (CoSlide.HasValue)
            {
                if (CoSlide == 1)
                    query = query.Where(x => x.Slide > 0);
                else if (CoSlide == 0)
                    query = query.Where(x => x.Slide == 0);
            }
            // ⭐ FILTER NHÓM HỌC PHẦN
            if (NhomHocPhanId.HasValue)
                query = query.Where(x => x.NhomHocPhanId == NhomHocPhanId);

            // ================= FILTER GIÁO TRÌNH =================
            if (CoGiaoTrinh.HasValue)
            {
                if (CoGiaoTrinh == 1)
                    query = query.Where(x => x.GiaoTrinhUEF > 0);
                else if (CoGiaoTrinh == 0)
                    query = query.Where(x => x.GiaoTrinhUEF == 0);
            }

            // ================= FILTER LOẠI MÔN =================
            if (LoaiMon.HasValue)
            {
                if (LoaiMon == 1)
                    query = query.Where(x => x.SoTinChiTH > 0);   // LT + TH
                else if (LoaiMon == 2)
                    query = query.Where(x => x.SoTinChiTH == 0);  // chỉ LT
            }

            // ================= COUNT =================
            int totalRecord = await query.CountAsync();

            // ================= SORT =================
            var data = await query
                .OrderByDescending(x => x.KhoaHoc.TenKhoa) // Khóa ↓
                .ThenBy(x => x.MaMon)                      // Mã ↑
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // ================= VIEWBAG =================
            ViewBag.TuKhoa = TuKhoa;
            ViewBag.TrangThai = TrangThai;
            ViewBag.MaKhoa = MaKhoa;
            ViewBag.CoSlide = CoSlide;
            ViewBag.CoGiaoTrinh = CoGiaoTrinh;
            ViewBag.LoaiMon = LoaiMon;
            ViewBag.NhomHocPhanId = NhomHocPhanId;

            ViewBag.TotalRecord = totalRecord;
            ViewBag.PageSize = pageSize;
            ViewBag.CurrentPage = page;

            ViewBag.KhoaHocList = new SelectList(
                _context.KhoaHocs.OrderByDescending(x => x.TenKhoa),
                "Id",
                "TenKhoa",
                MaKhoa);
            // ⭐ LOAD GROUP FILTER
            ViewBag.NhomHocPhanList =
                new SelectList(_context.NhomHocPhans.OrderBy(x => x.TenNhom),
                "Id", "TenNhom", NhomHocPhanId);

            return View(data);
        }


        // ================= CREATE =================
        public IActionResult Create()
        {
            ViewBag.KhoaHocList = new SelectList(_context.KhoaHocs.OrderByDescending(s => s.TenKhoa), "Id", "TenKhoa");
            ViewBag.NhomHocPhanList = new SelectList(_context.NhomHocPhans.OrderBy(x => x.TenNhom), "Id", "TenNhom");
            return View();
        }
        public async Task<IActionResult> GetNhomHocPhanByKhoa(int maKhoa)
        {
            var data = await _context.NhomHocPhans
                .Where(x => x.MaKhoa == maKhoa)
                .Select(x => new
                {
                    id = x.Id,
                    tenNhom = x.TenNhom
                })
                .ToListAsync();

            return Json(data);
        }
        [HttpGet]
        public async Task<IActionResult> GetMonByKhoa(int maKhoa, string? currentMaMon)
        {
            var data = await _context.MonHocs
                .Where(x => x.MaKhoa == maKhoa && x.TrangThai == 1)
                .OrderBy(x => x.MaMon)
                .Select(x => new
                {
                    maMon = x.MaMon,
                    tenMon = x.TenMon,
                    disable = (!string.IsNullOrEmpty(currentMaMon) && x.MaMon == currentMaMon)
                })
                .ToListAsync();

            return Json(data);
        }
        [HttpGet]
        public async Task<IActionResult> CheckPrerequisiteGraph(int maKhoa, string maMon, string? monHocTQ)
        {
            // Không chọn thì hợp lệ
            if (string.IsNullOrWhiteSpace(monHocTQ))
            {
                return Json(new
                {
                    ok = true,
                    message = "Không có môn tiên quyết.",
                    chain = Array.Empty<object>(),
                    dependents = Array.Empty<object>(),
                    pathText = ""
                });
            }

            // Không cho chọn chính nó
            if (maMon == monHocTQ)
            {
                return Json(new
                {
                    ok = false,
                    message = "Không thể chọn chính môn này làm môn tiên quyết.",
                    chain = Array.Empty<object>(),
                    dependents = Array.Empty<object>(),
                    pathText = ""
                });
            }

            // Load map trong cùng khóa: MaMon -> MonHocTQ
            // (chỉ 3 cột cần thiết => nhẹ)
            var nodes = await _context.MonHocs
                .Where(x => x.MaKhoa == maKhoa)
                .Select(x => new { x.MaMon, x.TenMon, x.MonHocTQ })
                .ToListAsync();

            var next = nodes.ToDictionary(x => x.MaMon, x => x.MonHocTQ);
            var name = nodes.ToDictionary(x => x.MaMon, x => x.TenMon);

            // 1) Build chain của monHocTQ: monHocTQ -> ... (tới null)
            var chainList = new List<string>();
            var visited = new HashSet<string>();

            string? cur = monHocTQ;
            while (!string.IsNullOrEmpty(cur) && next.ContainsKey(cur))
            {
                if (!visited.Add(cur))
                {
                    // dữ liệu hiện có đã loop sẵn
                    return Json(new
                    {
                        ok = false,
                        message = "Dữ liệu tiên quyết hiện tại đang bị vòng lặp. Vui lòng kiểm tra lại chuỗi tiên quyết.",
                        chain = Array.Empty<object>(),
                        dependents = Array.Empty<object>(),
                        pathText = ""
                    });
                }

                chainList.Add(cur);
                cur = next[cur];
            }

            // 2) Check cycle nếu set maMon -> monHocTQ:
            // cycle xảy ra nếu trong chain của monHocTQ có chứa maMon
            if (chainList.Contains(maMon))
            {
                // Tạo đường đi maMon <- ... <- monHocTQ để hiển thị
                // pathText: maMon -> monHocTQ -> ... -> maMon
                var loopPath = new List<string> { maMon };
                loopPath.AddRange(chainList); // monHocTQ -> ...
                loopPath.Add(maMon);

                string pathText = string.Join(" → ", loopPath.Select(x => $"{x}"));

                return Json(new
                {
                    ok = false,
                    message = "Không thể lưu vì sẽ tạo vòng lặp môn tiên quyết.",
                    chain = chainList.Select(x => new { maMon = x, tenMon = name.ContainsKey(x) ? name[x] : x }),
                    dependents = Array.Empty<object>(),
                    pathText
                });
            }

            // 3) Dependents (các môn đang chọn maMon làm tiên quyết) để biết impact khi EDIT
            // Chỉ lấy trong cùng khóa
            var dependents = nodes
                .Where(x => x.MonHocTQ == maMon)
                .Select(x => new { maMon = x.MaMon, tenMon = x.TenMon })
                .OrderBy(x => x.maMon)
                .ToList();

            var chainObjects = chainList.Select(x => new { maMon = x, tenMon = name.ContainsKey(x) ? name[x] : x }).ToList();

            string prettyChain = string.Join(" → ", chainObjects.Select(x => $"{x.maMon}"));

            return Json(new
            {
                ok = true,
                message = "Hợp lệ.",
                chain = chainObjects,
                dependents,
                pathText = prettyChain
            });
        }
        private async Task<bool> WouldCreateCycleAsync(int maKhoa, string maMon, string? monHocTQ)
        {
            if (string.IsNullOrWhiteSpace(monHocTQ)) return false;
            if (maMon == monHocTQ) return true;

            var next = await _context.MonHocs
                .Where(x => x.MaKhoa == maKhoa)
                .Select(x => new { x.MaMon, x.MonHocTQ })
                .ToDictionaryAsync(x => x.MaMon, x => x.MonHocTQ);

            // đi từ monHocTQ lên chain, nếu gặp maMon => cycle
            var visited = new HashSet<string>();
            string? cur = monHocTQ;

            while (!string.IsNullOrEmpty(cur) && next.ContainsKey(cur))
            {
                if (!visited.Add(cur)) return true; // dữ liệu đang loop
                if (cur == maMon) return true;
                cur = next[cur];
            }

            return false;
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MonHoc model)
        {
            try
            {
                if (model.MaMon == null)
                {

                    ModelState.AddModelError("", "Vui lòng nhập mã môn!");
                    return View(model);
                }
                model.MaMon = model.MaMon.Trim();
                if (model.TenMon == null)
                {

                    ModelState.AddModelError("", "Vui lòng nhập tên môn!");
                    return View(model);
                }
                model.TenMon = model.TenMon.Trim();
                // CHECK
                if (await WouldCreateCycleAsync(model.MaKhoa, model.MaMon, model.MonHocTQ))
                {
                    ModelState.AddModelError("", "Không thể lưu vì môn tiên quyết tạo vòng lặp hoặc không hợp lệ.");
                    ViewBag.KhoaHocList = new SelectList(_context.KhoaHocs.OrderByDescending(s => s.TenKhoa), "Id", "TenKhoa");
                    return View(model);
                }
                var md = await _context.MonHocs.Where(s => s.MaKhoa == model.MaKhoa && s.MaMon == model.MaMon).FirstOrDefaultAsync();
                if (md != null)
                {
                    ModelState.AddModelError("", "Không thể tạo mới, vì trùng mã môn học!!!");
                    ViewBag.KhoaHocList = new SelectList(_context.KhoaHocs.OrderByDescending(s => s.TenKhoa), "Id", "TenKhoa");
                    return View(model);
                }
                md = await _context.MonHocs.Where(s => s.MaKhoa == model.MaKhoa && s.TenMon == model.TenMon.Trim()).FirstOrDefaultAsync();
                if (md != null)
                {
                    ModelState.AddModelError("", "Không thể tạo mới, vì trùng tên môn học!!!");
                    ViewBag.KhoaHocList = new SelectList(_context.KhoaHocs.OrderByDescending(s => s.TenKhoa), "Id", "TenKhoa");
                    return View(model);
                }

                model.Id = model.MaMon + model.MaKhoa;
                model.NgayTao = DateTime.Now;
                _context.MonHocs.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Không thể thêm mới. Vui lòng kiểm tra lại!!!");
                ViewBag.KhoaHocList = new SelectList(_context.KhoaHocs.OrderByDescending(s => s.TenKhoa), "Id", "TenKhoa");
                return View(model);
            }
        }


        // ================= EDIT =================
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var monHoc = await _context.MonHocs
                .FirstOrDefaultAsync(x => x.MaMon == id);

            if (monHoc == null)
                return NotFound();

            // KHÓA HỌC
            ViewBag.KhoaHocList = new SelectList(
                await _context.KhoaHocs
                    .OrderBy(x => x.TenKhoa)
                    .ToListAsync(),
                "Id",
                "TenKhoa",
                monHoc.MaKhoa);

            return View(monHoc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MonHoc model)
        {
            try
            {
                if (model.MaMon == null)
                {

                    ModelState.AddModelError("", "Vui lòng nhập mã môn!");
                    ViewBag.KhoaHocList = new SelectList(_context.KhoaHocs.OrderByDescending(s => s.TenKhoa), "Id", "TenKhoa", model.MaKhoa);
                    return View(model);
                }
                model.MaMon = model.MaMon.Trim();
                if (model.TenMon == null)
                {

                    ModelState.AddModelError("", "Vui lòng nhập tên môn!");
                    ViewBag.KhoaHocList = new SelectList(_context.KhoaHocs.OrderByDescending(s => s.TenKhoa), "Id", "TenKhoa", model.MaKhoa);
                    return View(model);
                }
                model.TenMon = model.TenMon.Trim();
                if (await WouldCreateCycleAsync(model.MaKhoa, model.MaMon, model.MonHocTQ))
                {
                    ModelState.AddModelError("", "Không thể lưu vì môn tiên quyết tạo vòng lặp hoặc không hợp lệ.");
                    ViewBag.KhoaHocList = new SelectList(_context.KhoaHocs.OrderByDescending(s => s.TenKhoa), "Id", "TenKhoa", model.MaKhoa);
                    return View(model);
                }
                var md = await _context.MonHocs.Where(s => s.Id == model.Id).FirstOrDefaultAsync();
                if (md != null && md.MaMon != model.MaMon)
                {
                    var txt = await _context.MonHocs.Where(s => s.MaMon == model.MaMon).FirstOrDefaultAsync();
                    if (txt != null)
                    {
                        ModelState.AddModelError("", "Không thể tạo mới, vì trùng mã môn học!!!");
                        ViewBag.KhoaHocList = new SelectList(_context.KhoaHocs.OrderByDescending(s => s.TenKhoa), "Id", "TenKhoa", model.MaKhoa);
                        return View(model);
                    }
                }
                if (md != null && md.TenMon != model.TenMon)
                {
                    var txt = await _context.MonHocs.Where(s => s.TenMon == model.TenMon).FirstOrDefaultAsync();
                    if (txt != null)
                    {
                        ModelState.AddModelError("", "Không thể tạo mới, vì trùng tên môn học!!!");
                        ViewBag.KhoaHocList = new SelectList(_context.KhoaHocs.OrderByDescending(s => s.TenKhoa), "Id", "TenKhoa", model.MaKhoa);
                        return View(model);
                    }
                }

                var db = await _context.MonHocs.FirstOrDefaultAsync(x => x.Id == model.Id);
                if (db == null) return NotFound();

                db.TenMon = model.TenMon;
                db.MaMon = model.MaMon;
                db.MonHocTQ = model.MonHocTQ;
                db.Slide = model.Slide;
                db.GiaoTrinhUEF = model.GiaoTrinhUEF;
                db.SoTinChiLT = model.SoTinChiLT;
                db.SoTinChiTH = model.SoTinChiTH;
                db.MaKhoa = model.MaKhoa;
                db.NhomHocPhanId = model.NhomHocPhanId;
                db.MoTa = model.MoTa;
                db.TrangThai = model.TrangThai;
                db.NgayCapNhat = DateTime.Now;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewBag.KhoaHocList = new SelectList(_context.KhoaHocs, "Id", "TenKhoa", model.MaKhoa);
                ModelState.AddModelError("", "Không thể cập nhật");
                return View(model);
            }
        }

        // ================= SOFT DELETE =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id, int status)
        {
            var mon = await _context.MonHocs.FirstOrDefaultAsync(x => x.MaMon == id);
            if (mon == null)
                return Json(new { success = false, message = "Không tìm thấy môn học." });

            mon.TrangThai = status;
            mon.NgayCapNhat = DateTime.Now;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = status == 0 ? "Đã tạm ngưng." : "Đã kích hoạt."
            });
        }
    }
}
