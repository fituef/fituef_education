using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class initTokenTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PasswordResetTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpiredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PasswordResetTokens", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3421), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3420) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3424), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3424) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3426), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3426) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3428), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3427) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1430), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1424) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1442), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1442) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1446), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1446) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3456), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3461) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3464), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3465) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2061), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2065) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2066), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2068) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2069), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2070) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2071), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2072) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2074), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2075) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2076), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2077) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2078), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2079) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2081), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2082) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2105), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2106) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2108), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2109) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2110), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2111) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2112), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2114) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2116), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2117) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2118), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2119) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2121), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2122) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2123), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2124) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2125), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2126) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2127), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2129) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2130), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2131) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2132), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2133) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2134), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2135) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2136), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2138) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2139), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2140) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2141), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2142) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2143), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2144) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2146), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2147) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2148), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2149) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2151), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2152) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1959), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1962) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1963), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1965) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1966), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1967) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1968), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1969) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1971), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1972) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1491), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1493) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1496), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1497) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1499), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1499) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1501), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1502) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1504), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1505) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1763), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1767) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1768), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1770) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1771), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1772) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1774), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1775) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1776), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1777) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1541), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1540) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1612), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1611) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1616), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1616) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1801), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1803) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1805), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1806) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1808), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1809) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1811), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1812) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1814), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1815) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1817), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1818) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1820), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1821) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1823), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1824) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1883), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1886) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3285), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3270) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3289), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3289) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3292), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3291) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2364), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2366) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2367), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2368) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2370), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2370) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2372), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2373) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2374), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2375) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2326), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2325) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2329), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2328) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1999), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2005) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2008), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2010) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2012), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2014) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2016), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2018) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2020), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2022) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2024), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2026) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2028), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2030) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2257), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2259) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2261), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2263) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2265), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2267) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2268), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2270) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2272), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2274) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2275), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2277) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2279), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2281) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2282), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2284) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2286), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2288) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2289), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2292) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2331), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2331) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2319), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2319) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2323), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2322) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1703), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1702) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1697), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1696) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1700), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1699) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1694), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1693) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1709), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1709) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1706), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1705) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1657), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1656) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1687), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1687) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1681), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1680) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1684), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1684) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1725), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1724) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1722), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1721) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1690), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1690) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1650), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1649) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1653), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1653) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1719), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1718) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1713), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1712) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1716), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1715) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1922), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1922) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1925), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1925) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2487), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2491) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2493), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2494) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2495), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2496) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2497), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2498) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2500), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2501) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2502), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2503) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2504), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2505) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2506), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2507) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2508), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2510) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2511), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2512) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2404), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2404) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2408), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2408) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2411), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2410) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2412), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2412) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2414), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2414) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PasswordResetTokens");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8272), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8271) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8281), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8280) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8286), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8283) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8288), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8288) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5209), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5188) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5231), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5230) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5238), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5237) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8370), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8377) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8383), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8385) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6400), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6404) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6406), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6408) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6410), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6411) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6413), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6414) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6416), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6417) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6419), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6420) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6422), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6423) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6425), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6426) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6457), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6459) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6461), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6462) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6464), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6465) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6467), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6468) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6469), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6471) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6472), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6474) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6475), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6476) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6478), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6481) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6482), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6483) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6485), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6486) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6488), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6489) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6491), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6492) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6494), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6495) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6497), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6498) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6500), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6501) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6502), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6504) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6505), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6507) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6508), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6509) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6511), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6512) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6514), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6515) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6213), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6216) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6219), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6221) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6223), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6224) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6226), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6226) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6228), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6230) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5345), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5348) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5394), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5395) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5399), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5400) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5403), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5404) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5408), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5409) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5916), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5920) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5923), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5925) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5928), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5930) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5932), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5933) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5937), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5939) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5489), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5488) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5629), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5628) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5634), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5634) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5985), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5988) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5991), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5993) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5995), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5997) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6000), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6002) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6005), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6007) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6010), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6012) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6014), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6017) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6019), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6021) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6104), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6107) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(7711), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(7689) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(7719), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(7716) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(7723), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(7722) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6731), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6732) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6735), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6736) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6738), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6739) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6740), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6741) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6743), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6744) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6683), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6682) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6687), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6686) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6303), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6312) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6315), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6317) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6320), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6322) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6324), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6327) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6329), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6331) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6333), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6336) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6338), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6340) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6602), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6605) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6608), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6611) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6613), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6615) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6618), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6620) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6622), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6624) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6627), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6629) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6631), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6633) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6635), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6637) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6639), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6641) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6643), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6646) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6690), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6690) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6676), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6675) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6680), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6679) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5809), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5808) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5799), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5798) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5803), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5803) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5792), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5792) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5819), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5818) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5813), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5813) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5728), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5727) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5782), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5781) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5770), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5769) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5776), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5775) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5845), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5845) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5839), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5839) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5788), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5787) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5717), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5716) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5723), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5722) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5834), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5833) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5823), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5823) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5829), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5829) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6163), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6163) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6167), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6167) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6884), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6888) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6890), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6891) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6893), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6894) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6896), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6898) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6899), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6901) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6902), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6903) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6905), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6906) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6908), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6909) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6910), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6911) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6913), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6914) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6788), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6788) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6792), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6792) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6795), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6794) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6797), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6796) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6799), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6798) });
        }
    }
}
