using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updateHinhThucThi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2303), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2305) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2309), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2310) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2311), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2312) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2314), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2315) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2316), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2317) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2754), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2757) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2759), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2760) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2762), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2763) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2764), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2765) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2767), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2768) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2589), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2588) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2594), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2593) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2597), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2597) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2791), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2793) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2795), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2797) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2798), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2800) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2801), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2803) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2804), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2805) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2807), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2809) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2810), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2812) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2814), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2815) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2817), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2818) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2680), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2680) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2674), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2674) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2677), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2677) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2670), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2670) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2686), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2686) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2683), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2683) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2635), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2634) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2664), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2664) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2658), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2658) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2662), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2661) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2700), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2700) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2698), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2697) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2667), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2667) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2628), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2628) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2632), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2631) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2695), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2694) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2689), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2689) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2692), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2691) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8912), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8914) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8919), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8920) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8922), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8923) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8927), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8928) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8930), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8931) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9604), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9607) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9608), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9610) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9611), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9612) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9614), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9615) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9616), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9617) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9331), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9330) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9336), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9335) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9340), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9339) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9647), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9651) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9652), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9654) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9655), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9656) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9658), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9660) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9661), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9663) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9664), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9665) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9668), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9669) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9670), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9672) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9673), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9675) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9528), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9528) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9523), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9522) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9526), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9525) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9520), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9519) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9534), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9533) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9531), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9531) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9401), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9401) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9514), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9514) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9508), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9507) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9511), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9511) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9550), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9549) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9547), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9546) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9517), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9516) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9394), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9394) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9398), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9398) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9544), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9544) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9537), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9536) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9539), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9539) });
        }
    }
}
