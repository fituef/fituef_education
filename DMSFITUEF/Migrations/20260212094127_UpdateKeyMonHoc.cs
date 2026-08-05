using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class UpdateKeyMonHoc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Id",
                table: "MonHocs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6345), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6348) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6350), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6351) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6353), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6354) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6355), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6357) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6358), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6359) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6360), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6362) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6363), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6364) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6365), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6367) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6393), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6395) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6396), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6397) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6399), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6400) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6401), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6402) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6404), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6405) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6406), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6407) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6409), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6410) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6411), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6412) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6414), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6415) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6416), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6417) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6419), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6420) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6421), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6422) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6423), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6425) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6426), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6427) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6428), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6431) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6432), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6433) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6434), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6435) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6437), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6438) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6439), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6440) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6441), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6443) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6230), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6234) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6236), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6237) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6239), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6240) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6241), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6242) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6244), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6245) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5619), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5625) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5638), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5639) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5641), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5642) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5644), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5645) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5646), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5647) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6116), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6118) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6119), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6121) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6122), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6124) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6125), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6126) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6128), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6129) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5948), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5948) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5953), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5953) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5958), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5957) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6154), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6156) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6157), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6159) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6161), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6163) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6164), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6166) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6167), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6169) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6170), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6172) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6174), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6175) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6177), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6179) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6180), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6182) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6592), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6596) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6598), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6599) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6600), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6601) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6603), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6604) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6605), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6606) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "AI2401",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6557), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6556) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "CS2502",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6559), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6559) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT001",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6284), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6292) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT002",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6294), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6296) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT003",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6299), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6300) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT004",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6302), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6304) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT005",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6306), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6307) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT006",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6309), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6311) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT007",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6313), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6314) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT008",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6480), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6482) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT009",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6484), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6485) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT010",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6487), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6489) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT011",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6497), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6499) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT012",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6501), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6502) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT013",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6504), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6506) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT014",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6507), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6509) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT015",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6511), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6513) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT016",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6515), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6517) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT017",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6519), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6520) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT1501",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6562), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6561) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT2201",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6551), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6551) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT2305",
                columns: new[] { "Id", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6554), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6554) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6055), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6054) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6049), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6047) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6052), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6051) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6045), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6044) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6061), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6061) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6058), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6057) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6004), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6003) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6038), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6038) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6031), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6031) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6035), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6034) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6077), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6076) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6073), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6073) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6041), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6041) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5997), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5996) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6001), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6000) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6070), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6070) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6064), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6064) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6067), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6067) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2720), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2728) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2731), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2733) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2734), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2735) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2737), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2738) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2740), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2741) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2742), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2743) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2744), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2746) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2747), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2748) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2749), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2750) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2752), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2753) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6642), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6641) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6647), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6647) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6649), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6649) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6651), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6651) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6654), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6654) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Id",
                table: "MonHocs");

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(696), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(700) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(702), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(704) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(705), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(706) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(708), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(709) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(711), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(712) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(722), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(723) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(724), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(726) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(727), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(728) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(756), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(758) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(760), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(761) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(763), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(764) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(765), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(767) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(768), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(769) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(771), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(772) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(773), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(775) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(776), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(777) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(779), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(780) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(782), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(783) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(784), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(785) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(787), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(788) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(790), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(791) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(792), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(794) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(795), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(796) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(797), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(799) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(801), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(803) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(804), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(805) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(807), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(808) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(810), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(811) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(549), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(552) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(554), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(555) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(557), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(558) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(560), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(561) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(562), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(563) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9470), new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9474) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9478), new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9479) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9481), new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9482) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9484), new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9485) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9486), new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9487) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(406), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(412) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(414), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(415) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(417), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(418) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(420), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(421) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(423), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(424) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(167), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(166) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(172), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(171) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(176), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(176) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(455), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(457) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(458), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(460) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(462), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(463) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(466), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(468) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(470), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(471) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(474), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(475) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(477), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(479) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(480), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(482) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(483), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(485) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(991), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(994) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(996), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(997) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(998), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(999) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1002), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1003) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1005), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1006) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(941), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(940) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(943), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(943) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(629), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(637) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(639), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(641) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(643), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(646) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(648), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(650) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(652), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(653) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(656), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(657) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(660), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(661) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(853), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(855) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(859), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(861) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(864), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(866) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(868), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(870) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(872), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(873) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(875), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(877) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(879), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(880) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(882), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(884) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(886), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(887) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(889), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(892) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(946), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(946) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(935), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(934) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(938), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(937) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(304), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(303) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(296), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(295) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(299), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(299) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(293), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(292) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(310), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(309) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(307), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(306) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(247), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(246) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(286), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(286) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(278), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(278) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(283), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(283) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(349), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(349) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(346), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(345) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(290), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(289) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(239), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(239) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(244), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(243) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(343), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(342) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(336), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(335) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(339), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(338) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5392), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5397) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5399), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5401) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5402), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5403) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5405), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5406) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5407), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5408) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5410), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5411) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5412), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5414) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5415), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5416) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5417), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5419) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5420), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5421) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1049), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1048) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1057), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1056) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1059), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1059) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1062), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1061) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1064), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1063) });
        }
    }
}
