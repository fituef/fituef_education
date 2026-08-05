using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updateSeeDATAMHHTT2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2556), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2560) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2562), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2564) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2565), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2567) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2568), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2570) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2571), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2572) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2574), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2575) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2577), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2578) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2580), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2581) });

            migrationBuilder.InsertData(
                table: "HinhThucThiMonHocs",
                columns: new[] { "Id", "MaHinhThucThi", "MaMon", "NgayCapNhat", "NgayTao", "TenHinhThuc", "TrangThai", "TrongSo" },
                values: new object[,]
                {
                    { 9, 5, "IT005", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2625), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2627), "Chuyên cần", 1, 10 },
                    { 10, 2, "IT005", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2628), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2630), "Giữa kỳ", 1, 30 },
                    { 11, 3, "IT005", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2631), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2633), "Cuối kỳ", 1, 60 },
                    { 12, 3, "IT006", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2634), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2636), "Bài tập lớn", 1, 20 },
                    { 13, 2, "IT006", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2637), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2638), "Giữa kỳ", 1, 20 },
                    { 14, 4, "IT006", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2640), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2641), "Cuối kỳ (Đồ án)", 1, 60 },
                    { 15, 3, "IT007", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2643), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2644), "Thực hành Lab", 1, 30 },
                    { 16, 2, "IT007", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2646), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2647), "Giữa kỳ", 1, 20 },
                    { 17, 1, "IT007", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2648), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2650), "Cuối kỳ", 1, 50 },
                    { 18, 5, "IT001", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2651), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2653), "Chuyên cần", 1, 10 },
                    { 19, 5, "IT002", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2654), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2656), "Chuyên cần", 1, 10 },
                    { 20, 5, "IT003", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2657), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2658), "Chuyên cần", 1, 10 },
                    { 21, 5, "IT004", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2660), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2661), "Chuyên cần", 1, 10 },
                    { 22, 3, "IT001", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2663), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2664), "Bài tập về nhà", 1, 10 },
                    { 23, 5, "IT002", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2665), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2667), "Thuyết trình", 1, 15 },
                    { 24, 5, "IT003", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2668), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2670), "Kiểm tra miệng", 1, 5 },
                    { 25, 5, "IT004", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2671), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2673), "Báo cáo tiến độ", 1, 15 },
                    { 26, 1, "IT005", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2675), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2676), "Tiểu luận", 1, 20 },
                    { 27, 5, "IT006", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2678), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2679), "Vấn đáp sản phẩm", 1, 30 },
                    { 28, 2, "IT007", new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2681), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2682), "Trắc nghiệm Lab", 1, 10 }
                });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2428), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2432) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2434), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2435) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2437), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2438) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2440), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2441) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2443), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2444) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1524), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1526) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1530), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1531) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1533), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1534) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1536), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1537) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1539), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1540) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2292), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2296) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2298), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2299) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2301), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2303) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2304), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2305) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2307), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2309) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1853), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1852) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1859), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1858) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1864), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1863) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2347), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2350) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2352), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2354) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2356), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2357) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2359), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2361) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2363), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2365) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2366), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2368) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2370), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2372) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2373), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2375) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2377), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2379) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2488), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2493) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2495), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2497) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2500), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2502) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2504), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2506) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2508), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2510) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2512), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2514) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2516), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2517) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2000), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1999) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1993), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1992) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1997), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1996) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1990), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1989) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2008), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2007) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2003), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2003) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1940), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1939) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1983), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1982) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1976), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1975) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1979), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1979) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2180), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2179) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2176), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2176) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1986), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1985) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1932), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1922) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1936), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(1936) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2173), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2172) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2165), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2164) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2169), new DateTime(2026, 2, 9, 14, 46, 0, 916, DateTimeKind.Local).AddTicks(2168) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5430), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5434) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5436), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5438) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5440), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5442) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5444), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5446) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5448), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5449) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5451), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5453) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5455), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5456) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5458), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5459) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5290), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5294) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5296), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5297) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5300), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5301) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5303), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5305) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5307), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5308) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4477), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4481) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4485), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4486) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4489), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4490) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4493), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4494) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4496), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4497) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5142), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5146) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5149), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5151) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5154), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5155) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5158), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5159) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5162), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5164) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4904), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4903) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4911), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4910) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4916), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4915) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5199), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5201) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5204), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5206) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5208), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5210) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5212), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5214) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5216), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5218) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5220), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5222) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5224), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5226) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5228), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5230) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5232), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5234) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5350), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5355) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5358), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5361) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5363), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5365) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5367), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5369) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5372), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5374) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5376), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5378) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5381), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5382) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5053), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5052) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5043), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5042) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5048), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5047) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5038), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5037) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5063), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5062) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5058), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5057) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4969), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4969) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5028), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5027) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5006), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5005) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5022), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5021) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5085), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5084) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5080), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5079) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5033), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5032) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4960), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4960) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4965), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4964) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5076), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5075) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5068), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5067) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5072), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5071) });
        }
    }
}
