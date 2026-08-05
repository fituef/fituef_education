using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updateGVSHD : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "NgayKyHopDong",
                table: "GiangViens",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SoHopDong",
                table: "GiangViens",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SoPhuLuc",
                table: "DotMoiGiangs",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TenDVVietTat",
                table: "DotMoiGiangs",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5722), new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5722) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5726), new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5726) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5728), new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5727) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5730), new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5729) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3151), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3140) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3163), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3163) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3168), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3167) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayKyHopDong", "NgayTao", "SoHopDong" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5755), null, new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5759), null });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayKyHopDong", "NgayTao", "SoHopDong" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5761), null, new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5763), null });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3761), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3764) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3765), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3767) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3768), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3769) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3771), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3772) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3773), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3774) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3776), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3777) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3778), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3780) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3781), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3782) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3803), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3805) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3806), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3807) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3808), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3810) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3811), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3812) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3813), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3814) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3850), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3852) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3853), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3854) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3856), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3857) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3858), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3861) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3862), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3863) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3865), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3866) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3867), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3869) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3870), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3871) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3872), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3873) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3875), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3876) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3877), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3878) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3879), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3880) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3882), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3883) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3884), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3885) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3886), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3887) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3660), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3662) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3664), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3665) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3666), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3668) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3670), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3671) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3673), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3674) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3258), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3261) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3264), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3265) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3267), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3268) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3270), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3271) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3273), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3274) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3470), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3473) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3474), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3476) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3477), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3478) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3479), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3480) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3482), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3483) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3317), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3316) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3322), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3321) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3326), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3325) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3568), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3570) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3572), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3574) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3575), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3577) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3578), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3580) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3581), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3583) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3584), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3586) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3587), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3589) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3590), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3592) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3593), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3595) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5574), new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5558) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5578), new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5578) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5580), new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5580) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4038), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4040) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4042), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4043) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4045), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4046) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4047), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4048) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4049), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4050) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3985), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3984) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3989), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3988) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3702), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3709) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3711), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3714) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3716), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3718) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3720), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3721) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3723), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3725) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3727), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3729) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3731), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3732) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3918), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3920) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3922), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3924) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3926), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3928) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3930), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3932) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3934), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3935) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3938), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3940) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3941), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3943) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3945), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3947) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3948), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3950) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3952), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3954) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3991), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3991) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3979), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3978) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3982), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3982) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3410), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3410) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3404), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3403) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3407), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3406) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3401), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3400) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3417), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3416) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3413), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3413) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3365), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3364) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3393), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3393) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3387), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3386) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3390), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3389) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3433), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3432) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3429), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3429) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3398), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3397) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3358), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3357) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3361), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3361) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3426), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3426) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3420), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3419) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3423), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3423) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3629), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3628) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3632), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(3631) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4121), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4125) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4126), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4128) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4129), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4130) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4131), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4132) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4134), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4136) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4137), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4138) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4139), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4140) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4141), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4142) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4144), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4145) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4146), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4147) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4083), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4083) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4087), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4087) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4089), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4089) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4091), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4091) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4093), new DateTime(2026, 5, 12, 21, 41, 51, 843, DateTimeKind.Local).AddTicks(4092) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NgayKyHopDong",
                table: "GiangViens");

            migrationBuilder.DropColumn(
                name: "SoHopDong",
                table: "GiangViens");

            migrationBuilder.DropColumn(
                name: "SoPhuLuc",
                table: "DotMoiGiangs");

            migrationBuilder.DropColumn(
                name: "TenDVVietTat",
                table: "DotMoiGiangs");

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
        }
    }
}
