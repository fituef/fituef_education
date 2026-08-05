using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class upadteDotMoiGiang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateCompletedAt",
                table: "DotMoiGiangs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1231), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1230) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1234), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1233) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1236), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1236) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1238), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1238) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3238), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3219) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3254), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3253) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3259), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3258) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1312), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1316) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1320), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1321) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4135), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4139) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4140), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4142) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4144), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4145) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4147), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4148) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4150), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4151) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4153), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4154) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4156), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4157) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4159), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4160) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4191), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4193) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4195), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4196) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4198), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4199) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4201), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4202) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4205), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4207) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4208), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4210) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4211), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4212) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4214), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4215) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4217), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4218) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4220), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4221) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4223), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4224) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4226), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4227) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4229), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4230) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4232), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4233) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4235), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4236) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4238), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4239) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4241), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4242) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4244), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4245) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4246), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4248) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4251), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4252) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3977), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3980) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3982), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3983) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3985), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3986) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3988), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3990) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3991), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3993) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3379), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3381) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3403), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3404) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3407), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3408) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3411), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3412) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3414), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3415) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3766), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3769) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3771), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3772) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3774), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3775) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3777), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3778) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3779), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3781) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3483), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3482) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3489), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3488) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3493), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3493) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3806), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3808) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3810), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3812) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3814), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3816) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3817), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3819) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3821), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3823) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3824), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3826) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3828), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3830) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3831), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3833) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3835), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3838) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(925), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(906) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(932), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(931) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(935), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(934) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4473), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4474) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4476), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4478) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4479), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4480) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4482), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4483) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4485), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4486) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4427), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4426) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4430), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4430) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4054), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4060) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4063), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4066) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4068), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4070) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4073), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4075) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4078), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4080) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4083), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4086) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4089), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4091) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4338), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4342) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4344), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4347) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4349), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4351) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4353), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4355) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4357), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4360) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4362), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4364) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4366), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4368) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4370), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4373) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4375), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4377) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4379), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4383) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4434), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4433) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4419), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4419) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4424), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4423) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3692), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3691) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3685), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3684) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3688), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3688) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3681), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3680) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3699), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3699) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3696), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3695) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3634), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3633) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3673), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3673) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3665), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3665) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3669), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3669) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3718), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3717) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3714), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3714) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3677), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3676) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3622), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3621) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3630), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3626) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3711), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3710) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3703), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3702) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3707), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3706) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3874), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3873) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3878), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3877) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4576), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4580) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4582), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4584) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4585), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4587) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4588), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4590) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4639), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4641) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4643), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4644) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4645), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4647) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4648), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4650) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4651), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4653) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4654), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4656) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4528), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4528) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4533), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4533) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4536), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4535) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4538), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4538) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4540), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4540) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateCompletedAt",
                table: "DotMoiGiangs");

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
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5755), new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5759) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5761), new DateTime(2026, 5, 12, 21, 41, 51, 841, DateTimeKind.Local).AddTicks(5763) });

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
    }
}
