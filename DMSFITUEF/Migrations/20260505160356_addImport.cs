using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class addImport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ImportTKBMoiGiangs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNV = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenDayDuNV = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaMH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenMH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NhomTo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenLop = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SiSoDDK = table.Column<int>(type: "int", nullable: true),
                    TongSoSV = table.Column<int>(type: "int", nullable: true),
                    ThuKieuSo = table.Column<int>(type: "int", nullable: true),
                    TietBD = table.Column<int>(type: "int", nullable: true),
                    SoTiet = table.Column<int>(type: "int", nullable: true),
                    GioHoc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaPH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LoaiBuoi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DSTuanHoc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayBD = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayKT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TuanBD = table.Column<int>(type: "int", nullable: true),
                    TuanKT = table.Column<int>(type: "int", nullable: true),
                    TongTietTKB = table.Column<int>(type: "int", nullable: true),
                    MaHocKy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SheetName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayImport = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DaXuLy = table.Column<bool>(type: "bit", nullable: false),
                    LoiXuLy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportTKBMoiGiangs", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6720), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6717) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6724), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6724) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6727), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6726) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6729), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6729) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6975), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6974) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6995), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6994) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7003), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7002) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6833), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6840) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6893), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6896) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8177), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8185) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8187), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8189) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8194), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8197) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8198), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8200) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8203), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8204) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8206), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8208) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8211), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8213) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8215), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8216) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8300), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8302) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8304), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8306) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8310), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8312) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8315), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8316) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8318), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8320) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8322), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8328) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8329), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8331) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8333), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8334) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8336), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8338) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8341), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8343) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8345), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8349) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8352), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8354) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8356), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8358) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8360), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8361) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8363), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8365) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8366), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8368) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8370), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8374) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8376), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8378) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8380), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8381) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8383), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8385) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7931), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7936) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7939), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7941) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7944), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7945) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7947), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7949) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7951), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7952) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7081), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7084) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7124), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7126) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7130), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7132) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7134), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7136) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7140), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7142) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7642), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7646) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7649), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7652) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7654), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7656) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7658), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7659) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7661), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7663) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7306), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7305) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7320), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7319) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7326), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7324) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7723), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7727) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7730), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7732) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7735), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7737) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7739), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7741) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7743), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7745) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7748), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7750) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7752), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7756) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7758), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7760) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7762), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7765) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(5536), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(5503) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(5550), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(5549) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(5554), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(5553) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8758), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8761) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8764), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8765) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8768), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8770) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8773), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8774) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8777), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8779) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8655), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8654) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8677), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8676) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8041), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8054) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8060), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8064) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8068), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8071) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8074), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8077) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8083), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8086) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8089), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8092) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8096), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8099) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8484), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8489) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8495), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8498) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8502), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8505) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8509), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8512) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8515), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8519) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8522), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8525) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8529), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8532) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8535), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8538) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8543), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8546) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8549), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8552) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8682), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8681) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8624), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8623) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8649), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8648) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7513), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7512) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7504), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7503) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7508), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7508) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7498), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7497) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7526), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7524) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7519), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7518) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7421), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7420) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7487), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7487) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7478), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7477) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7483), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7482) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7552), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7551) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7547), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7546) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7493), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7492) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7409), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7408) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7415), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7415) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7542), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7541) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7530), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7530) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7535), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7535) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7837), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7836) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7844), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7843) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8979), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8986) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8988), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8991) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8993), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8995) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8997), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8999) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9001), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9003) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9005), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9007) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9009), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9011) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9013), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9015) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9017), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9018) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9021), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9022) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8878), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8877) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8886), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8885) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8889), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8888) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8891), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8891) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8894), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8893) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ImportTKBMoiGiangs");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7816), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7815) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7819), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7819) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7822), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7821) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7823), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7823) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7900), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7900) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7914), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7914) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7919), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7919) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7859), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7863) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7866), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7868) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8552), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8557) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8558), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8560) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8562), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8563) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8565), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8566) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8568), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8569) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8570), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8572) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8573), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8575) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8576), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8578) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8605), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8607) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8609), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8610) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8612), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8613) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8615), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8616) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8617), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8619) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8620), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8622) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8623), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8624) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8626), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8627) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8629), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8630) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8632), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8633) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8634), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8636) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8637), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8639) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8640), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8642) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8643), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8644) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8646), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8647) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8649), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8650) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8651), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8655) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8656), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8658) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8659), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8661) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8662), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8664) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8425), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8428) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8430), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8432) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8434), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8435) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8445), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8446) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8447), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8449) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7947), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7952) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7997), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7998) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8000), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8001) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8003), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8004) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8006), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8007) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8280), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8283) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8285), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8287) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8288), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8289) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8291), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8292) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8294), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8295) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8089), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8089) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8095), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8094) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8101), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8099) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8322), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8324) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8326), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8328) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8329), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8331) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8333), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8335) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8336), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8338) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8339), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8341) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8343), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8346) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8347), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8349) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8351), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8352) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7451), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7405) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7456), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7456) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7459), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7459) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8833), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8836) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8837), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8839) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8840), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8842) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8843), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8844) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8846), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8847) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8794), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8793) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8797), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8797) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8483), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8491) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8494), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8497) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8499), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8502) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8504), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8506) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8509), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8512) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8514), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8516) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8518), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8520) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8704), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8707) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8709), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8711) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8722), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8724) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8726), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8728) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8730), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8732) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8735), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8737) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8739), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8741) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8743), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8746) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8749), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8751) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8753), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8755) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8801), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8800) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8787), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8786) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8790), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8790) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8209), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8209) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8203), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8202) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8206), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8205) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8199), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8198) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8216), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8216) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8213), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8212) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8147), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8146) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8192), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8191) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8184), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8184) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8188), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8188) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8235), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8234) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8231), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8231) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8195), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8195) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8138), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8138) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8142), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8142) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8228), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8227) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8220), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8219) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8223), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8223) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8383), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8383) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8387), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8386) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8922), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8926) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8928), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8930) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8931), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8933) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8934), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8935) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8937), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8938) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8940), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8941) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8942), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8943) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8945), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8946) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8947), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8949) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8950), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8951) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8880), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8879) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8884), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8884) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8886), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8886) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8888), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8888) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8890), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8890) });
        }
    }
}
