using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class initDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChuyenMons",
                columns: table => new
                {
                    MaChuyenMon = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenChuyenMon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChuyenMons", x => x.MaChuyenMon);
                });

            migrationBuilder.CreateTable(
                name: "HinhThucLops",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenHinhThuc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HinhThucLops", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HocKys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenHocKy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NamHoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocKys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HocVis",
                columns: table => new
                {
                    MaHocVi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHV = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TenHocVi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mota = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocVis", x => x.MaHocVi);
                });

            migrationBuilder.CreateTable(
                name: "Nganhs",
                columns: table => new
                {
                    MaNganh = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenNganh = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nganhs", x => x.MaNganh);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GiangViens",
                columns: table => new
                {
                    MaGV = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HinhAnh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CCCD = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoTaiKhoan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenNganHang = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChiNhanh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaHocVi = table.Column<int>(type: "int", nullable: true),
                    ChuyenNganhHocVi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiDaoTao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NamNhan = table.Column<int>(type: "int", nullable: true),
                    FileMinhChungHocVi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiangViens", x => x.MaGV);
                    table.ForeignKey(
                        name: "FK_GiangViens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_GiangViens_HocVis_MaHocVi",
                        column: x => x.MaHocVi,
                        principalTable: "HocVis",
                        principalColumn: "MaHocVi");
                });

            migrationBuilder.CreateTable(
                name: "ChuyenNganhs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenChuyenNganh = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MaChuyenNganh = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoLuongSinhVien = table.Column<int>(type: "int", nullable: false),
                    MaNganh = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChuyenNganhs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChuyenNganhs_Nganhs_MaNganh",
                        column: x => x.MaNganh,
                        principalTable: "Nganhs",
                        principalColumn: "MaNganh",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChungChis",
                columns: table => new
                {
                    MaChungChi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaGV = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TenChungChi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiCap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayCap = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FileMinhChung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GiangVienMaGV = table.Column<string>(type: "nvarchar(20)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChungChis", x => x.MaChungChi);
                    table.ForeignKey(
                        name: "FK_ChungChis_GiangViens_GiangVienMaGV",
                        column: x => x.GiangVienMaGV,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV");
                });

            migrationBuilder.CreateTable(
                name: "DangKyLichDays",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaGV = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    CaDay = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CapThu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DangKyLichDays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DangKyLichDays_GiangViens_MaGV",
                        column: x => x.MaGV,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GV_ChuyenMons",
                columns: table => new
                {
                    MaGV = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaChuyenMon = table.Column<int>(type: "int", nullable: false),
                    FileMinhChung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GiangVienMaGV = table.Column<string>(type: "nvarchar(20)", nullable: true),
                    ChuyenMonMaChuyenMon = table.Column<int>(type: "int", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GV_ChuyenMons", x => new { x.MaGV, x.MaChuyenMon });
                    table.ForeignKey(
                        name: "FK_GV_ChuyenMons_ChuyenMons_ChuyenMonMaChuyenMon",
                        column: x => x.ChuyenMonMaChuyenMon,
                        principalTable: "ChuyenMons",
                        principalColumn: "MaChuyenMon",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GV_ChuyenMons_GiangViens_GiangVienMaGV",
                        column: x => x.GiangVienMaGV,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV");
                });

            migrationBuilder.CreateTable(
                name: "KinhNghiemGiangDays",
                columns: table => new
                {
                    MaKN = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaGV = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    DonVi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ThoiGian = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ChucVu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KinhNghiemGiangDays", x => x.MaKN);
                    table.ForeignKey(
                        name: "FK_KinhNghiemGiangDays_GiangViens_MaGV",
                        column: x => x.MaGV,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LanhDaoNganhs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NamHoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaNganh = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaGV_TruongNganh = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    MaGV_TroLyNganh = table.Column<string>(type: "nvarchar(20)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KetQuaDatDuoc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiemHanChe = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LanhDaoNganhs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LanhDaoNganhs_GiangViens_MaGV_TroLyNganh",
                        column: x => x.MaGV_TroLyNganh,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LanhDaoNganhs_GiangViens_MaGV_TruongNganh",
                        column: x => x.MaGV_TruongNganh,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LanhDaoNganhs_Nganhs_MaNganh",
                        column: x => x.MaNganh,
                        principalTable: "Nganhs",
                        principalColumn: "MaNganh",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KhoaHocs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKhoa = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdNganh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileMoTaCTDT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoLuongSinhVienDauVao = table.Column<int>(type: "int", nullable: false),
                    SoLuongHienTai = table.Column<int>(type: "int", nullable: false),
                    KeHoachHocTap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoLuongMonCoSlide = table.Column<int>(type: "int", nullable: false),
                    SoLuongMonCoGiaoTrinh = table.Column<int>(type: "int", nullable: false),
                    ChuyenNganhId = table.Column<int>(type: "int", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhoaHocs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KhoaHocs_ChuyenNganhs_ChuyenNganhId",
                        column: x => x.ChuyenNganhId,
                        principalTable: "ChuyenNganhs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MonHocs",
                columns: table => new
                {
                    MaMon = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenMon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KTCK = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Slide = table.Column<int>(type: "int", nullable: false),
                    GiaoTrinhUEF = table.Column<int>(type: "int", nullable: false),
                    SoTinChi = table.Column<int>(type: "int", nullable: false),
                    MaKhoa = table.Column<int>(type: "int", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonHocs", x => x.MaMon);
                    table.ForeignKey(
                        name: "FK_MonHocs_KhoaHocs_MaKhoa",
                        column: x => x.MaKhoa,
                        principalTable: "KhoaHocs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DangKyMonDays",
                columns: table => new
                {
                    MaGV = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    MaMon = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DangKyMonDays", x => new { x.MaGV, x.MaMon });
                    table.ForeignKey(
                        name: "FK_DangKyMonDays_GiangViens_MaGV",
                        column: x => x.MaGV,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DangKyMonDays_MonHocs_MaMon",
                        column: x => x.MaMon,
                        principalTable: "MonHocs",
                        principalColumn: "MaMon",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LopHocs",
                columns: table => new
                {
                    MaLop = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaMon = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaHocKy = table.Column<int>(type: "int", nullable: false),
                    SiSo = table.Column<int>(type: "int", nullable: false),
                    DiemQuaTrinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiemGiuaKy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiemCuoiKy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileKetQuaDiem = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NhanXetGiangVien = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LopHocs", x => x.MaLop);
                    table.ForeignKey(
                        name: "FK_LopHocs_HocKys_MaHocKy",
                        column: x => x.MaHocKy,
                        principalTable: "HocKys",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LopHocs_MonHocs_MaMon",
                        column: x => x.MaMon,
                        principalTable: "MonHocs",
                        principalColumn: "MaMon",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietLop_HinhThuc",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaLop = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaHinhThuc = table.Column<int>(type: "int", nullable: false),
                    SoTiet = table.Column<int>(type: "int", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietLop_HinhThuc", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ChiTietLop_HinhThuc_HinhThucLops_MaHinhThuc",
                        column: x => x.MaHinhThuc,
                        principalTable: "HinhThucLops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChiTietLop_HinhThuc_LopHocs_MaLop",
                        column: x => x.MaLop,
                        principalTable: "LopHocs",
                        principalColumn: "MaLop",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PhanCongGiangDays",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaGV = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    MaLop = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayPhanCong = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhanCongGiangDays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhanCongGiangDays_GiangViens_MaGV",
                        column: x => x.MaGV,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PhanCongGiangDays_LopHocs_MaLop",
                        column: x => x.MaLop,
                        principalTable: "LopHocs",
                        principalColumn: "MaLop",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "HocKys",
                columns: new[] { "Id", "NamHoc", "NgayCapNhat", "NgayTao", "TenHocKy", "TrangThai" },
                values: new object[,]
                {
                    { 1, "2024-2025", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8346), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8348), "Học kỳ 1", 1 },
                    { 2, "2024-2025", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8351), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8352), "Học kỳ 2", 1 },
                    { 3, "2024-2025", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8354), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8355), "Học kỳ phụ", 1 },
                    { 4, "2025-2026", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8356), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8357), "Học kỳ 1", 1 },
                    { 5, "2025-2026", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8359), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8359), "Học kỳ 2", 1 }
                });

            migrationBuilder.InsertData(
                table: "HocVis",
                columns: new[] { "MaHocVi", "MaHV", "Mota", "NgayCapNhat", "NgayTao", "TenHocVi", "TrangThai" },
                values: new object[,]
                {
                    { 1, "CN", "Người đã tốt nghiệp chương trình đại học.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8810), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8812), "Cử nhân", 1 },
                    { 2, "ThS", "Người đã tốt nghiệp chương trình đào tạo sau đại học (Master).", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8814), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8816), "Thạc sĩ", 1 },
                    { 3, "TS", "Người đã bảo vệ thành công luận án tiến sĩ (PhD).", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8817), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8818), "Tiến sĩ", 1 },
                    { 4, "PGS.TS", "Chức danh khoa học dành cho giảng viên có thành tích nghiên cứu xuất sắc.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8820), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8821), "Phó Giáo sư - Tiến sĩ", 1 },
                    { 5, "GS.TS", "Chức danh khoa học cao nhất trong hệ thống giáo dục đại học.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8823), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8823), "Giáo sư - Tiến sĩ", 1 }
                });

            migrationBuilder.InsertData(
                table: "KhoaHocs",
                columns: new[] { "Id", "ChuyenNganhId", "FileMoTaCTDT", "IdNganh", "KeHoachHocTap", "MoTa", "NgayCapNhat", "NgayTao", "SoLuongHienTai", "SoLuongMonCoGiaoTrinh", "SoLuongMonCoSlide", "SoLuongSinhVienDauVao", "TenKhoa", "TrangThai" },
                values: new object[,]
                {
                    { 1, null, "CTDT_K2022_SoftwareEng.pdf", "7480201", "KH_K2022_4Years.pdf", "Hệ kỹ sư chính quy - Chuyên ngành Kỹ thuật phần mềm", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8604), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8603), 145, 35, 40, 150, "Khóa 2022", 1 },
                    { 2, null, "CTDT_K2023_CyberSecurity.pdf", "7480202", "KH_K2023_4Years.pdf", "Hệ kỹ sư chính quy - Chuyên ngành An toàn thông tin", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8609), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8609), 118, 25, 30, 120, "Khóa 2023", 1 },
                    { 3, null, "CTDT_K2024_AI.pdf", "7480201", "KH_K2024_4Years.pdf", "Hệ kỹ sư chính quy - Chuyên ngành Trí tuệ nhân tạo", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8616), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8615), 100, 10, 15, 100, "Khóa 2024", 1 }
                });

            migrationBuilder.InsertData(
                table: "Nganhs",
                columns: new[] { "MaNganh", "MoTa", "NgayCapNhat", "NgayTao", "TenNganh", "TrangThai" },
                values: new object[,]
                {
                    { "7210403", "Sáng tạo thẩm mỹ kết hợp công cụ kỹ thuật số để truyền tải thông điệp thị giác.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8696), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8695), "Thiết kế đồ họa", 1 },
                    { "7310109", "Phân tích và vận hành các mô hình kinh tế trong kỷ nguyên chuyển đổi số.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8690), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8690), "Kinh tế số", 1 },
                    { "7320104", "Ứng dụng công nghệ vào thiết kế đồ họa, video và nội dung số sáng tạo.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8693), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8693), "Truyền thông đa phương tiện", 1 },
                    { "7340122", "Kết hợp giữa CNTT và kinh doanh trên nền tảng số.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8687), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8687), "Thương mại điện tử", 1 },
                    { "7340205", "Ứng dụng Blockchain và AI vào các dịch vụ tài chính, ngân hàng hiện đại.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8753), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8752), "Công nghệ tài chính (Fintech)", 1 },
                    { "7340405", "Cầu nối giữa kỹ thuật CNTT và các quy trình quản trị doanh nghiệp hiện đại.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8699), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8698), "Hệ thống thông tin quản lý", 1 },
                    { "7480101", "Nghiên cứu về thuật toán, trí tuệ nhân tạo và các cơ sở khoa học của tính toán hiện đại.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8652), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8651), "Khoa học máy tính", 1 },
                    { "7480102", "Đào tạo chuyên sâu về hạ tầng mạng, quản trị hệ thống và truyền tải dữ liệu số.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8682), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8681), "Mạng máy tính và Truyền thông", 1 },
                    { "7480103", "Tập trung vào quy trình xây dựng, phát triển và bảo trì các hệ thống phần mềm phức tạp.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8676), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8675), "Kỹ thuật phần mềm", 1 },
                    { "7480104", "Nghiên cứu việc thiết kế, vận hành các hệ thống quản lý thông tin trong doanh nghiệp.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8679), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8678), "Hệ thống thông tin", 1 },
                    { "7480105", "Tập trung vào phát triển và quản trị các giải pháp phần mềm cộng đồng.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8768), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8767), "Công nghệ phần mềm mã nguồn mở", 1 },
                    { "7480107", "Nghiên cứu các thuật toán máy học và mô phỏng tư duy con người trên máy tính.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8765), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8765), "Trí tuệ nhân tạo", 1 },
                    { "7480109", "Sử dụng các phương pháp toán học và công cụ AI để khai phá tri thức từ dữ liệu lớn.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8684), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8684), "Khoa học dữ liệu", 1 },
                    { "7480201", "Đào tạo kỹ sư có khả năng phân tích, thiết kế và quản lý các hệ thống phần mềm, mạng máy tính và truyền thông dữ liệu.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8646), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8645), "Công nghệ thông tin", 1 },
                    { "7480202", "Tập trung vào bảo mật hệ thống, phòng chống tấn công mạng và quản lý rủi ro thông tin cho doanh nghiệp.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8649), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8648), "An toàn thông tin", 1 },
                    { "7510406", "Thiết kế và phát triển phần cứng kết hợp lập trình nhúng.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8762), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8761), "Công nghệ kỹ thuật máy tính", 1 },
                    { "7510605", "Tối ưu hóa chuỗi cung ứng bằng các công nghệ tự động hóa và quản lý thông tin.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8756), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8756), "Logistics số", 1 },
                    { "7520216", "Phát triển các thiết bị thông minh và mạng lưới kết nối vạn vật qua cảm biến.", new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8759), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8758), "Internet vạn vật (IoT)", 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietLop_HinhThuc_MaHinhThuc",
                table: "ChiTietLop_HinhThuc",
                column: "MaHinhThuc");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietLop_HinhThuc_MaLop",
                table: "ChiTietLop_HinhThuc",
                column: "MaLop");

            migrationBuilder.CreateIndex(
                name: "IX_ChungChis_GiangVienMaGV",
                table: "ChungChis",
                column: "GiangVienMaGV");

            migrationBuilder.CreateIndex(
                name: "IX_ChuyenNganhs_MaNganh",
                table: "ChuyenNganhs",
                column: "MaNganh");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyLichDays_MaGV",
                table: "DangKyLichDays",
                column: "MaGV");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyMonDays_MaMon",
                table: "DangKyMonDays",
                column: "MaMon");

            migrationBuilder.CreateIndex(
                name: "IX_GiangViens_MaHocVi",
                table: "GiangViens",
                column: "MaHocVi");

            migrationBuilder.CreateIndex(
                name: "IX_GiangViens_UserId",
                table: "GiangViens",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GV_ChuyenMons_ChuyenMonMaChuyenMon",
                table: "GV_ChuyenMons",
                column: "ChuyenMonMaChuyenMon");

            migrationBuilder.CreateIndex(
                name: "IX_GV_ChuyenMons_GiangVienMaGV",
                table: "GV_ChuyenMons",
                column: "GiangVienMaGV");

            migrationBuilder.CreateIndex(
                name: "IX_KhoaHocs_ChuyenNganhId",
                table: "KhoaHocs",
                column: "ChuyenNganhId");

            migrationBuilder.CreateIndex(
                name: "IX_KinhNghiemGiangDays_MaGV",
                table: "KinhNghiemGiangDays",
                column: "MaGV");

            migrationBuilder.CreateIndex(
                name: "IX_LanhDaoNganhs_MaGV_TroLyNganh",
                table: "LanhDaoNganhs",
                column: "MaGV_TroLyNganh");

            migrationBuilder.CreateIndex(
                name: "IX_LanhDaoNganhs_MaGV_TruongNganh",
                table: "LanhDaoNganhs",
                column: "MaGV_TruongNganh");

            migrationBuilder.CreateIndex(
                name: "IX_LanhDaoNganhs_MaNganh",
                table: "LanhDaoNganhs",
                column: "MaNganh");

            migrationBuilder.CreateIndex(
                name: "IX_LopHocs_MaHocKy",
                table: "LopHocs",
                column: "MaHocKy");

            migrationBuilder.CreateIndex(
                name: "IX_LopHocs_MaMon",
                table: "LopHocs",
                column: "MaMon");

            migrationBuilder.CreateIndex(
                name: "IX_MonHocs_MaKhoa",
                table: "MonHocs",
                column: "MaKhoa");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCongGiangDays_MaGV",
                table: "PhanCongGiangDays",
                column: "MaGV");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCongGiangDays_MaLop",
                table: "PhanCongGiangDays",
                column: "MaLop");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "ChiTietLop_HinhThuc");

            migrationBuilder.DropTable(
                name: "ChungChis");

            migrationBuilder.DropTable(
                name: "DangKyLichDays");

            migrationBuilder.DropTable(
                name: "DangKyMonDays");

            migrationBuilder.DropTable(
                name: "GV_ChuyenMons");

            migrationBuilder.DropTable(
                name: "KinhNghiemGiangDays");

            migrationBuilder.DropTable(
                name: "LanhDaoNganhs");

            migrationBuilder.DropTable(
                name: "PhanCongGiangDays");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "HinhThucLops");

            migrationBuilder.DropTable(
                name: "ChuyenMons");

            migrationBuilder.DropTable(
                name: "GiangViens");

            migrationBuilder.DropTable(
                name: "LopHocs");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "HocVis");

            migrationBuilder.DropTable(
                name: "HocKys");

            migrationBuilder.DropTable(
                name: "MonHocs");

            migrationBuilder.DropTable(
                name: "KhoaHocs");

            migrationBuilder.DropTable(
                name: "ChuyenNganhs");

            migrationBuilder.DropTable(
                name: "Nganhs");
        }
    }
}
