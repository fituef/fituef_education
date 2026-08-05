using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updatDangKyMonDay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
        name: "PK_DangKyMonDays",
        table: "DangKyMonDays");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "DangKyMonDays");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "DangKyMonDays",
                nullable: false)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DangKyMonDays",
                table: "DangKyMonDays",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9804), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9803) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9807), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9806) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9809), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9808) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9811), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9810) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3550), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3541) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3564), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3563) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3568), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3568) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9849), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9853) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9856), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9857) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4233), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4237) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4238), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4240) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4241), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4242) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4244), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4245) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4246), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4248) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4249), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4251) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4252), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4253) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4254), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4256) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4283), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4284) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4286), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4288) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4289), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4291) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4292), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4294) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4296), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4297) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4298), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4300) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4301), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4302) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4303), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4305) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4306), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4308) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4309), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4310) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4311), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4313) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4314), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4315) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4317), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4318) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4319), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4321) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4360), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4362) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4363), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4364) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4366), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4367) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4368), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4370) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4371), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4374) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4375), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4561) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4109), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4112) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4114), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4116) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4117), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4118) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4120), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4121) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4122), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4123) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3612), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3615) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3642), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3643) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3645), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3646) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3649), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3649) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3693), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3694) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3921), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3924) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3926), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3928) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3929), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3930) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3932), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3933) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3935), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3936) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3743), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3743) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3748), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3748) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3753), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3752) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3963), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3965) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3967), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3968) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3970), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3972) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4014), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4016) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4018), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4020) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4021), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4023) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4024), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4026) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4028), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4029) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4031), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4034) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9525), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9508) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9535), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9535) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9538), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9537) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4725), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4727) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4729), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4730) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4732), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4733) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4734), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4735) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4737), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4738) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4684), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4683) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4688), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4687) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4160), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4166) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4168), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4171) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4173), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4175) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4178), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4180) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4182), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4184) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4186), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4189) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4192), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4194) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4607), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4611) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4613), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4615) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4617), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4619) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4621), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4624) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4626), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4628) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4630), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4632) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4634), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4636) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4638), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4640) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4642), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4644) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4646), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4649) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4691), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4690) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4678), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4677) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4681), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4680) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3856), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3855) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3849), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3848) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3852), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3852) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3845), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3844) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3862), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3862) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3859), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3858) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3806), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3805) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3838), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3837) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3831), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3830) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3834), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3834) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3880), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3879) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3876), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3875) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3842), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3841) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3798), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3798) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3802), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3802) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3872), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3872) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3866), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3865) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3869), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3868) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4071), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4070) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4075), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4074) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4876), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4880) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4882), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4883) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4885), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4886) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4887), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4888) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4890), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4891) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4892), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4894) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4895), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4896) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4897), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4899) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4900), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4901) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4902), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4903) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4826), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4825) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4831), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4830) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4833), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4832) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4835), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4834) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4837), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4836) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_DangKyMonDays",
                table: "DangKyMonDays");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "DangKyMonDays",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DangKyMonDays",
                table: "DangKyMonDays",
                columns: new[] { "MaGV", "MaMon" });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6460), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6459) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6463), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6463) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6465), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6465) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6467), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6467) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6781), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6760) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6796), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6796) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6802), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6801) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6538), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6542) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6546), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6547) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7771), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7775) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7777), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7779) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7781), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7782) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7784), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7785) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7787), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7788) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7791), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7793) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7795), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7797) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7798), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7800) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7829), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7831) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7832), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7834) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7835), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7837) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7838), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7839) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7841), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7842) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7844), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7845) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7847), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7848) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7849), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7851) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7852), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7855) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7856), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7858) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7859), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7861) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7862), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7864) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7865), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7867) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7868), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7869) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7871), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7872) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7874), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7875) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7876), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7878) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7879), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7881) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7882), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7884) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7885), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7887) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7558), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7561) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7563), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7564) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7567), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7568) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7570), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7572) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7573), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7574) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6953), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6958) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6984), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6986) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6988), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6989) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6992), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6993) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6995), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6996) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7380), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7383) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7385), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7386) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7388), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7389) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7391), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7392) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7394), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7395) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7073), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7072) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7078), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7078) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7083), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7083) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7425), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7427) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7429), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7431) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7433), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7435) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7436), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7438) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7440), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7442) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7443), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7445) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7447), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7449) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7450), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7452) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7454), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7456) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6082), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6066) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6086), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6086) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6089), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6088) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8098), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8103) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8105), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8107) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8108), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8109) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8111), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8112) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8114), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8115) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8055), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8054) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8059), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8059) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7630), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7637) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7640), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7647) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7650), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7652) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7703), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7706) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7708), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7710) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7712), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7717) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7719), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7722) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7923), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7926) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7929), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7931) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7933), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7936) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7938), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7941) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7943), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7945) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7947), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7949) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7951), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7953) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7955), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7958) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8005), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8007) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8009), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8012) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8063), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8062) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8047), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8047) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8051), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8051) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7309), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7308) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7237), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7237) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7242), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7241) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7234), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7233) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7317), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7316) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7313), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7312) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7190), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7189) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7226), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7226) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7218), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7218) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7222), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7222) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7335), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7335) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7332), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7331) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7230), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7229) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7182), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7181) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7186), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7186) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7328), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7327) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7320), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7320) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7324), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7324) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7498), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7497) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7501), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7501) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8212), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8216) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8218), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8220) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8221), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8222) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8224), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8225) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8227), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8229) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8230), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8232) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8233), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8234) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8236), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8237) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8238), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8240) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8241), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8242) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8159), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8159) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8163), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8163) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8166), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8165) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8168), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8167) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8170), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8170) });
        }
    }
}
