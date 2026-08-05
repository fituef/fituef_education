using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class AddMaDotPhuLucToLopHocPhan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MaDotPhuLuc",
                table: "LopHocPhan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "HocKys",
                type: "nvarchar(max)",
                nullable: true);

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
                columns: new[] { "Code", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2328), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2331) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2395), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2396) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2400), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2401) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2404), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2405) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2407), new DateTime(2026, 5, 8, 13, 15, 0, 821, DateTimeKind.Local).AddTicks(2408) });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaDotPhuLuc",
                table: "LopHocPhan");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "HocKys");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8612), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8610) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8617), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8617) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8619), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8619) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8621), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8621) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8691), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8674) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8709), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8708) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8715), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8715) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8674), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8678) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8681), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8683) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9794), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9796) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9797), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9799) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9801), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9802) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9804), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9805) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9806), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9808) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9809), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9811) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9812), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9814) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9816), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9818) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9856), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9857) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9859), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9860) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9862), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9864) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9865), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9866) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9868), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9869) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9871), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9872) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9873), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9875) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9876), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9878) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9879), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9881) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9882), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9883) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9885), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9886) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9888), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9889) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9891), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9892) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9893), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9896) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9897), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9899) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9900), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9902) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9903), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9905) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9906), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9907) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9909), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9910) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9912), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9913) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9358), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9361) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9363), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9364) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9366), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9367) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9369), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9370) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9372), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9373) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8793), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8796) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8836), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8837) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8840), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8841) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8844), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8845) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8847), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8848) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9171), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9174) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9176), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9178) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9179), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9181) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9182), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9183) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9185), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9186) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8915), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8915) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8921), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8920) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8926), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8925) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9223), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9226) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9228), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9229) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9231), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9233) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9235), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9237) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9239), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9241) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9243), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9245) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9247), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9248) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9250), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9252) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9254), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9255) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8183), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8121) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8191), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8191) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8194), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8193) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(165), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(168) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(170), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(171) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(173), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(174) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(177), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(178) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(180), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(181) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(110), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(110) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(114), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(113) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9423), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9431) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9433), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9436) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9439), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9441) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9444), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9446) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9448), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9451) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9453), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9455) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9555), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9558) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9959), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9961) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9964), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9966) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9969), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9971) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9974), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9976) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9978), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9980) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9982), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9985) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9987), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9990) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9992), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9994) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9996), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9998) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(2) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(118), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(117) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(103), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(102) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(107), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(106) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9051), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9050) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9043), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9043) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9047), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9047) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9040), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9039) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9060), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9059) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9055), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9054) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8987), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8987) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9032), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9031) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9024), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9023) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9028), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9027) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9113), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9112) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9109), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9109) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9036), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9035) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8979), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8978) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8983), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8983) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9105), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9104) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9064), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9063) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9068), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9067) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9301), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9300) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9306), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9305) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(286), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(295) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(297), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(299) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(300), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(301) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(303), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(304) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(306), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(307) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(309), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(310) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(312), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(313) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(315), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(316) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(318), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(319) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(320), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(322) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(233), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(232) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(238), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(238) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(240), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(240) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(243), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(242) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(245), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(244) });
        }
    }
}
