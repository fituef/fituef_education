using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDeXuat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "PhanHoi",
                table: "DeXuatGiangVien",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4030), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4029) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4033), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4032) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4035), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4035) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4037), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4037) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1084), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1064) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1100), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1099) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1106), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1106) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4092), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4096) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4100), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4103) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2111), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2115) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2117), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2119) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2120), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2122) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2123), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2125) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2126), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2128) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2129), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2131) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2132), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2134) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2135), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2137) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2173), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2175) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2177), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2178) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2180), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2181) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2183), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2184) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2187), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2189) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2190), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2192) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2193), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2195) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2197), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2199) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2200), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2202) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2203), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2205) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2206), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2208) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2209), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2211) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2212), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2214) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2215), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2217) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2218), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2220) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2221), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2223) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2224), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2225) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2227), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2228) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2230), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2232) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2234), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2236) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1908), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1913) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1915), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1917) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1918), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1919) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1921), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1922) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1924), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1925) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1191), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1203) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1238), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1239) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1241), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1242) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1245), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1246) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1248), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1249) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1723), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1727) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1731), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1732) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1734), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1736) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1738), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1739) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1741), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1742) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1320), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1319) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1325), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1324) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1330), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1329) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1774), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1776) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1778), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1780) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1782), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1783) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1785), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1787) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1789), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1791) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1792), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1794) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1796), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1798) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1800), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1801) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1803), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1806) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(3680), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(3631) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(3685), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(3684) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(3688), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(3687) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2507), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2509) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2511), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2513) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2515), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2516) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2517), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2518) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2520), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2521) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2457), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2457) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2461), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2460) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1974), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1983) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1986), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1989) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2026), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2028) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2031), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2033) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2035), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2038) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2041), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2047) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2050), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2052) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2278), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2280) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2283), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2285) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2288), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2290) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2292), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2294) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2297), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2299) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2301), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2303) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2393), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2396) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2399), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2401) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2403), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2405) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2408), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2411) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2464), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2464) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2450), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2449) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2454), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2453) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1629), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1628) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1494), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1494) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1624), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1623) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1490), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1489) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1637), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1637) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1633), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1633) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1428), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1428) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1482), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1481) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1474), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1473) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1478), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1477) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1662), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1660) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1657), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1656) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1486), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1486) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1417), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1416) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1422), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1421) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1651), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1651) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1642), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1641) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1647), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1646) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1858), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1857) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1863), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1862) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2634), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2639) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2641), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2643) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2644), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2646) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2647), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2648) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2650), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2651) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2653), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2654) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2655), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2657) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2658), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2659) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2661), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2662) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2664), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2665) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2579), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2579) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2585), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2585) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2588), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2587) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2590), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2589) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2592), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2591) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "PhanHoi",
                table: "DeXuatGiangVien",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2206), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2204) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2209), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2209) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2211), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2210) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2212), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2212) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9664), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9646) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9677), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9677) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9685), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9685) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2284), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2288) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2292), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2294) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(496), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(500) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(502), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(504) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(505), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(506) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(508), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(509) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(510), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(511) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(513), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(514) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(515), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(517) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(518), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(519) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(550), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(551) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(553), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(554) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(556), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(557) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(558), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(560) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(561), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(562) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(563), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(565) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(566), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(567) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(569), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(570) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(571), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(572) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(574), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(575) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(576), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(578) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(579), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(580) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(581), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(583) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(584), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(585) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(587), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(588) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(590), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(592) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(593), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(594) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(596), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(597) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(598), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(599) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(601), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(602) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(246), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(249) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(251), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(252) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(254), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(255) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(257), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(258) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(259), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(260) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9749), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9752) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9780), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9782) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9784), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9785) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9787), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9788) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9790), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9791) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(93), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(97) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(99), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(100) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(101), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(102) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(104), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(105) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(106), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(107) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9842), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9841) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9847), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9847) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9851), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9851) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(132), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(135) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(137), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(138) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(140), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(142) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(143), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(145) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(147), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(148) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(150), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(153) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(154), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(156) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(158), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(159) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(161), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(163) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(1544), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(1505) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(1549), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(1549) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(1552), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(1551) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(852), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(855) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(857), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(858) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(859), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(860) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(862), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(863) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(864), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(865) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(805), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(805) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(808), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(808) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(303), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(311) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(313), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(316) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(318), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(321) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(427), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(430) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(432), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(434) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(436), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(438) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(440), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(442) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(634), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(637) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(639), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(641) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(644), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(646) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(648), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(650) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(651), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(653) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(655), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(657) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(660), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(664) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(666), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(668) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(761), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(764) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(766), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(768) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(811), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(811) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(799), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(798) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(802), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(802) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9952), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9951) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9945), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9945) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9948), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9948) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9942), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9941) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(2), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(1) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9998), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9997) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9903), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9902) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9935), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9934) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9928), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9927) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9932), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9931) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(50), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(49) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(46), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(46) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9938), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9938) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9895), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9894) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9899), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9899) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(13), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(12) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(6), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(5) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(10), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(9) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(197), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(197) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(201), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(201) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(959), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(963) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(965), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(966) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(968), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(969) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(970), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(971) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(972), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(974) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(975), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(976) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(977), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(979) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(980), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(981) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(982), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(984) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(985), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(986) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(912), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(911) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(917), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(916) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(919), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(919) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(921), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(920) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(923), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(922) });
        }
    }
}
