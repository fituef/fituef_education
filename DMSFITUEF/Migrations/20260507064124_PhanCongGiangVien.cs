using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class PhanCongGiangVien : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "MaMon",
                table: "MonHocs",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "MaHocKy",
                table: "LopHocPhan",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "MaHocKy",
                table: "ImportTKBMoiGiang",
                type: "int",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_MonHocs_MaMon",
                table: "MonHocs",
                column: "MaMon");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6591), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6590) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6595), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6595) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6598), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6597) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6601), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6600) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3576), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3564) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3594), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3593) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3602), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3601) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6660), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6665) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6669), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6672) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4498), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4502) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4505), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4507) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4509), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4511) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4513), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4515) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4517), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4519) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4522), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4524) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4526), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4528) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4530), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4532) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4579), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4581) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4583), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4585) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4587), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4589) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4591), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4593) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4595), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4597) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4599), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4601) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4603), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4604) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4607), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4609) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4610), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4612) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4614), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4616) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4618), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4620) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4629), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4633) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4635), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4637) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4639), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4641) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4643), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4645) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4647), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4649) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4651), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4652) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4654), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4656) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4658), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4660) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4662), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4664) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4319), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4322) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4325), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4327) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4330), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4331) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4334), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4335) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4338), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4339) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3674), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3678) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3724), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3726) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3729), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3730) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3742), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3743) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3746), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3748) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4096), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4100) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4103), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4104) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4107), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4108) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4111), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4112) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4115), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4116) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3817), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3816) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3824), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3823) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3830), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3830) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4159), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4162) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4165), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4167) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4178), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4182) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4184), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4187) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4189), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4191) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4194), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4196) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4199), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4201) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4203), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4206) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4208), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4210) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6133), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6116) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6152), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6152) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6156), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6155) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4892), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4897) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4900), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4902) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4904), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4905) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4908), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4909) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4912), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4913) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4836), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4835) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4841), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4841) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4393), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4401) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4406), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4409) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4412), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4415) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4419), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4422) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4425), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4428) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4431), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4434) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4437), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4440) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4720), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4723) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4726), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4729) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4732), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4735) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4738), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4741) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4744), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4748) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4751), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4753) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4756), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4759) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4762), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4765) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4768), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4770) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4773), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4776) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4846), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4846) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4826), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4825) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4831), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4830) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3998), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3998) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3984), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3983) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3989), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3988) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3978), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3977) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4008), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4008) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4003), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4003) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3912), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3911) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3968), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3967) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3957), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3956) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3963), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3962) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4033), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4033) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4028), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4028) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3973), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3972) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3900), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3899) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3907), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3906) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4023), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4022) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4013), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4012) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4018), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4017) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4261), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4261) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4266), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4265) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5047), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5052) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5054), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5057) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5059), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5060) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5062), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5064) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5066), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5068) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5070), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5072) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5074), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5076) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5078), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5080) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5082), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5084) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5086), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5088) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4978), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4978) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4985), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4984) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4988), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4988) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4991), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4991) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4994), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4993) });

            migrationBuilder.AddForeignKey(
                name: "FK_LopHocPhan_HocKys_MaHocKy",
                table: "LopHocPhan",
                column: "MaHocKy",
                principalTable: "HocKys",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LopHocPhan_MonHocs_MaMH",
                table: "LopHocPhan",
                column: "MaMH",
                principalTable: "MonHocs",
                principalColumn: "MaMon",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LopHocPhan_HocKys_MaHocKy",
                table: "LopHocPhan");

            migrationBuilder.DropForeignKey(
                name: "FK_LopHocPhan_MonHocs_MaMH",
                table: "LopHocPhan");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_MonHocs_MaMon",
                table: "MonHocs");

            migrationBuilder.AlterColumn<string>(
                name: "MaMon",
                table: "MonHocs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "MaHocKy",
                table: "LopHocPhan",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MaHocKy",
                table: "ImportTKBMoiGiang",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1896), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1896) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1900), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1899) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1902), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1901) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1903), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1903) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4092), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4073) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4105), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4104) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4110), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4109) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1950), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1954) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1957), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1959) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4700), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4707) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4708), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4710) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4711), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4713) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4714), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4715) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4717), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4718) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4719), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4721) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4722), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4723) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4724), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4726) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4752), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4753) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4755), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4756) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4757), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4759) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4760), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4761) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4762), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4764) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4765), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4766) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4768), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4769) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4770), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4771) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4773), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4774) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4775), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4777) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4778), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4779) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4780), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4782) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4783), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4784) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4785), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4787) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4788), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4790) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4791), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4793) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4794), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4795) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4797), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4798) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4799), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4800) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4802), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4803) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4574), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4577) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4579), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4580) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4582), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4583) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4584), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4585) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4587), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4588) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4165), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4167) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4172), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4173) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4175), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4176) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4178), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4179) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4181), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4182) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4422), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4426) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4428), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4429) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4430), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4431) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4433), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4434) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4435), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4437) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4230), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4229) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4239), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4239) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4243), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4243) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4463), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4465) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4467), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4468) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4470), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4471) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4473), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4474) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4476), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4479) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4480), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4482) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4483), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4485) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4486), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4488) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4489), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4491) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1505), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1480) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1511), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1511) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1514), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1513) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4959), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4961) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4963), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4964) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4966), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4967) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4969), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4969) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4971), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4973) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4923), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4923) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4926), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4926) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4633), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4638) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4641), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4643) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4646), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4648) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4651), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4653) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4655), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4657) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4659), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4661) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4663), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4665) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4846), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4849) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4851), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4853) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4855), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4857) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4859), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4861) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4863), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4865) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4868), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4869) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4871), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4874) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4876), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4878) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4880), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4882) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4884), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4886) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4929), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4929) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4917), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4916) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4920), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4920) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4355), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4354) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4348), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4348) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4351), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4351) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4345), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4344) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4361), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4361) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4358), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4357) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4302), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4301) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4338), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4337) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4331), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4330) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4334), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4334) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4380), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4379) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4376), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4376) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4341), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4341) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4294), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4293) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4298), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4298) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4373), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4372) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4366), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4365) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4369), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4369) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4524), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4524) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4528), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4528) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5064), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5068) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5070), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5071) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5072), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5073) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5074), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5076) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5083), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5084) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5085), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5086) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5088), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5089) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5090), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5091) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5092), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5093) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5095), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5096) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5020), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5019) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5023), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5023) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5025), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5025) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5027), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5027) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5029), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5028) });
        }
    }
}
