using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMoiGiang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LopHocPhan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHocKy = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    MaMH = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TenMH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NhomTo = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TenLop = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SiSoDangKy = table.Column<int>(type: "int", nullable: true),
                    TongSoSinhVien = table.Column<int>(type: "int", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LopHocPhan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LichHocPhan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LopHocPhanId = table.Column<int>(type: "int", nullable: false),
                    ThuKieuSo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TietBD = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoTiet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GioHoc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaPH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenPH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DSTuanHoc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayBD = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayKT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TuanBD = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TuanKT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TongTietTKB = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichHocPhan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichHocPhan_LopHocPhan_LopHocPhanId",
                        column: x => x.LopHocPhanId,
                        principalTable: "LopHocPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PhanCongGiangVien",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LopHocPhanId = table.Column<int>(type: "int", nullable: false),
                    GiangVienId = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayPhanCong = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhanCongGiangVien", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhanCongGiangVien_GiangViens_GiangVienId",
                        column: x => x.GiangVienId,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PhanCongGiangVien_LopHocPhan_LopHocPhanId",
                        column: x => x.LopHocPhanId,
                        principalTable: "LopHocPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3942), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3941) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3945), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3944) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3947), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3946) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3948), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3948) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3624), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3612) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3638), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3638) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3642), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3642) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3978), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3981) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3984), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3986) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4199), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4203) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4205), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4206) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4208), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4209) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4210), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4212) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4213), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4214) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4215), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4217) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4218), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4219) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4220), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4222) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4246), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4248) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4250), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4251) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4252), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4254) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4255), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4256) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4257), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4259) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4260), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4261) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4262), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4264) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4265), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4266) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4267), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4268) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4270), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4271) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4272), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4273) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4275), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4276) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4277), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4278) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4279), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4281) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4282), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4283) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4284), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4286) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4288), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4289) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4290), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4291) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4292), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4294) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4295), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4296) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4079), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4082) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4083), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4085) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4086), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4087) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4089), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4090) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4091), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4092) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3685), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3687) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3713), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3714) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3716), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3717) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3718), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3719) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3721), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3721) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3945), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3948) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3950), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3951) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3953), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3954) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3955), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3956) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3958), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3960) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3764), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3763) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3769), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3768) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3774), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3773) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3983), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3985) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3987), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3989) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3990), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3992) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3993), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3995) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3996), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3998) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4000), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4002) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4004), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4005) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4007), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4008) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4010), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4011) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3628), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3613) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3632), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3632) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3635), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3634) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4448), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4451) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4452), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4453) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4455), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4456) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4458), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4458) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4460), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4461) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4411), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4411) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4414), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4414) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4126), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4133) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4135), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4137) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4140), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4142) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4143), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4146) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4149), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4150) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4153), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4155) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4157), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4158) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4333), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4336) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4338), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4340) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4342), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4344) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4345), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4347) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4349), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4351) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4353), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4355) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4357), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4359) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4360), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4363) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4365), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4367) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4369), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4371) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4417), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4416) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4398), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4398) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4408), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4408) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3872), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3872) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3866), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3865) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3869), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3868) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3863), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3862) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3879), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3878) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3876), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3875) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3826), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3825) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3856), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3856) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3848), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3847) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3852), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3851) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3904), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3904) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3893), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3892) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3859), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3859) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3818), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3817) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3822), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3821) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3889), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3889) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3882), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3881) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3886), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3886) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4044), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4043) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4047), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4047) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4545), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4549) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4551), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4552) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4554), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4555) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4556), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4557) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4559), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4560) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4561), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4562) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4563), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4564) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4566), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4567) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4568), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4569) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4570), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4572) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4503), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4502) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4508), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4508) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4510), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4510) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4512), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4512) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4514), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4513) });

            migrationBuilder.CreateIndex(
                name: "IX_LichHocPhan_LopHocPhanId",
                table: "LichHocPhan",
                column: "LopHocPhanId");

            migrationBuilder.CreateIndex(
                name: "IX_LopHocPhan_MaHocKy_MaMH_NhomTo",
                table: "LopHocPhan",
                columns: new[] { "MaHocKy", "MaMH", "NhomTo" });

            migrationBuilder.CreateIndex(
                name: "IX_PhanCongGiangVien_GiangVienId",
                table: "PhanCongGiangVien",
                column: "GiangVienId");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCongGiangVien_LopHocPhanId",
                table: "PhanCongGiangVien",
                column: "LopHocPhanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LichHocPhan");

            migrationBuilder.DropTable(
                name: "PhanCongGiangVien");

            migrationBuilder.DropTable(
                name: "LopHocPhan");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6288), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6287) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6290), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6290) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6292), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6292) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6294), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6294) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2478), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2466) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2515), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2514) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2522), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2521) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6331), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6335) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6343), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6345) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3449), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3453) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3455), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3456) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3458), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3459) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3461), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3462) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3464), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3465) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3466), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3468) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3469), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3470) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3472), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3473) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3540), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3543) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3544), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3546) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3554), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3556) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3557), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3558) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3560), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3561) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3562), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3564) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3565), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3566) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3568), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3569) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3570), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3572) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3573), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3574) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3576), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3578) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3579), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3580) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3582), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3583) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3585), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3586) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3587), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3588) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3590), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3592) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3594), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3595) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3596), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3597) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3599), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3600) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3602), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3603) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3296), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3300) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3302), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3303) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3305), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3306) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3308), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3309) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3311), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3311) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2701), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2704) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2730), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2732) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2734), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2735) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2737), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2737) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2739), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2740) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3009), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3013) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3015), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3016) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3018), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3019) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3020), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3022) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3023), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3024) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2807), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2806) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2812), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2812) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2817), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2816) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3063), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3065) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3067), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3069) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3070), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3072) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3074), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3075) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3077), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3079) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3080), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3084) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3085), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3087) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3089), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3090) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3092), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3094) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(5959), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(5940) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(5965), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(5965) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(5968), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(5967) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3805), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3809) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3811), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3812) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3814), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3815) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3816), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3817) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3819), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3820) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3749), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3748) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3752), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3751) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3364), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3372) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3375), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3378) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3380), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3382) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3384), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3386) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3389), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3391) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3393), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3395) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3397), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3400) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3660), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3663) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3665), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3667) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3670), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3672) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3674), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3676) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3677), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3680) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3682), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3684) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3686), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3688) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3691), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3693) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3695), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3697) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3698), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3702) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3755), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3755) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3741), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3740) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3745), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3745) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2936), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2935) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2927), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2927) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2931), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2930) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2924), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2923) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2943), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2942) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2939), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2939) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2878), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2877) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2917), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2916) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2910), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2909) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2913), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2913) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2961), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2961) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2958), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2958) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2920), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2920) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2870), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2869) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2874), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2873) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2955), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2954) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2946), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2946) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2951), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2951) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3248), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3247) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3252), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3252) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3920), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3924) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3926), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3927) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3929), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3931) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3932), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3933) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3934), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3936) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3937), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3938) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3939), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3941) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3942), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3943) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3945), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3946) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3947), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3948) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3867), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3867) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3873), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3872) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3875), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3875) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3877), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3877) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3879), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3879) });
        }
    }
}
