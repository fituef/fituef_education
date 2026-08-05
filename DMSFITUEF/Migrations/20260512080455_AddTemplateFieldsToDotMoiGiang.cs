using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class AddTemplateFieldsToDotMoiGiang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DotMoiGiangs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHocKy = table.Column<int>(type: "int", nullable: false),
                    TenDot = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DotSo = table.Column<int>(type: "int", nullable: false),
                    TruongDonVi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    HieuTruong = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NgayKyPhuLuc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayNopDeThi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TemplateFileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    TemplateFilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TemplateUploadedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DotMoiGiangs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DotMoiGiangs_HocKys_MaHocKy",
                        column: x => x.MaHocKy,
                        principalTable: "HocKys",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(9146), new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(9145) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(9150), new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(9150) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(9152), new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(9152) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(9154), new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(9153) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(888), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(849) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(917), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(916) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(925), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(925) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(9190), new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(9194) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(9198), new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(9199) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2077), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2083) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2084), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2086) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2087), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2089) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2090), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2092) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2093), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2094) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2095), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2097) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2098), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2099) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2100), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2101) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2133), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2134) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2136), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2137) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2138), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2140) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2141), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2142) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2143), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2144) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2146), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2147) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2148), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2150) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2151), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2152) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2153), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2154) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2156), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2157) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2158), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2159) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2161), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2162) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2163), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2164) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2165), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2166) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2168), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2169) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2170), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2171) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2172), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2174) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2175), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2176) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2177), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2178) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2180), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2181) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1921), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1925) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1927), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1928) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1930), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1932) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1933), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1934) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1936), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1937) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1083), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1089) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1128), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1129) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1131), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1132) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1134), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1135) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1137), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1138) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1730), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1735) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1737), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1738) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1739), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1740) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1742), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1743) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1745), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1746) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1234), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1233) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1239), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1238) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1243), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1242) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1779), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1781) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1783), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1784) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1786), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1787) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1789), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1790) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1792), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1794) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1796), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1798) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1799), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1801) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1803), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1804) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1805), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1807) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(8889), new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(8874) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(8895), new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(8895) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(8897), new DateTime(2026, 5, 12, 15, 4, 53, 510, DateTimeKind.Local).AddTicks(8897) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2370), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2377) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2378), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2379) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2381), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2382) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2383), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2384) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2386), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2387) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2325), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2324) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2332), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2331) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1989), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1998) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2001), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2004) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2006), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2008) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2010), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2011) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2014), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2016) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2018), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2019) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2022), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2024) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2232), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2235) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2238), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2239) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2241), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2244) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2246), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2248) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2250), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2252) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2254), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2256) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2261), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2263) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2265), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2267) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2269), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2270) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2272), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2274) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2335), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2334) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2318), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2314) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2322), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2321) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1662), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1662) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1655), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1655) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1659), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1658) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1652), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1651) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1669), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1668) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1666), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1665) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1327), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1327) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1643), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1643) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1636), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1636) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1640), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1639) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1685), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1684) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1681), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1681) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1648), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1648) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1320), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1319) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1324), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1323) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1678), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1678) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1672), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1671) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1675), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1675) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1850), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1849) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1861), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(1861) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2530), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2535) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2537), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2541) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2542), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2543) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2553), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2554) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2556), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2557) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2558), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2559) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2560), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2561) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2563), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2564) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2565), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2566) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2567), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2568) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2455), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2455) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2459), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2459) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2461), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2461) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2463), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2463) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2465), new DateTime(2026, 5, 12, 15, 4, 53, 514, DateTimeKind.Local).AddTicks(2465) });

            migrationBuilder.CreateIndex(
                name: "IX_DotMoiGiangs_MaHocKy_DotSo",
                table: "DotMoiGiangs",
                columns: new[] { "MaHocKy", "DotSo" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DotMoiGiangs");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(7146), new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(7145) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(7150), new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(7149) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(7152), new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(7151) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(7153), new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(7153) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2128), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2106) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2154), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2152) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2159), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2159) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(7198), new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(7203) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(7205), new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(7207) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3152), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3158) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3160), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3161) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3163), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3164) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3166), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3167) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3168), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3170) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3171), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3173) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3174), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3175) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3177), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3178) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3212), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3213) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3215), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3216) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3232), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3233) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3235), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3236) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3238), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3239) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3240), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3242) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3243), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3245) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3246), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3247) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3249), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3250) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3251), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3253) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3254), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3255) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3257), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3258) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3260), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3261) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3262), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3264) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3265), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3266) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3268), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3269) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3270), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3272) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3273), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3274) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3276), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3277) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3279), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3280) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2967), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2972) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2973), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2975) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2976), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2978) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2979), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2980) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2982), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2983) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2328), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2331) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2395), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2396) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2400), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2401) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2404), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2405) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2407), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2408) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2727), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2730) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2733), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2734) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2736), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2737) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2739), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2740) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2751), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2752) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2491), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2490) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2496), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2496) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2501), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2500) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2792), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2794) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2796), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2798) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2799), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2801) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2804), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2806) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2807), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2809) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2811), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2812) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2814), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2818) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2819), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2821) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2823), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2825) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(6774), new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(6761) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(6780), new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(6780) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(6783), new DateTime(2026, 5, 8, 13, 15, 0, 815, DateTimeKind.Local).AddTicks(6782) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3502), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3504) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3509), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3510) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3512), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3513) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3514), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3515) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3517), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3518) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3434), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3434) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3438), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3437) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3053), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3062) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3065), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3067) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3069), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3072) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3074), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3076) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3078), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3080) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3084), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3086) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3089), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3092) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3339), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3344) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3346), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3348) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3351), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3353) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3355), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3357) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3359), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3361) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3363), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3365) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3367), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3369) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3371), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3373) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3375), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3379) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3381), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3383) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3441), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3440) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3427), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3425) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3431), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3431) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2632), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2631) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2624), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2624) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2628), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2627) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2621), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2620) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2639), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2638) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2635), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2635) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2571), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2571) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2613), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2612) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2604), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2603) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2609), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2608) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2658), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2657) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2653), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2653) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2617), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2616) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2563), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2562) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2567), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2567) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2650), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2649) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2643), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2642) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2646), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2646) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2884), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2883) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2887), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2887) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3644), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3649) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3653), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3654) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3656), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3657) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3659), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3660) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3661), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3663) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3664), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3665) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3667), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3668) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3669), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3671) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3672), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3673) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3675), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3676) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3583), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3583) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3589), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3588) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3591), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3590) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3593), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3592) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3595), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(3594) });
        }
    }
}
