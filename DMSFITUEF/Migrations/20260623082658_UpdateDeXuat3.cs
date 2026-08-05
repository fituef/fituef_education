using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDeXuat3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2509), new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2508) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2512), new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2511) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2514), new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2513) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2515), new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2515) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4441), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4424) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4458), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4457) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4462), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4462) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2583), new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2586) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2588), new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2590) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5269), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5274) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5275), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5276) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5278), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5279) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5280), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5281) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5283), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5284) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5285), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5286) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5288), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5289) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5290), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5291) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5318), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5319) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5321), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5322) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5323), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5324) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5326), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5327) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5385), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5386) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5388), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5389) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5390), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5392) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5394), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5395) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5396), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5397) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5399), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5400) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5401), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5402) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5403), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5405) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5406), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5407) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5408), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5410) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5411), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5412) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5413), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5414) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5415), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5417) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5418), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5419) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5420), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5421) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5422), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5424) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5135), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5138) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5140), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5141) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5143), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5144) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5146), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5146) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5148), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5149) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4536), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4539) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4599), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4601) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4603), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4604) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4606), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4607) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4609), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4610) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4845), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4848) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4849), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4851) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4852), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4853) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4855), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4856) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4857), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4858) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4669), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4669) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4674), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4674) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4678), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4678) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4983), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4985) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4986), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4988) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4989), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4991) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4992), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4994) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4995), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4997) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4998), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5000) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5001), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5003) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5004), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5006) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5007), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5009) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2209), new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2167) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2215), new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2214) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2217), new DateTime(2026, 6, 23, 15, 26, 55, 705, DateTimeKind.Local).AddTicks(2216) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5877), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5879) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5881), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5882) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5884), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5885) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5886), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5887) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5888), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5889) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5530), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5529) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5533), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5532) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5189), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5200) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5202), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5205) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5207), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5209) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5211), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5213) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5215), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5216) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5219), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5221) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5222), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5224) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5459), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5462) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5465), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5467) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5469), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5471) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5473), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5474) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5476), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5478) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5480), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5482) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5483), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5485) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5487), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5489) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5491), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5492) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5494), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5496) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5536), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5535) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5523), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5523) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5526), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5526) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4778), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4777) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4772), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4771) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4775), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4774) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4768), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4768) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4784), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4784) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4781), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4781) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4728), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4727) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4761), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4760) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4754), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4754) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4758), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4757) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4800), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4800) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4797), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4796) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4765), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4765) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4721), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4720) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4725), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4724) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4794), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4793) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4787), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4787) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4791), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(4790) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5084), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5084) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5087), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5087) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5991), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5995) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5997), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5998) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(6000), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(6001) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(6002), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(6003) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(6004), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(6005) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(6007), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(6008) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(6009), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(6010) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(6011), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(6012) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(6013), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(6015) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(6016), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(6017) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5942), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5942) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5947), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5946) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5949), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5948) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5951), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5951) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5953), new DateTime(2026, 6, 23, 15, 26, 55, 715, DateTimeKind.Local).AddTicks(5952) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2885), new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2885) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2888), new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2888) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2891), new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2890) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2892), new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2892) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2210), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2190) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2223), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2222) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2228), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2227) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2934), new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2938) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2941), new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2942) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3072), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3077) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3079), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3080) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3082), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3084) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3085), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3086) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3088), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3090) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3091), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3092) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3094), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3095) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3097), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3099) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3132), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3134) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3136), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3137) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3139), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3140) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3142), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3143) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3145), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3146) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3148), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3149) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3151), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3153) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3155), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3156) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3158), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3159) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3161), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3162) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3164), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3165) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3167), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3168) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3169), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3171) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3172), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3174) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3175), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3176) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3178), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3179) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3181), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3182) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3184), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3185) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3187), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3188) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3190), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3191) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2862), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2868) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2870), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2871) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2873), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2874) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2876), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2877) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2879), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2880) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2297), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2300) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2334), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2335) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2337), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2338) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2341), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2342) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2344), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2345) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2695), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2698) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2700), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2702) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2704), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2705) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2707), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2708) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2710), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2711) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2402), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2401) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2407), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2407) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2412), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2411) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2740), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2742) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2744), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2746) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2747), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2749) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2751), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2753) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2754), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2756) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2758), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2759) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2761), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2763) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2765), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2766) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2768), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2770) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2686), new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2637) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2691), new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2691) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2694), new DateTime(2026, 6, 23, 15, 14, 55, 154, DateTimeKind.Local).AddTicks(2694) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3399), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3402) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3403), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3405) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3407), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3408) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3409), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3410) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3412), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3413) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3359), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3359) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3363), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3362) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2926), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2936) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2939), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2941) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2944), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2946) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2949), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2951) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2953), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2955) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3009), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3012) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3014), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3017) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3231), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3234) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3237), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3240) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3242), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3244) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3246), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3248) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3250), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3252) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3255), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3257) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3259), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3261) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3263), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3265) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3268), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3270) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3272), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3274) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3366), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3365) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3348), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3348) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3352), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3352) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2523), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2523) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2516), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2515) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2520), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2519) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2512), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2512) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2531), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2530) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2527), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2527) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2469), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2468) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2505), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2504) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2497), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2497) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2501), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2501) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2642), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2641) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2638), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2637) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2509), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2508) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2460), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2459) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2465), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2464) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2634), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2634) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2627), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2626) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2631), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2630) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2812), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2812) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2817), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(2817) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3506), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3510) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3512), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3513) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3515), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3516) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3518), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3519) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3520), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3522) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3523), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3524) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3526), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3527) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3528), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3529) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3531), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3532) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3533), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3535) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3459), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3459) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3463), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3463) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3466), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3465) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3468), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3467) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3470), new DateTime(2026, 6, 23, 15, 14, 55, 158, DateTimeKind.Local).AddTicks(3470) });
        }
    }
}
