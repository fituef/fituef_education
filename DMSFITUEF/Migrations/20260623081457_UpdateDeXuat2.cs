using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDeXuat2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 149, DateTimeKind.Local).AddTicks(188), new DateTime(2026, 6, 23, 15, 9, 45, 149, DateTimeKind.Local).AddTicks(187) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 149, DateTimeKind.Local).AddTicks(191), new DateTime(2026, 6, 23, 15, 9, 45, 149, DateTimeKind.Local).AddTicks(190) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 149, DateTimeKind.Local).AddTicks(193), new DateTime(2026, 6, 23, 15, 9, 45, 149, DateTimeKind.Local).AddTicks(193) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 149, DateTimeKind.Local).AddTicks(195), new DateTime(2026, 6, 23, 15, 9, 45, 149, DateTimeKind.Local).AddTicks(195) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(2832), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(2814) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(2847), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(2846) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(2852), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(2852) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 149, DateTimeKind.Local).AddTicks(246), new DateTime(2026, 6, 23, 15, 9, 45, 149, DateTimeKind.Local).AddTicks(250) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 149, DateTimeKind.Local).AddTicks(253), new DateTime(2026, 6, 23, 15, 9, 45, 149, DateTimeKind.Local).AddTicks(255) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3683), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3688) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3689), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3691) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3693), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3694) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3696), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3697) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3699), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3700) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3702), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3704) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3705), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3707) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3708), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3710) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3750), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3751) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3753), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3755) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3756), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3758) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3759), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3761) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3762), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3764) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3765), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3767) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3768), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3771) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3772), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3774) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3775), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3777) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3778), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3780) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3781), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3782) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3784), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3785) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3787), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3788) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3790), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3791) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3793), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3794) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3796), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3798) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3799), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3801) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3802), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3804) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3805), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3807) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3808), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3810) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3468), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3473) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3475), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3477) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3479), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3480) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3482), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3483) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3485), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3486) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(2927), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(2931) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(2962), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(2963) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(2966), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(2967) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(2969), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(2971) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(2973), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(2975) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3293), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3297) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3299), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3301) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3303), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3304) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3306), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3307) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3309), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3311) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3034), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3033) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3040), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3039) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3045), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3044) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3343), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3346) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3348), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3350) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3352), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3354) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3355), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3357) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3359), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3361) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3363), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3364) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3366), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3368) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3370), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3372) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3374), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3375) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 148, DateTimeKind.Local).AddTicks(9948), new DateTime(2026, 6, 23, 15, 9, 45, 148, DateTimeKind.Local).AddTicks(9905) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 148, DateTimeKind.Local).AddTicks(9953), new DateTime(2026, 6, 23, 15, 9, 45, 148, DateTimeKind.Local).AddTicks(9953) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 148, DateTimeKind.Local).AddTicks(9956), new DateTime(2026, 6, 23, 15, 9, 45, 148, DateTimeKind.Local).AddTicks(9955) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4065), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4068) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4070), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4072) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4074), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4075) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4076), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4078) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4079), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4080) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4015), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4015) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4019), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4018) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3589), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3598) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3600), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3603) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3606), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3609) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3611), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3613) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3616), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3618) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3621), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3624) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3626), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3628) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3853), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3856) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3860), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3862) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3865), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3867) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3869), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3871) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3942), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3945) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3947), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3950) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3952), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3954) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3957), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3959) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3961), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3963) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3966), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3968) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4025), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4025) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4007), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4006) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4011), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4010) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3214), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3214) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3206), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3206) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3210), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3210) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3202), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3202) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3222), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3222) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3218), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3218) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3101), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3100) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3195), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3194) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3132), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3131) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3190), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3189) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3242), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3241) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3238), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3237) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3199), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3198) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3092), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3091) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3097), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3096) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3234), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3233) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3226), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3225) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3230), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3229) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3419), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3418) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3423), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(3422) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4189), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4194) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4195), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4197) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4198), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4200) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4201), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4203) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4204), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4205) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4207), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4209) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4210), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4211) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4213), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4214) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4216), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4217) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4218), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4220) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4131), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4131) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4137), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4137) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4140), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4139) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4142), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4141) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4144), new DateTime(2026, 6, 23, 15, 9, 45, 153, DateTimeKind.Local).AddTicks(4144) });
        }
    }
}
