using DMSFITUEF.Models.Academic;
using DMSFITUEF.Models.Profile;
using DMSFITUEF.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DMSFITUEF.Models.exam;
using DMSFITUEF.Models.moigiang;
using DMSFITUEF.Models.GiangVienClient;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using DMSFITUEF.Models.Emails;

namespace DMSFITUEF.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        // --- PHÂN HỆ HỒ SƠ GIẢNG VIÊN ---
        public DbSet<GiangVien> GiangViens { get; set; }
        public DbSet<HocVi> HocVis { get; set; }
        public DbSet<ChuyenMon> ChuyenMons { get; set; }
        public DbSet<GV_ChuyenMon> GV_ChuyenMons { get; set; }
        public DbSet<KinhNghiemGiangDay> KinhNghiemGiangDays { get; set; }

        // --- PHÂN HỆ ĐÀO TẠO & LỚP HỌC ---
        public DbSet<KhoaHoc> KhoaHocs { get; set; }
        public DbSet<HocKy> HocKys { get; set; }
        public DbSet<MonHoc> MonHocs { get; set; }
        public DbSet<LopHoc> LopHocs { get; set; }
        public DbSet<HinhThucLop> HinhThucLops { get; set; }

        // --- PHÂN HỆ ĐĂNG KÝ & PHÂN CÔNG ---
        public DbSet<DangKyMonDay> DangKyMonDays { get; set; }
        public DbSet<DangKyLichDay> DangKyLichDays { get; set; }
        public DbSet<PhanCongGiangDay> PhanCongGiangDays { get; set; }


        public DbSet<Nganh> Nganhs { get; set; }
        public DbSet<ChuyenNganh> ChuyenNganhs { get; set; }
        public DbSet<LanhDaoNganh> LanhDaoNganhs { get; set; }

        //HÌNH THỨC THI
        public DbSet<HinhThucThi> HinhThucThis { get; set; }
        public DbSet<HinhThucThiMonHoc> HinhThucThiMonHocs { get; set; }

        //TAI LIEU
        public DbSet<LoaiTaiLieu> LoaiTaiLieus { get; set; }
        public DbSet<TaiLieuMonHoc> TaiLieuMonHocs { get; set; }
        public DbSet<SlideMonHoc> SlideMonHocs { get; set; }
        public DbSet<NhomHocPhan> NhomHocPhans { get; set; }
        public DbSet<LoaiChungChi> LoaiChungChis { get; set; }
        public DbSet<ChungChi> ChungChis { get; set; }
        public DbSet<GiangVienChungChi> GiangVienChungChis { get; set; }
        public DbSet<ImportTKBMoiGiang> ImportTKBMoiGiangs { get; set; }
        public DbSet<LopHocPhan> LopHocPhans { get; set; }
        public DbSet<LichHocPhan> LichHocPhans { get; set; }
        public DbSet<PhanCongGiangVien> PhanCongGiangViens { get; set; }
        public DbSet<CapThu> CapThus { get; set; }
        public DbSet<CaHoc> CaHocs { get; set; }
        public DbSet<LichLopHocPhan> LichLopHocPhans { get; set; }

        //Phan bổ ngành và các học phần cho giảng viên
        public DbSet<GiangVienNganh> GiangVienNganhs { get; set; }
        public DbSet<GiangVienMonHoc> GiangVienMonHocs { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
        public DbSet<DanhMucDeXuat> DanhMucDeXuats { get; set; }
        public DbSet<DeXuatGiangVien> DeXuatGiangViens { get; set; }
        public DbSet<PhuTrachMoiGiang> PhuTrachMoiGiangs { get; set; }

        //Dot moi giang
        public DbSet<DotMoiGiang> DotMoiGiangs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Quan trọng: Gọi base để giữ các cấu hình mặc định của Identity (AspNetTables)
            base.OnModelCreating(modelBuilder);

            // 1. Cấu hình Quan hệ 1:1 giữa ApplicationUser và GiangVien
            modelBuilder.Entity<ApplicationUser>()
                .HasOne(u => u.GiangVien)
                .WithOne(g => g.User)
                .HasForeignKey<GiangVien>(g => g.UserId)
                .OnDelete(DeleteBehavior.SetNull);
 
            modelBuilder.Entity<GV_ChuyenMon>()
                .HasKey(gc => new { gc.MaGV, gc.MaChuyenMon });

            // 3. Cấu hình Khóa chính hỗn hợp cho Đăng ký môn dạy (N:N)
            modelBuilder.Entity<DangKyMonDay>()
                .HasKey(dk => new { dk.MaGV, dk.MaMon });

            // 4. Cấu hình Quan hệ Phân công giảng dạy
            // Một lớp có thể có tối đa 2 dòng phân công (cho 1 hoặc 2 giảng viên)
            modelBuilder.Entity<PhanCongGiangDay>()
                .HasOne(p => p.LopHoc)
                .WithMany(l => l.PhanCongs)
                .HasForeignKey(p => p.MaLop)
                .OnDelete(DeleteBehavior.Cascade);

            // 5. Cấu hình Môn học thuộc về Khóa (1:N)
            modelBuilder.Entity<MonHoc>()
                .HasOne(m => m.KhoaHoc)
                .WithMany(k => k.MonHocs)
                .HasForeignKey(m => m.MaKhoa)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<SlideMonHoc>()
        .HasOne(s => s.MonHoc)
        .WithMany(m => m.SlideMonHocs)
        .HasForeignKey(s => s.MaMon); // Sử dụng khóa ngoại mới

            // --- Cấu hình cho TaiLieuMonHoc ---
            modelBuilder.Entity<TaiLieuMonHoc>()
                .HasOne(t => t.MonHoc)
                .WithMany(m => m.TaiLieuMonHocs)
                .HasForeignKey(t => t.MaMon);

            // --- Cấu hình cho HinhThucThiMonHoc ---
            modelBuilder.Entity<HinhThucThiMonHoc>()
                .HasOne(h => h.MonHoc)
                .WithMany(m => m.HinhThucThiMonHocs)
                .HasForeignKey(h => h.MaMon);
            // --- Cấu hình cho LopHoc ---
            modelBuilder.Entity<LopHoc>()
                .HasOne(li => li.MonHoc)
                .WithMany(m => m.LopHocs)
                .HasForeignKey(li => li.MaMon);
            // --- Cấu hình cho DangKyMonDay ---
            modelBuilder.Entity<DangKyMonDay>()
                .HasOne(d => d.MonHoc)
                .WithMany(m => m.DangKyMonDays)
                .HasForeignKey(d => d.MaMon);

            modelBuilder.Entity<KhoaHoc>()
       .HasOne(k => k.Nganh)
       .WithMany(n => n.KhoaHocs)
       .HasForeignKey(k => k.IdNganh);
            // 7. Thiết lập Soft Delete mặc định (Chỉ lấy bản ghi có TrangThai = 1)
            // Lưu ý: Cần cài đặt cho từng thực thể hoặc dùng Global Query Filter
            modelBuilder.Entity<GiangVien>().HasQueryFilter(g => g.TrangThai == 1);
            modelBuilder.Entity<LopHoc>().HasQueryFilter(l => l.TrangThai == 1);
            modelBuilder.Entity<LanhDaoNganh>()
        .HasOne(l => l.TruongNganh)
        .WithMany() // Một giảng viên có thể làm trưởng ngành nhiều năm
        .HasForeignKey(l => l.MaGV_TruongNganh)
        .OnDelete(DeleteBehavior.Restrict); // Tránh xóa nhầm giảng viên đang là lãnh đạo

            // Cấu hình quan hệ cho Trợ lý ngành
            modelBuilder.Entity<LanhDaoNganh>()
                .HasOne(l => l.TroLyNganh)
                .WithMany()
                .HasForeignKey(l => l.MaGV_TroLyNganh)
                .OnDelete(DeleteBehavior.Restrict);

            // Cấu hình quan hệ với Ngành
            modelBuilder.Entity<LanhDaoNganh>()
                .HasOne(l => l.Nganh)
                .WithMany()
                .HasForeignKey(l => l.MaNganh)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LopHocPhan>()
    .HasOne(x => x.MonHoc)
    .WithMany()
    .HasForeignKey(x => x.MaMH)
    .HasPrincipalKey(x => x.MaMon)
    .OnDelete(DeleteBehavior.Restrict);
             
            modelBuilder.Entity<LopHocPhan>()
                .HasOne(x => x.HocKy)
                .WithMany()
                .HasForeignKey(x => x.MaHocKy)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Restrict);
            // 1. Seed Loại chứng chỉ
            modelBuilder.Entity<LoaiChungChi>().HasData(
                new LoaiChungChi { Id = 1, TenLoai = "Tin học văn phòng", MoTa = "MOS, IC3, Microsoft Certifications", TrangThai = 1 },
                new LoaiChungChi { Id = 2, TenLoai = "Ngoại ngữ", MoTa = "IELTS, TOEIC, JLPT, HSK", TrangThai = 1 },
                new LoaiChungChi { Id = 3, TenLoai = "Chứng chỉ chuyên môn", MoTa = "PMP, AWS, Google Cloud, Cisco", TrangThai = 1 }
            );

            // 2. Seed Danh mục chứng chỉ cụ thể
            modelBuilder.Entity<ChungChi>().HasData(
                new ChungChi { Id = 1, TenChungChi = "MOS Excel 2019", LoaiChungChiId = 1, TrangThai = 1 },
                new ChungChi { Id = 2, TenChungChi = "IELTS Academic", LoaiChungChiId = 2, TrangThai = 1 },
                new ChungChi { Id = 3, TenChungChi = "JLPT N2", LoaiChungChiId = 2, TrangThai = 1 },
                new ChungChi { Id = 4, TenChungChi = "AWS Certified Developer", LoaiChungChiId = 3, TrangThai = 1 }
            );
            // 3. Seed Giảng viên
            modelBuilder.Entity<GiangVien>().HasData(
                new GiangVien
                {
                    MaGV = "GV001",
                    HoTen = "Trần Linh An",
                    CCCD = "079123456789",
                    MaHocVi = 1, // Giả sử 1 là Thạc sĩ
                    TrangThai = 1,
                    NgayTao = DateTime.Now
                },
                new GiangVien
                {
                    MaGV = "GV002",
                    HoTen = "Nguyễn Hoàng Nguyên",
                    CCCD = "079987654321",
                    MaHocVi = 2, // Giả sử 2 là Tiến sĩ
                    TrangThai = 1,
                    NgayTao = DateTime.Now
                }
            );

            modelBuilder.Entity<DeXuatGiangVien>()
    .HasOne(x => x.GiangVien)
    .WithMany()
    .HasForeignKey(x => x.MaGV)
    .HasPrincipalKey(x => x.MaGV)
    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DeXuatGiangVien>()
                .HasOne(x => x.HocKy)
                .WithMany()
                .HasForeignKey(x => x.HocKyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DeXuatGiangVien>()
                .HasOne(x => x.DanhMucDeXuat)
                .WithMany(x => x.DeXuats)
                .HasForeignKey(x => x.DanhMucDeXuatId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<PhuTrachMoiGiang>()
                .HasOne(x => x.GiangVienPhuTrach)
                .WithMany()
                .HasForeignKey(x => x.MaGVPhuTrach)
                .HasPrincipalKey(x => x.MaGV)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PhuTrachMoiGiang>()
                .HasOne(x => x.Nganh)
                .WithMany()
                .HasForeignKey(x => x.MaNganh)
                .HasPrincipalKey(x => x.MaNganh)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DeXuatGiangVien>()
                .HasOne(x => x.GiangVienPhuTrachXuLy)
                .WithMany()
                .HasForeignKey(x => x.MaGVPhuTrachXuLy)
                .HasPrincipalKey(x => x.MaGV)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ImportTKBMoiGiang>(entity =>
            {
                entity.ToTable("ImportTKBMoiGiang");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.TenLop)
                    .HasColumnType("nvarchar(max)");

                entity.Property(e => e.DanhSachGiangVienJson)
                    .HasColumnType("nvarchar(max)");

                entity.Property(e => e.DanhSachLichHocJson)
                    .HasColumnType("nvarchar(max)");

                entity.Property(e => e.DuLieuGocJson)
                    .HasColumnType("nvarchar(max)");

                entity.Property(e => e.LoiXuLy)
                    .HasColumnType("nvarchar(max)");

                entity.Property(e => e.NgayImport)
                    .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.DaXuLy)
                    .HasDefaultValue(false);

                entity.HasIndex(e => e.MaMH);

                entity.HasIndex(e => e.NhomTo);

                entity.HasIndex(e => new { e.MaHocKy, e.MaMH, e.NhomTo });
            });

            modelBuilder.Entity<LopHocPhan>(entity =>
            {
                entity.ToTable("LopHocPhan");

                entity.HasIndex(e => new { e.MaHocKy, e.MaMH, e.NhomTo })
                      .IsUnique(false);
            });

            modelBuilder.Entity<LichHocPhan>(entity =>
            {
                entity.ToTable("LichHocPhan");

                entity.HasOne(e => e.LopHocPhan)
                      .WithMany(e => e.LichHocPhans)
                      .HasForeignKey(e => e.LopHocPhanId);
            });

            modelBuilder.Entity<PhanCongGiangVien>(entity =>
            {
                entity.ToTable("PhanCongGiangVien");

                entity.HasOne(e => e.LopHocPhan)
                      .WithMany(e => e.PhanCongGiangViens)
                      .HasForeignKey(e => e.LopHocPhanId);

                entity.HasOne(e => e.GiangVien)
                      .WithMany()
                      .HasForeignKey(e => e.GiangVienId);
            });
            modelBuilder.Entity<DangKyMonDay>()
    .HasIndex(x => new { x.MaGV, x.MaMon, x.MaHocKy })
    .IsUnique();


            // 1. Seed danh mục trước
            modelBuilder.Entity<CapThu>().HasData(
                new CapThu { Id = 1, MaCapThu = "T2_T5", TenCapThu = "Thứ 2-5" },
                new CapThu { Id = 2, MaCapThu = "T3_T6", TenCapThu = "Thứ 3-6" },
                new CapThu { Id = 3, MaCapThu = "T4_T7", TenCapThu = "Thứ 4-7" },
                new CapThu { Id = 4, MaCapThu = "T2_T4_T6", TenCapThu = "Thứ 2-4-6" },
                new CapThu { Id = 5, MaCapThu = "T3_T5_T7", TenCapThu = "Thứ 3-5-7" }
            );

            modelBuilder.Entity<CaHoc>().HasData(
                new CaHoc { Id = 1, SoCa = 1,TenCa ="Ca 1",TietBatDau =1, GioBatDau = "07:00", GioKetThuc = "09:15" },
                new CaHoc { Id = 2, SoCa = 2, TenCa = "Ca 2", TietBatDau = 4, GioBatDau = "09:25", GioKetThuc = "11:40" },
                new CaHoc { Id = 3, SoCa = 3, TenCa = "Ca 3", TietBatDau = 7, GioBatDau = "13:00", GioKetThuc = "15:15" },
                new CaHoc { Id = 4, SoCa = 4, TenCa = "Ca 4", TietBatDau = 10, GioBatDau = "15:25", GioKetThuc = "17:40" }
            );
            modelBuilder.Entity<DotMoiGiang>(entity =>
            {
                entity.HasOne(x => x.HocKy)
                    .WithMany()
                    .HasForeignKey(x => x.MaHocKy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(x => x.TenDot)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(x => x.TruongDonVi)
                    .HasMaxLength(255);

                entity.Property(x => x.HieuTruong)
                    .HasMaxLength(255);

                entity.Property(x => x.TemplateFileName)
                    .HasMaxLength(255);

                entity.Property(x => x.TemplateFilePath)
                    .HasMaxLength(500);

                entity.Property(x => x.GhiChu)
                    .HasMaxLength(1000);
            });
            // 2. Unique đăng ký môn
            modelBuilder.Entity<DangKyMonDay>()
                .HasIndex(x => new { x.MaGV, x.MaMon, x.MaHocKy })
                .IsUnique();

            modelBuilder.Entity<DangKyMonDay>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                    .ValueGeneratedOnAdd();
            });

            // 3. Unique đăng ký lịch
            modelBuilder.Entity<DangKyLichDay>()
                .HasIndex(x => new { x.MaGV, x.MaHocKy, x.CapThuId, x.CaHocId })
                .IsUnique();

            // 4. Unique mã lớp học phần
            modelBuilder.Entity<LopHocPhan>()
                .HasIndex(x => x.MaMH)
                .IsUnique();

            // 5. Unique lịch lớp học phần
            modelBuilder.Entity<LichLopHocPhan>()
                .HasIndex(x => new { x.LopHocPhanId, x.CapThuId, x.CaHocId })
                .IsUnique();

            //  4.Seed Chứng chỉ của từng giảng viên
            modelBuilder.Entity<GiangVienChungChi>().HasData(
                // Chứng chỉ của thầy An
                new GiangVienChungChi
                {
                    Id = 1,
                    MaGV = "GV001",
                    ChungChiId = 1, // MOS Excel
                    SoHieu = "MOS-EX-2025-01",
                    DiemSo = "950/1000",
                    XepLoai = "Master",
                    NoiCap = "IIG Việt Nam",
                    NgayCap = new DateTime(2025, 06, 15),
                    TrangThaiXacMinh = 1, // Đã xác minh
                    DuongDanFile = "/uploads/certs/gv001_mos.pdf",
                    TrangThai = 1
                },
                new GiangVienChungChi
                {
                    Id = 2,
                    MaGV = "GV001",
                    ChungChiId = 2, // IELTS
                    SoHieu = "IELTS-AN-2026",
                    DiemSo = "8.0",
                    XepLoai = "C1",
                    NoiCap = "IDP Education",
                    NgayCap = new DateTime(2026, 01, 10),
                    NgayHetHan = new DateTime(2028, 01, 10),
                    TrangThaiXacMinh = 1,
                    DuongDanFile = "/uploads/certs/gv001_ielts.pdf",
                    TrangThai = 1
                },
                // Chứng chỉ của thầy Nguyên
                new GiangVienChungChi
                {
                    Id = 3,
                    MaGV = "GV001",
                    ChungChiId = 3, // JLPT N2
                    SoHieu = "JLPT-N2-2025-009",
                    DiemSo = "150/180",
                    XepLoai = "N2",
                    NoiCap = "Japan Foundation",
                    NgayCap = new DateTime(2025, 12, 01),
                    TrangThaiXacMinh = 0, // Chờ duyệt
                    DuongDanFile = "/uploads/certs/gv002_jlpt.pdf",
                    TrangThai = 1
                }
            );

            modelBuilder.Entity<HocKy>().HasData(
        new HocKy
        {
            Id = 1,
            TenHocKy = "Học kỳ 1",
            NamHoc = "2024-2025",
            NgayTao = DateTime.Now,
            TrangThai = 1
        },
        new HocKy
        {
            Id = 2,
            TenHocKy = "Học kỳ 2",
            NamHoc = "2024-2025",
            NgayTao = DateTime.Now,
            TrangThai = 1
        },
        new HocKy
        {
            Id = 3,
            TenHocKy = "Học kỳ phụ",
            NamHoc = "2024-2025",
            NgayTao = DateTime.Now,
            TrangThai = 1
        },
        new HocKy
        {
            Id = 4,
            TenHocKy = "Học kỳ 1",
            NamHoc = "2025-2026",
            NgayTao = DateTime.Now,
            TrangThai = 1
        },
        new HocKy
        {
            Id = 5,
            TenHocKy = "Học kỳ 2",
            NamHoc = "2025-2026",
            NgayTao = DateTime.Now,
            TrangThai = 1
        }
    );

            modelBuilder.Entity<KhoaHoc>().HasData(
    new KhoaHoc
    {
        Id = 1,
        TenKhoa = "Khóa 2022", // 
        MoTa = "Hệ kỹ sư chính quy - Chuyên ngành Kỹ thuật phần mềm",
        IdNganh = "7480201", // Mã ngành CNTT
        FileMoTaCTDT = "CTDT_K2022_SoftwareEng.pdf",
        SoLuongSinhVienDauVao = 150,
        SoLuongHienTai = 145,
        KeHoachHocTap = "KH_K2022_4Years.pdf",
        SoLuongMonCoSlide = 40,
        SoLuongMonCoGiaoTrinh = 35,
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new KhoaHoc
    {
        Id = 2,
        TenKhoa = "Khóa 2023", // 
        MoTa = "Hệ kỹ sư chính quy - Chuyên ngành An toàn thông tin",
        IdNganh = "7480202", // Mã ngành ATTT
        FileMoTaCTDT = "CTDT_K2023_CyberSecurity.pdf",
        SoLuongSinhVienDauVao = 120,
        SoLuongHienTai = 118,
        KeHoachHocTap = "KH_K2023_4Years.pdf",
        SoLuongMonCoSlide = 30,
        SoLuongMonCoGiaoTrinh = 25,
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new KhoaHoc
    {
        Id = 3,
        TenKhoa = "Khóa 2024", // 
        MoTa = "Hệ kỹ sư chính quy - Chuyên ngành Trí tuệ nhân tạo",
        IdNganh = "7480201",
        FileMoTaCTDT = "CTDT_K2024_AI.pdf",
        SoLuongSinhVienDauVao = 100,
        SoLuongHienTai = 100,
        KeHoachHocTap = "KH_K2024_4Years.pdf",
        SoLuongMonCoSlide = 15,
        SoLuongMonCoGiaoTrinh = 10,
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    }
);
            modelBuilder.Entity<Nganh>().HasData(
    new Nganh
    {
        MaNganh = "7480201",
        TenNganh = "Công nghệ thông tin", // 
        MoTa = "Đào tạo kỹ sư có khả năng phân tích, thiết kế và quản lý các hệ thống phần mềm, mạng máy tính và truyền thông dữ liệu.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new Nganh
    {
        MaNganh = "7480202",
        TenNganh = "An toàn thông tin",
        MoTa = "Tập trung vào bảo mật hệ thống, phòng chống tấn công mạng và quản lý rủi ro thông tin cho doanh nghiệp.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new Nganh
    {
        MaNganh = "7480101",
        TenNganh = "Khoa học máy tính",
        MoTa = "Nghiên cứu về thuật toán, trí tuệ nhân tạo và các cơ sở khoa học của tính toán hiện đại.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    }
);
            modelBuilder.Entity<Nganh>().HasData(
    new Nganh
    {
        MaNganh = "7480103",
        TenNganh = "Kỹ thuật phần mềm",
        MoTa = "Tập trung vào quy trình xây dựng, phát triển và bảo trì các hệ thống phần mềm phức tạp.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new Nganh
    {
        MaNganh = "7480104",
        TenNganh = "Hệ thống thông tin",
        MoTa = "Nghiên cứu việc thiết kế, vận hành các hệ thống quản lý thông tin trong doanh nghiệp.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new Nganh
    {
        MaNganh = "7480102",
        TenNganh = "Mạng máy tính và Truyền thông",
        MoTa = "Đào tạo chuyên sâu về hạ tầng mạng, quản trị hệ thống và truyền tải dữ liệu số.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new Nganh
    {
        MaNganh = "7480109",
        TenNganh = "Khoa học dữ liệu",
        MoTa = "Sử dụng các phương pháp toán học và công cụ AI để khai phá tri thức từ dữ liệu lớn.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new Nganh
    {
        MaNganh = "7340122",
        TenNganh = "Thương mại điện tử",
        MoTa = "Kết hợp giữa CNTT và kinh doanh trên nền tảng số.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new Nganh
    {
        MaNganh = "7310109",
        TenNganh = "Kinh tế số",
        MoTa = "Phân tích và vận hành các mô hình kinh tế trong kỷ nguyên chuyển đổi số.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new Nganh
    {
        MaNganh = "7320104",
        TenNganh = "Truyền thông đa phương tiện",
        MoTa = "Ứng dụng công nghệ vào thiết kế đồ họa, video và nội dung số sáng tạo.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new Nganh
    {
        MaNganh = "7210403",
        TenNganh = "Thiết kế đồ họa",
        MoTa = "Sáng tạo thẩm mỹ kết hợp công cụ kỹ thuật số để truyền tải thông điệp thị giác.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new Nganh
    {
        MaNganh = "7340405",
        TenNganh = "Hệ thống thông tin quản lý",
        MoTa = "Cầu nối giữa kỹ thuật CNTT và các quy trình quản trị doanh nghiệp hiện đại.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new Nganh
    {
        MaNganh = "7340205",
        TenNganh = "Công nghệ tài chính (Fintech)",
        MoTa = "Ứng dụng Blockchain và AI vào các dịch vụ tài chính, ngân hàng hiện đại.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new Nganh
    {
        MaNganh = "7510605",
        TenNganh = "Logistics số",
        MoTa = "Tối ưu hóa chuỗi cung ứng bằng các công nghệ tự động hóa và quản lý thông tin.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new Nganh
    {
        MaNganh = "7520216",
        TenNganh = "Internet vạn vật (IoT)",
        MoTa = "Phát triển các thiết bị thông minh và mạng lưới kết nối vạn vật qua cảm biến.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new Nganh
    {
        MaNganh = "7510406",
        TenNganh = "Công nghệ kỹ thuật máy tính",
        MoTa = "Thiết kế và phát triển phần cứng kết hợp lập trình nhúng.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new Nganh
    {
        MaNganh = "7480107",
        TenNganh = "Trí tuệ nhân tạo",
        MoTa = "Nghiên cứu các thuật toán máy học và mô phỏng tư duy con người trên máy tính.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    },
    new Nganh
    {
        MaNganh = "7480105",
        TenNganh = "Công nghệ phần mềm mã nguồn mở",
        MoTa = "Tập trung vào phát triển và quản trị các giải pháp phần mềm cộng đồng.",
        NgayTao = DateTime.Now,
        NgayCapNhat = DateTime.Now,
        TrangThai = 1
    }
);

            //Data hoc vi
            modelBuilder.Entity<HocVi>().HasData(
        new HocVi
        {
            MaHocVi = 1,
            MaHV = "CN",
            TenHocVi = "Cử nhân",
            Mota = "Người đã tốt nghiệp chương trình đại học.",
            NgayTao = DateTime.Now,
            TrangThai = 1
        },
        new HocVi
        {
            MaHocVi = 2,
            MaHV = "ThS",
            TenHocVi = "Thạc sĩ",
            Mota = "Người đã tốt nghiệp chương trình đào tạo sau đại học (Master).",
            NgayTao = DateTime.Now,
            TrangThai = 1
        },
        new HocVi
        {
            MaHocVi = 3,
            MaHV = "TS",
            TenHocVi = "Tiến sĩ",
            Mota = "Người đã bảo vệ thành công luận án tiến sĩ (PhD).",
            NgayTao = DateTime.Now,
            TrangThai = 1
        },
        new HocVi
        {
            MaHocVi = 4,
            MaHV = "PGS.TS",
            TenHocVi = "Phó Giáo sư - Tiến sĩ",
            Mota = "Chức danh khoa học dành cho giảng viên có thành tích nghiên cứu xuất sắc.",
            NgayTao = DateTime.Now,
            TrangThai = 1
        },
        new HocVi
        {
            MaHocVi = 5,
            MaHV = "GS.TS",
            TenHocVi = "Giáo sư - Tiến sĩ",
            Mota = "Chức danh khoa học cao nhất trong hệ thống giáo dục đại học.",
            NgayTao = DateTime.Now,
            TrangThai = 1
        }
    );
            modelBuilder.Entity<KhoaHoc>().HasData(
    // --- CÁC KHÓA LỊCH SỬ ---
    new KhoaHoc
    {
        Id = 4,
        TenKhoa = "Khóa 2015",
        MoTa = "Hệ kỹ sư CNTT - Khóa 15",
        IdNganh = "7480201",
        SoLuongSinhVienDauVao = 120,
        SoLuongHienTai = 110,
        SoLuongMonCoSlide = 45,
        SoLuongMonCoGiaoTrinh = 45,
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new KhoaHoc
    {
        Id = 5,
        TenKhoa = "Khóa 2016",
        MoTa = "Hệ kỹ sư CNTT - Khóa 16",
        IdNganh = "7480201",
        SoLuongSinhVienDauVao = 130,
        SoLuongHienTai = 125,
        SoLuongMonCoSlide = 48,
        SoLuongMonCoGiaoTrinh = 48,
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new KhoaHoc
    {
        Id = 6,
        TenKhoa = "Khóa 2017",
        MoTa = "Hệ kỹ sư CNTT - Khóa 17",
        IdNganh = "7480103",
        SoLuongSinhVienDauVao = 140,
        SoLuongHienTai = 138,
        SoLuongMonCoSlide = 50,
        SoLuongMonCoGiaoTrinh = 50,
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new KhoaHoc
    {
        Id = 7,
        TenKhoa = "Khóa 2018",
        MoTa = "Hệ kỹ sư CNTT - Khóa 18",
        IdNganh = "7480103",
        SoLuongSinhVienDauVao = 160,
        SoLuongHienTai = 155,
        SoLuongMonCoSlide = 52,
        SoLuongMonCoGiaoTrinh = 52,
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new KhoaHoc
    {
        Id = 8,
        TenKhoa = "Khóa 2019",
        MoTa = "Hệ kỹ sư CNTT - Khóa 19",
        IdNganh = "7480104",
        SoLuongSinhVienDauVao = 170,
        SoLuongHienTai = 165,
        SoLuongMonCoSlide = 50,
        SoLuongMonCoGiaoTrinh = 48,
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new KhoaHoc
    {
        Id = 9,
        TenKhoa = "Khóa 2020",
        MoTa = "Hệ kỹ sư CNTT - Khóa 20",
        IdNganh = "7480104",
        SoLuongSinhVienDauVao = 180,
        SoLuongHienTai = 178,
        SoLuongMonCoSlide = 45,
        SoLuongMonCoGiaoTrinh = 42,
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new KhoaHoc
    {
        Id = 10,
        TenKhoa = "Khóa 2021",
        MoTa = "Hệ kỹ sư CNTT - Khóa 21",
        IdNganh = "7480201",
        SoLuongSinhVienDauVao = 190,
        SoLuongHienTai = 188,
        SoLuongMonCoSlide = 42,
        SoLuongMonCoGiaoTrinh = 40,
        NgayTao = DateTime.Now,
        TrangThai = 1
    },

    // --- CÁC KHÓA HIỆN TẠI VÀ TƯƠNG LAI ---
    new KhoaHoc
    {
        Id = 11,
        TenKhoa = "Khóa 2025",
        MoTa = "Khóa đào tạo kỹ sư CNTT năm 2025",
        IdNganh = "7480109",
        SoLuongSinhVienDauVao = 210,
        SoLuongHienTai = 210,
        SoLuongMonCoSlide = 10,
        SoLuongMonCoGiaoTrinh = 5,
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new KhoaHoc
    {
        Id = 12,
        TenKhoa = "Khóa 2026",
        MoTa = "Khóa đào tạo kỹ sư CNTT năm 2026 (Dự kiến)",
        IdNganh = "7480107",
        SoLuongSinhVienDauVao = 220,
        SoLuongHienTai = 220,
        SoLuongMonCoSlide = 0,
        SoLuongMonCoGiaoTrinh = 0,
        NgayTao = DateTime.Now,
        TrangThai = 1
    }
);
            modelBuilder.Entity<NhomHocPhan>().HasData(
           new NhomHocPhan { Id = 1, TenNhom = "Kiến thức cơ sở ngành", MaKhoa = 1, TrangThai = 1 },
           new NhomHocPhan { Id = 2, TenNhom = "Kiến thức chuyên ngành", MaKhoa = 1, TrangThai = 1 }
       );
            //hinh thuc thi:
            modelBuilder.Entity<HinhThucThi>().HasData(
                new HinhThucThi
                {
                    Id = 1,
                    MaHinhThuc = "TL",
                    TenHinhThuc = "Tự luận",
                    MoTa = "Sinh viên làm bài trên giấy thi.",
                    NgayTao = DateTime.Now,
                    TrangThai = 1
                },
                new HinhThucThi
                {
                    Id = 2,
                    MaHinhThuc = "TN",
                    TenHinhThuc = "Trắc nghiệm",
                    MoTa = "Làm bài trên máy tính hoặc phiếu trả lời trắc nghiệm.",
                    NgayTao = DateTime.Now,
                    TrangThai = 1
                },
                new HinhThucThi
                {
                    Id = 3,
                    MaHinhThuc = "TH",
                    TenHinhThuc = "Thực hành trên máy",
                    MoTa = "Sử dụng máy tính tại phòng Lab để hoàn thành bài thi.",
                    NgayTao = DateTime.Now,
                    TrangThai = 1
                },
                new HinhThucThi
                {
                    Id = 4,
                    MaHinhThuc = "DATN",
                    TenHinhThuc = "Bảo vệ đồ án/Báo cáo",
                    MoTa = "Thực hiện sản phẩm và thuyết trình trước hội đồng.",
                    NgayTao = DateTime.Now,
                    TrangThai = 1
                },
                new HinhThucThi
                {
                    Id = 5,
                    MaHinhThuc = "VD",
                    TenHinhThuc = "Vấn đáp",
                    MoTa = "Trả lời câu hỏi trực tiếp với giảng viên.",
                    NgayTao = DateTime.Now,
                    TrangThai = 1
                }
            );
            //MonHoc
            modelBuilder.Entity<MonHoc>().HasData(
    // Môn học thuộc Khóa 2022 (MaKhoa = 1)
    new MonHoc
    {
        Id = "IT001",
        MaMon = "IT001",
        NhomHocPhanId = 1,TenMon = "Cấu trúc dữ liệu và Giải thuật",
        Slide = 1,
        GiaoTrinhUEF = 1,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        MaKhoa = 1,
        MoTa = "Nghiên cứu các phương pháp tổ chức dữ liệu và các thuật toán tối ưu.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new MonHoc
    {
        Id = "IT002", 
        MaMon = "IT002", 
        NhomHocPhanId = 1,TenMon = "Cơ sở dữ liệu",
        Slide = 1,
        GiaoTrinhUEF = 1,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        MaKhoa = 1,
        MoTa = "Kiến thức về thiết kế database, ngôn ngữ SQL và quản trị dữ liệu.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },

    // Môn học thuộc Khóa 2023 (MaKhoa = 2)
    new MonHoc
    {
        Id = "IT003",
        MaMon = "IT003",
        NhomHocPhanId = 1,TenMon = "Lập trình C#",
        Slide = 1,
        GiaoTrinhUEF = 0,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        MaKhoa = 2,
        MoTa = "Lập trình hướng đối tượng cơ bản và nâng cao với ngôn ngữ C#.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new MonHoc
    {
        Id = "IT004",
        MaMon = "IT004",
        NhomHocPhanId = 1,TenMon = "Phân tích và Thiết kế hệ thống",
        Slide = 0,
        GiaoTrinhUEF = 1,
        SoTinChiLT = 3,
        SoTinChiTH = 0,
        MaKhoa = 2,
        MoTa = "Quy trình phân tích yêu cầu và thiết kế kiến trúc phần mềm.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },

    // Môn học thuộc Khóa 2024 (MaKhoa = 3)
    new MonHoc
    {
        Id = "IT005",
        MaMon = "IT005",
        NhomHocPhanId = 1,TenMon = "Nhập môn Trí tuệ nhân tạo",
        Slide = 1,
        GiaoTrinhUEF = 0,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        MaKhoa = 3,
        MoTa = "Cung cấp các khái niệm cơ bản về AI, Machine Learning và các ứng dụng.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },

    // Môn học thuộc Khóa 2021 (MaKhoa = 10)
    new MonHoc
    {
        Id = "IT006",
        MaMon = "IT006",
        NhomHocPhanId = 1,TenMon = "Lập trình Web nâng cao",
        Slide = 1,
        GiaoTrinhUEF = 1,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        MaKhoa = 10,
        MoTa = "Xây dựng website với ASP.NET Core MVC và Web API.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },

    // Môn học thuộc Khóa 2020 (MaKhoa = 9)
    new MonHoc
    {
        Id = "IT007",
        MaMon = "IT007",
        NhomHocPhanId = 1,TenMon = "An toàn bảo mật thông tin",
        Slide = 1,
        GiaoTrinhUEF = 1,
        SoTinChiLT = 3,
        SoTinChiTH = 0,
        MaKhoa = 9,
        MoTa = "Các kỹ thuật mã hóa, phòng chống tấn công mạng và bảo mật hệ thống.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    }
);
            modelBuilder.Entity<HinhThucThiMonHoc>().HasData(
    // Môn IT001: Cấu trúc dữ liệu và Giải thuật (Trọng số: 30/70)
    new HinhThucThiMonHoc
    {
        Id = 1,
        MaMon = "IT001",
        TenHinhThuc = "Giữa kỳ",
        TrongSo = 30,
        MaHinhThucThi = 1,
        NgayTao = DateTime.Now,
        TrangThai = 1 // 1: Tự luận
    },
    new HinhThucThiMonHoc
    {
        Id = 2,
        MaMon = "IT001",
        TenHinhThuc = "Cuối kỳ",
        TrongSo = 70,
        MaHinhThucThi = 1,
        NgayTao = DateTime.Now,
        TrangThai = 1
    },

    // Môn IT002: Cơ sở dữ liệu (Trọng số: 40/60)
    new HinhThucThiMonHoc
    {
        Id = 3,
        MaMon = "IT002",
        TenHinhThuc = "Giữa kỳ",
        TrongSo = 40,
        MaHinhThucThi = 2,
        NgayTao = DateTime.Now,
        TrangThai = 1 // 2: Trắc nghiệm
    },
    new HinhThucThiMonHoc
    {
        Id = 4,
        MaMon = "IT002",
        TenHinhThuc = "Cuối kỳ",
        TrongSo = 60,
        MaHinhThucThi = 3,
        NgayTao = DateTime.Now,
        TrangThai = 1 // 3: Thực hành
    },

    // Môn IT003: Lập trình C# (Trọng số: 50/50)
    new HinhThucThiMonHoc
    {
        Id = 5,
        MaMon = "IT003",
        TenHinhThuc = "Giữa kỳ",
        TrongSo = 50,
        MaHinhThucThi = 3,
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new HinhThucThiMonHoc
    {
        Id = 6,
        MaMon = "IT003",
        TenHinhThuc = "Cuối kỳ",
        TrongSo = 50,
        MaHinhThucThi = 3,
        NgayTao = DateTime.Now,
        TrangThai = 1
    },

    // Môn IT004: Phân tích và Thiết kế hệ thống (Trọng số: 30/70)
    new HinhThucThiMonHoc
    {
        Id = 7,
        MaMon = "IT004",
        TenHinhThuc = "Giữa kỳ",
        TrongSo = 30,
        MaHinhThucThi = 1,
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new HinhThucThiMonHoc
    {
        Id = 8,
        MaMon = "IT004",
        TenHinhThuc = "Cuối kỳ",
        TrongSo = 70,
        MaHinhThucThi = 4,
        NgayTao = DateTime.Now,
        TrangThai = 1 // 4: Đồ án
    }
);
            modelBuilder.Entity<HinhThucThiMonHoc>().HasData(
    // Môn IT005: Nhập môn Trí tuệ nhân tạo (Tổng 100%)
    new HinhThucThiMonHoc { Id = 9, MaMon = "IT005", TenHinhThuc = "Chuyên cần", TrongSo = 10, MaHinhThucThi = 5, NgayTao = DateTime.Now, TrangThai = 1 }, // 5: Vấn đáp/Điểm danh
    new HinhThucThiMonHoc { Id = 10, MaMon = "IT005", TenHinhThuc = "Giữa kỳ", TrongSo = 30, MaHinhThucThi = 2, NgayTao = DateTime.Now, TrangThai = 1 },   // 2: Trắc nghiệm
    new HinhThucThiMonHoc { Id = 11, MaMon = "IT005", TenHinhThuc = "Cuối kỳ", TrongSo = 60, MaHinhThucThi = 3, NgayTao = DateTime.Now, TrangThai = 1 },   // 3: Thực hành

    // Môn IT006: Lập trình Web nâng cao (Tổng 100%)
    new HinhThucThiMonHoc { Id = 12, MaMon = "IT006", TenHinhThuc = "Bài tập lớn", TrongSo = 20, MaHinhThucThi = 3, NgayTao = DateTime.Now, TrangThai = 1 },
    new HinhThucThiMonHoc { Id = 13, MaMon = "IT006", TenHinhThuc = "Giữa kỳ", TrongSo = 20, MaHinhThucThi = 2, NgayTao = DateTime.Now, TrangThai = 1 },
    new HinhThucThiMonHoc { Id = 14, MaMon = "IT006", TenHinhThuc = "Cuối kỳ (Đồ án)", TrongSo = 60, MaHinhThucThi = 4, NgayTao = DateTime.Now, TrangThai = 1 }, // 4: Đồ án

    // Môn IT007: An toàn bảo mật thông tin (Tổng 100%)
    new HinhThucThiMonHoc { Id = 15, MaMon = "IT007", TenHinhThuc = "Thực hành Lab", TrongSo = 30, MaHinhThucThi = 3, NgayTao = DateTime.Now, TrangThai = 1 },
    new HinhThucThiMonHoc { Id = 16, MaMon = "IT007", TenHinhThuc = "Giữa kỳ", TrongSo = 20, MaHinhThucThi = 2, NgayTao = DateTime.Now, TrangThai = 1 },
    new HinhThucThiMonHoc { Id = 17, MaMon = "IT007", TenHinhThuc = "Cuối kỳ", TrongSo = 50, MaHinhThucThi = 1, NgayTao = DateTime.Now, TrangThai = 1 }, // 1: Tự luận

    // Bổ sung cột Chuyên cần cho các môn cũ để đủ bộ 100%
    new HinhThucThiMonHoc { Id = 18, MaMon = "IT001", TenHinhThuc = "Chuyên cần", TrongSo = 10, MaHinhThucThi = 5, NgayTao = DateTime.Now, TrangThai = 1 },
    new HinhThucThiMonHoc { Id = 19, MaMon = "IT002", TenHinhThuc = "Chuyên cần", TrongSo = 10, MaHinhThucThi = 5, NgayTao = DateTime.Now, TrangThai = 1 },
    new HinhThucThiMonHoc { Id = 20, MaMon = "IT003", TenHinhThuc = "Chuyên cần", TrongSo = 10, MaHinhThucThi = 5, NgayTao = DateTime.Now, TrangThai = 1 },
    new HinhThucThiMonHoc { Id = 21, MaMon = "IT004", TenHinhThuc = "Chuyên cần", TrongSo = 10, MaHinhThucThi = 5, NgayTao = DateTime.Now, TrangThai = 1 },

    // Các hình thức đánh giá khác cho môn tự chọn/môn mới (Giả định thêm)
    new HinhThucThiMonHoc { Id = 22, MaMon = "IT001", TenHinhThuc = "Bài tập về nhà", TrongSo = 10, MaHinhThucThi = 3, NgayTao = DateTime.Now, TrangThai = 1 },
    new HinhThucThiMonHoc { Id = 23, MaMon = "IT002", TenHinhThuc = "Thuyết trình", TrongSo = 15, MaHinhThucThi = 5, NgayTao = DateTime.Now, TrangThai = 1 },
    new HinhThucThiMonHoc { Id = 24, MaMon = "IT003", TenHinhThuc = "Kiểm tra miệng", TrongSo = 5, MaHinhThucThi = 5, NgayTao = DateTime.Now, TrangThai = 1 },
    new HinhThucThiMonHoc { Id = 25, MaMon = "IT004", TenHinhThuc = "Báo cáo tiến độ", TrongSo = 15, MaHinhThucThi = 5, NgayTao = DateTime.Now, TrangThai = 1 },

    // Môn mới IT008 (Giả định)
    new HinhThucThiMonHoc { Id = 26, MaMon = "IT005", TenHinhThuc = "Tiểu luận", TrongSo = 20, MaHinhThucThi = 1, NgayTao = DateTime.Now, TrangThai = 1 },
    new HinhThucThiMonHoc { Id = 27, MaMon = "IT006", TenHinhThuc = "Vấn đáp sản phẩm", TrongSo = 30, MaHinhThucThi = 5, NgayTao = DateTime.Now, TrangThai = 1 },
    new HinhThucThiMonHoc { Id = 28, MaMon = "IT007", TenHinhThuc = "Trắc nghiệm Lab", TrongSo = 10, MaHinhThucThi = 2, NgayTao = DateTime.Now, TrangThai = 1 }
);
            modelBuilder.Entity<MonHoc>().HasData(
    // --- CÁC MÔN THUỘC KHÓA 2024 (MaKhoa = 3) ---
    new MonHoc
    {
        Id = "IT008",
        MaMon = "IT008",
        NhomHocPhanId = 1,TenMon = "Lập trình Python",
        Slide = 1,
        GiaoTrinhUEF = 1,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        MaKhoa = 3,
        MoTa = "Cung cấp kiến thức cơ bản về ngôn ngữ Python và các thư viện xử lý dữ liệu.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new MonHoc
    {
        Id = "IT009",
        MaMon = "IT009",
        NhomHocPhanId = 1,TenMon = "Kiến trúc máy tính",
        Slide = 1,
        GiaoTrinhUEF = 1,
        SoTinChiLT = 3,
        SoTinChiTH = 0,
        MaKhoa = 3,
        MoTa = "Nghiên cứu cấu trúc bên trong, tập lệnh và cách vận hành của máy tính.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new MonHoc
    {
        Id = "IT010",
        MaMon = "IT010",
        NhomHocPhanId = 1,TenMon = "Hệ điều hành",
        Slide = 1,
        GiaoTrinhUEF = 1,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        MaKhoa = 3,
        MoTa = "Tìm hiểu về quản lý tiến trình, bộ nhớ và hệ thống tệp tin trên OS.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new MonHoc
    {
        Id = "IT011",
        MaMon = "IT011",
        NhomHocPhanId = 1,TenMon = "Mạng máy tính cơ bản",
        Slide = 1,
        GiaoTrinhUEF = 1,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        MaKhoa = 3,
        MoTa = "Kiến thức về mô hình OSI, TCP/IP và các thiết bị mạng cơ bản.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new MonHoc
    {
        Id = "IT012",
        MaMon = "IT012",
        NhomHocPhanId = 1,TenMon = "Đồ họa máy tính",
        Slide = 0,
        GiaoTrinhUEF = 0,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        MaKhoa = 3,
        MoTa = "Kỹ thuật hiển thị và xử lý hình ảnh 2D, 3D bằng mã nguồn.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },

    // --- CÁC MÔN THUỘC KHÓA 2025 (MaKhoa = 11) ---
    new MonHoc
    {
        Id = "IT013",
        MaMon = "IT013",
        NhomHocPhanId = 1,TenMon = "Phát triển ứng dụng di động",
        Slide = 0,
        GiaoTrinhUEF = 0,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        MaKhoa = 11,
        MoTa = "Lập trình ứng dụng Android và iOS sử dụng Flutter hoặc React Native.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new MonHoc
    {
        Id = "IT014",
        MaMon = "IT014",
        NhomHocPhanId = 1,TenMon = "Kiểm thử phần mềm",
        Slide = 0,
        GiaoTrinhUEF = 1,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        MaKhoa = 11,
        MoTa = "Quy trình kiểm thử, viết Test Case và các công cụ Automation Test.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new MonHoc
    {
        Id = "IT015",
        MaMon = "IT015",
        NhomHocPhanId = 1,TenMon = "Điện toán đám mây",
        Slide = 1,
        GiaoTrinhUEF = 0,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        MaKhoa = 11,
        MoTa = "Tìm hiểu về Azure, AWS và cách triển khai hệ thống trên Cloud.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new MonHoc
    {
        Id = "IT016",
        MaMon = "IT016",
        NhomHocPhanId = 1,TenMon = "Xử lý ảnh số",
        Slide = 0,
        GiaoTrinhUEF = 0,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        MaKhoa = 11,
        MoTa = "Các thuật toán nâng cao chất lượng hình ảnh và nhận dạng vật thể.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new MonHoc
    {
        Id = "IT017",
        MaMon = "IT017",
        NhomHocPhanId = 1,TenMon = "Quản trị dự án phần mềm",
        Slide = 1,
        GiaoTrinhUEF = 1,
        SoTinChiLT = 3,
        SoTinChiTH = 0,
        MaKhoa = 11,
        MoTa = "Quản lý tiến độ, nguồn lực và rủi ro theo mô hình Agile/Scrum.",
        NgayTao = DateTime.Now,
        TrangThai = 1
    }
);

            modelBuilder.Entity<MonHoc>().HasData(
    new MonHoc
    {
        Id = "IT2201",
        MaMon = "IT2201",
        NhomHocPhanId = 1,TenMon = "Cấu trúc dữ liệu và Giải thuật",
        MoTa = "Môn học về các cấu trúc lưu trữ dữ liệu và thuật toán xử lý cơ bản.",
        MaKhoa = 1,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        TrangThai = 1
    },
    new MonHoc
    {
        Id = "IT2305",
        MaMon = "IT2305",
        NhomHocPhanId = 1,TenMon = "Lập trình .NET Core MVC",
        MoTa = "Xây dựng ứng dụng web theo mô hình MVC với ASP.NET Core và Entity Framework.",
        MaKhoa = 2,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        TrangThai = 1
    },
    new MonHoc
    {
        Id = "AI2401",
        MaMon = "AI2401",
        NhomHocPhanId = 1,TenMon = "Machine Learning cơ bản",
        MoTa = "Giới thiệu các thuật toán học máy, tiền xử lý dữ liệu và ứng dụng thực tế.",
        MaKhoa = 3,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        TrangThai = 1
    },
    new MonHoc
    {
        Id = "CS2502",
        MaMon = "CS2502",
        NhomHocPhanId = 1,TenMon = "Blockchain",
        MoTa = "Tìm hiểu về công nghệ chuỗi khối, mạng phi tập trung và hợp đồng thông minh.",
        MaKhoa = 11,
        SoTinChiLT = 3,
        SoTinChiTH = 0,
        TrangThai = 1
    },
    new MonHoc
    {
        Id = "IT1501",
        MaMon = "IT1501",
        NhomHocPhanId = 1,TenMon = "Tin học đại cương",
        MoTa = "Kiến thức cơ bản về phần cứng, phần mềm máy tính và tư duy lập trình sơ khai.",
        MaKhoa = 4,
        SoTinChiLT = 2,
        SoTinChiTH = 1,
        TrangThai = 1
    }
);

            modelBuilder.Entity<LoaiTaiLieu>().HasData(
   new LoaiTaiLieu { Id = 1, TenLoai = "Giáo trình lý thuyết", MoTa = "Sách hoặc giáo trình chính thức dùng cho giảng dạy lý thuyết.", NgayTao = DateTime.Now, TrangThai = 1 },
   new LoaiTaiLieu { Id = 2, TenLoai = "Giáo trình thực hành", MoTa = "Sách hướng dẫn bài tập Lab hoặc thực hành tại phòng máy.", NgayTao = DateTime.Now, TrangThai = 1 },
   new LoaiTaiLieu { Id = 3, TenLoai = "Slide bài giảng", MoTa = "Tệp tin trình chiếu bài giảng điện tử (PowerPoint/PDF).", NgayTao = DateTime.Now, TrangThai = 1 },
   new LoaiTaiLieu { Id = 4, TenLoai = "Tài liệu tham khảo", MoTa = "Sách đọc thêm, bài báo khoa học hoặc liên kết mở rộng.", NgayTao = DateTime.Now, TrangThai = 1 },
   new LoaiTaiLieu { Id = 5, TenLoai = "Ngân hàng câu hỏi/Đề thi", MoTa = "Tài liệu phục vụ ôn tập và kiểm tra đánh giá.", NgayTao = DateTime.Now, TrangThai = 1 }
);
            // BƯỚC 2: SEED TÀI LIỆU (Bảng Con - Phải dùng lại đúng MaMon ở trên)
            modelBuilder.Entity<TaiLieuMonHoc>().HasData(
                new TaiLieuMonHoc { Id = 1, MaMon = "IT2201", TenTaiLieu = "Giáo trình DSA UEF", MaLoaiTaiLieu = 1, NguonGoc = 0, TrangThai = 1 },
                new TaiLieuMonHoc { Id = 2, MaMon = "IT2305", TenTaiLieu = "Lab .NET Core", MaLoaiTaiLieu = 2, NguonGoc = 0, TrangThai = 1 },
                new TaiLieuMonHoc { Id = 3, MaMon = "AI2401", TenTaiLieu = "Slide ML Intro", MaLoaiTaiLieu = 3, NguonGoc = 0, TrangThai = 1 },
                new TaiLieuMonHoc { Id = 4, MaMon = "CS2502", TenTaiLieu = "Blockchain PDF", MaLoaiTaiLieu = 1, NguonGoc = 0, TrangThai = 1 },
                new TaiLieuMonHoc { Id = 5, MaMon = "IT1501", TenTaiLieu = "Ngân hàng đề thi", MaLoaiTaiLieu = 5, NguonGoc = 0, TrangThai = 1 }
            );
            modelBuilder.Entity<SlideMonHoc>().HasData(
    // --- Slide cho môn IT2201: Cấu trúc dữ liệu (K2022) ---
    new SlideMonHoc
    {
        Id = 1,
        MaMon = "IT2201",
        SoChuong = 1,
        TenSlide = "Slide Chương 1: Phân tích giải thuật",
        DuongDanFile = "/uploads/slides/IT2201_Ch1.pptx",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new SlideMonHoc
    {
        Id = 2,
        MaMon = "IT2201",
        SoChuong = 2,
        TenSlide = "Slide Chương 2: Danh sách liên kết",
        DuongDanFile = "/uploads/slides/IT2201_Ch2.pptx",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new SlideMonHoc
    {
        Id = 3,
        MaMon = "IT2201",
        SoChuong = 3,
        TenSlide = "Slide Chương 3: Ngăn xếp và Hàng đợi",
        DuongDanFile = "/uploads/slides/IT2201_Ch3.pptx",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },

    // --- Slide cho môn IT2305: Lập trình .NET Core MVC (K2023) ---
    new SlideMonHoc
    {
        Id = 4,
        MaMon = "IT2305",
        SoChuong = 1,
        TenSlide = "Slide Chương 1: Giới thiệu ASP.NET Core MVC",
        DuongDanFile = "/uploads/slides/IT2305_Ch1.pdf",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new SlideMonHoc
    {
        Id = 5,
        MaMon = "IT2305",
        SoChuong = 2,
        TenSlide = "Slide Chương 2: Entity Framework Core",
        DuongDanFile = "/uploads/slides/IT2305_Ch2.pdf",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new SlideMonHoc
    {
        Id = 6,
        MaMon = "IT2305",
        SoChuong = 3,
        TenSlide = "Slide Chương 3: Authentication & Authorization",
        DuongDanFile = "/uploads/slides/IT2305_Ch3.pdf",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },

    // --- Slide cho môn AI2401: Machine Learning cơ bản (K2024) ---
    new SlideMonHoc
    {
        Id = 7,
        MaMon = "AI2401",
        SoChuong = 1,
        TenSlide = "Slide Chương 1: Tổng quan về Machine Learning",
        DuongDanFile = "/uploads/slides/AI2401_Ch1.pptx",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new SlideMonHoc
    {
        Id = 8,
        MaMon = "AI2401",
        SoChuong = 2,
        TenSlide = "Slide Chương 2: Thuật toán Hồi quy tuyến tính",
        DuongDanFile = "/uploads/slides/AI2401_Ch2.pptx",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },

    // --- Slide cho môn CS2502: Blockchain (K2025) ---
    new SlideMonHoc
    {
        Id = 9,
        MaMon = "CS2502",
        SoChuong = 1,
        TenSlide = "Slide Chương 1: Mạng ngang hàng P2P",
        DuongDanFile = "/uploads/slides/CS2502_Ch1.pdf",
        NgayTao = DateTime.Now,
        TrangThai = 1
    },
    new SlideMonHoc
    {
        Id = 10,
        MaMon = "CS2502",
        SoChuong = 2,
        TenSlide = "Slide Chương 2: Cơ chế đồng thuận",
        DuongDanFile = "/uploads/slides/CS2502_Ch2.pdf",
        NgayTao = DateTime.Now,
        TrangThai = 1
    }
);

        }
    }
}
