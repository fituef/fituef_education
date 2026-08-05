using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class AdđẽuatGV : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(4047), new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(4046) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(4050), new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(4050) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(4052), new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(4052) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(4054), new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(4054) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5701), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5683) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5721), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5721) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5728), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5727) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(4112), new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(4116) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(4119), new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(4121) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6554), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6559) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6561), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6563) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6564), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6566) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6568), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6569) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6571), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6572) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6574), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6575) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6577), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6578) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6580), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6581) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6619), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6621) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6623), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6624) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6626), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6627) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6629), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6630) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6632), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6633) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6635), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6636) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6638), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6640) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6642), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6643) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6645), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6646) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6648), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6649) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6651), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6652) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6654), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6655) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6657), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6658) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6659), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6661) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6662), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6664) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6665), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6667) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6668), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6670) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6671), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6673) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6674), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6676) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6677), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6679) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6393), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6397) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6399), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6401) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6402), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6404) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6406), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6407) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6409), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6410) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5793), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5797) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5832), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5833) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5836), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5837) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5839), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5841) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5843), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5844) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6179), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6183) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6185), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6187) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6189), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6190) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6192), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6193) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6195), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6196) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5907), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5906) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5912), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5912) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5917), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(5917) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6228), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6230) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6232), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6234) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6236), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6238) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6240), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6242) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6244), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6245) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6247), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6249) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6251), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6253) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6255), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6256) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6258), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6260) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(3753), new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(3702) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(3759), new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(3758) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(3762), new DateTime(2026, 6, 23, 14, 47, 56, 390, DateTimeKind.Local).AddTicks(3761) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6895), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6897) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6900), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6901) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6902), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6903) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6905), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6906) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6908), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6909) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6852), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6852) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6856), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6855) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6454), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6462) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6465), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6468) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6471), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6473) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6476), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6478) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6481), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6483) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6486), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6488) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6491), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6493) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6764), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6767) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6770), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6773) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6775), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6777) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6780), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6782) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6784), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6786) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6789), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6791) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6793), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6796) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6798), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6800) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6803), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6805) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6807), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6809) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6859), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6859) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6845), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6844) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6848), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6848) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6102), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6102) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6095), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6094) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6099), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6098) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6091), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6090) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6110), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6109) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6106), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6105) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6040), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6039) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6083), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6082) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6075), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6074) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6079), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6078) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6128), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6128) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6125), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6124) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6087), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6086) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6031), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6030) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6036), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6035) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6121), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6120) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6113), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6113) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6117), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6116) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6346), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6345) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6351), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6350) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7044), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7049) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7051), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7052) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7054), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7056) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7057), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7059) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7060), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7062) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7063), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7064) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7066), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7067) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7069), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7070) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7072), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7073) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7074), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(7076) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6955), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6954) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6959), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6959) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6962), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6961) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6964), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6963) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6966), new DateTime(2026, 6, 23, 14, 47, 56, 394, DateTimeKind.Local).AddTicks(6966) });
        }
    }
}
