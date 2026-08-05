using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updateGV : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChungChis");

            migrationBuilder.InsertData(
                table: "GiangViens",
                columns: new[] { "MaGV", "CCCD", "ChiNhanh", "ChuyenNganhHocVi", "FileMinhChungHocVi", "HinhAnh", "HoTen", "MaHocVi", "NamNhan", "NgayCapNhat", "NgayTao", "NoiDaoTao", "SoTaiKhoan", "TenNganHang", "TrangThai", "UserId" },
                values: new object[,]
                {
                    { "GV001", "079123456789", null, null, null, null, "Trần Linh An", 1, null, new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(2812), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(2817), null, null, null, 1, null },
                    { "GV002", "079987654321", null, null, null, null, "Nguyễn Hoàng Nguyên", 2, null, new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(2820), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(2822), null, null, null, 1, null }
                });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3681), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3684) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3686), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3689) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3691), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3692) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3694), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3695) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3696), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3698) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3699), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3700) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3702), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3703) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3704), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3706) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3735), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3736) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3738), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3739) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3740), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3742) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3744), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3746) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3747), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3748) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3750), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3751) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3752), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3754) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3755), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3756) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3758), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3759) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3760), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3762) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3763), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3764) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3766), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3767) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3768), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3770) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3771), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3772) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3774), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3775) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3776), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3777) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3779), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3780) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3781), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3783) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3785), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3786) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3788), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3789) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3542), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3545) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3547), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3548) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3550), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3551) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3552), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3553) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3555), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3556) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3148), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3151) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3153), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3155) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3156), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3157) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3159), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3160) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3162), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3163) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3387), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3390) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3393), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3394) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3396), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3397) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3399), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3400) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3402), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3403) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3218), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3218) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3223), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3223) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3228), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3227) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3429), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3431) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3433), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3434) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3436), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3438) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3440), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3441) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3443), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3445) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3446), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3448) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3450), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3451) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3453), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3456) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3457), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3459) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3957), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3960) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3962), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3963) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3964), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3965) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3967), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3968) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3969), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3970) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3922), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3922) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3926), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3925) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3603), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3608) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3611), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3614) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3617), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3619) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3621), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3623) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3625), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3628) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3630), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3632) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3634), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3637) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3828), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3830) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3841), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3843) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3846), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3848) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3850), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3852) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3854), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3856) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3858), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3860) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3863), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3865) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3867), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3869) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3871), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3874) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3876), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3878) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3929), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3928) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3915), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3914) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3919), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3918) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3324), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3323) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3317), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3316) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3320), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3320) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3314), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3313) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3330), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3330) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3327), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3326) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3273), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3272) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3307), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3306) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3300), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3299) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3304), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3303) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3348), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3347) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3344), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3343) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3310), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3310) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3265), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3265) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3269), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3269) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3340), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3340) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3333), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3333) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3337), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3336) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3499), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3499) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3503), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3503) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4064), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4068) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4070), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4072) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4073), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4076) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4077), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4079) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4080), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4081) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4083), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4084) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4085), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4087) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4088), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4089) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4091), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4092) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4093), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4094) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4009), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4009) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4015), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4014) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4017), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4017) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4019), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4019) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4021), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4021) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001");

            migrationBuilder.DeleteData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002");

            migrationBuilder.CreateTable(
                name: "ChungChis",
                columns: table => new
                {
                    MaChungChi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileMinhChung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GiangVienMaGV = table.Column<string>(type: "nvarchar(20)", nullable: true),
                    MaGV = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayCap = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NoiCap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenChungChi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChungChis", x => x.MaChungChi);
                    table.ForeignKey(
                        name: "FK_ChungChis_GiangViens_GiangVienMaGV",
                        column: x => x.GiangVienMaGV,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV");
                });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5385), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5390) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5392), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5393) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5395), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5396) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5398), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5399) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5401), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5402) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5404), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5405) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5406), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5408) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5409), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5411) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5439), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5440) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5442), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5443) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5445), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5446) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5447), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5449) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5450), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5452) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5453), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5454) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5456), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5457) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5460), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5461) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5463), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5464) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5465), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5467) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5468), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5470) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5478), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5479) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5481), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5482) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5484), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5485) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5487), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5488) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5489), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5491) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5492), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5494) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5495), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5497) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5498), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5499) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5501), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5502) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5266), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5270) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5272), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5273) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5275), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5276) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5278), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5279) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5281), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5282) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4647), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4650) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4653), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4655) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4657), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4658) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4660), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4661) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4663), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4664) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5108), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5111) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5113), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5114) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5116), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5117) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5119), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5120) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5121), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5123) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4936), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4935) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4942), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4942) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4947), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4947) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5151), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5154) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5164), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5166) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5168), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5170) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5171), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5173) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5175), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5177) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5179), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5180) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5182), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5184) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5186), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5188) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5189), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5191) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5665), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5667) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5669), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5670) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5672), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5673) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5675), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5676) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5678), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5678) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5628), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5628) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5632), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5631) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5318), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5325) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5327), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5330) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5332), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5335) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5337), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5339) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5341), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5343) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5345), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5348) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5350), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5352) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5540), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5543) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5546), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5548) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5551), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5553) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5555), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5557) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5559), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5562) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5564), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5566) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5569), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5572) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5574), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5576) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5579), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5581) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5583), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5585) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5635), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5635) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5621), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5620) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5625), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5624) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5040), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5040) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5033), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5032) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5037), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5036) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5030), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5029) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5047), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5047) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5044), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5043) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4989), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4988) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5022), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5021) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5015), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5014) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5018), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5018) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5065), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5064) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5061), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5061) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5026), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5025) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4981), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4981) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4985), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4985) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5058), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5057) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5051), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5050) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5054), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5054) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5229), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5228) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5233), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5232) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5756), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5759) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5760), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5762) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5764), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5765) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5766), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5768) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5769), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5771) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5772), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5773) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5775), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5776) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5778), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5779) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5781), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5782) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5784), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5785) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5715), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5715) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5719), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5719) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5722), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5721) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5724), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5724) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5726), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5726) });

            migrationBuilder.CreateIndex(
                name: "IX_ChungChis_GiangVienMaGV",
                table: "ChungChis",
                column: "GiangVienMaGV");
        }
    }
}
