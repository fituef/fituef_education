using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCaDay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TenCa",
                table: "CaHocs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "TietBatDau",
                table: "CaHocs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "CaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "TenCa", "TietBatDau" },
                values: new object[] { "Ca 1", 1 });

            migrationBuilder.UpdateData(
                table: "CaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "TenCa", "TietBatDau" },
                values: new object[] { "Ca 2", 4 });

            migrationBuilder.UpdateData(
                table: "CaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "TenCa", "TietBatDau" },
                values: new object[] { "Ca 3", 7 });

            migrationBuilder.UpdateData(
                table: "CaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "TenCa", "TietBatDau" },
                values: new object[] { "Ca 4", 10 });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4658), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4657) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4662), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4662) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4665), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4664) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4667), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4666) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9376), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9356) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9393), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9392) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9405), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9404) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4714), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4718) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4722), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4724) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(539), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(543) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(546), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(548) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(551), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(553) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(555), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(558) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(560), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(562) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(564), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(566) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(568), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(570) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(575), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(577) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(631), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(633) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(651), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(654) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(656), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(659) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(661), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(663) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(665), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(667) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(671), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(673) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(675), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(677) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(679), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(681) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(683), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(685) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(688), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(690) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(693), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(694) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(697), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(699) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(700), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(703) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(705), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(707) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(709), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(711) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(713), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(715) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(716), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(718) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(720), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(723) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(726), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(728) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(730), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(732) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(307), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(311) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(315), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(317) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(321), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(323) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(326), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(328) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(331), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(332) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9527), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9531) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9577), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9579) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9583), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9585) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9588), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9590) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9594), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9595) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(5), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(10) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(15), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(17) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(19), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(21) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(25), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(26) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(41), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(43) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9681), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9680) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9690), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9689) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9699), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9697) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(100), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(104) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(108), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(111) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(115), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(118) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(122), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(125) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(129), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(132) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(135), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(138) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(142), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(145) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(148), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(151) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(155), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(157) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4174), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4157) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4181), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4180) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4184), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4184) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1026), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1029) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1033), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1035) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1038), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1040) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1043), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1045) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1047), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1049) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(943), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(942) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(949), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(948) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(401), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(412) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(417), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(420) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(424), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(428) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(432), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(436) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(440), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(444) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(449), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(452) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(456), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(461) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(800), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(806) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(811), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(815) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(819), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(822) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(827), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(830) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(835), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(838) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(842), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(845) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(849), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(852) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(856), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(860) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(864), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(867) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(872), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(875) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(964), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(964) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(931), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(930) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(937), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(936) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9888), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9887) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9875), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9874) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9881), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9880) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9868), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9867) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9901), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9900) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9894), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9893) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9791), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9790) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9856), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9854) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9842), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9841) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9849), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9848) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9934), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9932) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9927), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9926) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9862), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9861) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9778), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9776) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9785), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9784) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9920), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9919) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9907), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9906) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9914), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9913) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(233), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(232) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(239), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(238) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1193), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1199) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1202), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1204) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1207), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1209) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1211), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1213) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1215), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1217) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1219), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1221) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1223), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1225) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1227), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1228) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1230), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1232) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1234), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1235) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1115), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1114) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1121), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1121) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1125), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1124) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1128), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1127) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1131), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1130) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TenCa",
                table: "CaHocs");

            migrationBuilder.DropColumn(
                name: "TietBatDau",
                table: "CaHocs");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(658), new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(655) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(663), new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(662) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(666), new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(665) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(669), new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(668) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8231), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8200) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8267), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8266) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8280), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8279) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(769), new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(775) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(781), new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(786) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9668), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9671) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9674), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9677) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9680), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9682) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9685), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9687) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9689), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9692) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9694), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9696) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9699), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9701) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9719), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9722) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9778), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9781) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9784), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9787) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9790), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9792) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9795), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9797) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9799), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9804) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9807), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9809) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9811), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9813) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9816), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9818) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9822), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9825) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9827), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9829) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9831), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9833) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9835), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9837) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9840), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9842) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9844), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9847) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9849), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9851) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9853), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9855) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9858), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9860) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9862), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9864) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9867), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9869) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9871), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9876) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9387), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9393) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9397), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9399) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9402), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9404) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9407), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9409) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9412), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9414) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8472), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8478) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8532), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8535) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8539), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8541) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8545), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8546) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8550), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8552) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9071), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9081) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9085), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9088) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9091), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9093) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9098), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9100) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9103), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9105) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8678), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8677) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8695), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8693) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8704), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8703) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9162), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9166) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9170), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9173) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9175), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9178) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9181), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9184) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9187), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9190) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9192), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9195) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9198), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9200) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9203), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9206) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9209), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9212) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 348, DateTimeKind.Local).AddTicks(9461), new DateTime(2026, 5, 6, 13, 50, 15, 348, DateTimeKind.Local).AddTicks(9433) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 348, DateTimeKind.Local).AddTicks(9468), new DateTime(2026, 5, 6, 13, 50, 15, 348, DateTimeKind.Local).AddTicks(9467) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 348, DateTimeKind.Local).AddTicks(9472), new DateTime(2026, 5, 6, 13, 50, 15, 348, DateTimeKind.Local).AddTicks(9471) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(214), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(219) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(224), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(225) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(228), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(229) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(232), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(234) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(236), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(238) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(125), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(124) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(132), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(131) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9510), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9526) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9531), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9535) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9539), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9542) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9546), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9549) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9553), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9556) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9561), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9564) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9570), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9573) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9960), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9964) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9969), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9972) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9976), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9979) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9984), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9987) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9991), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9995) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9999), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(2) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(6), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(10) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(14), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(17) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(22), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(26) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(30), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(33) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(139), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(137) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(97), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(95) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(104), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(103) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8920), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8918) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8907), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8906) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8913), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8912) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8901), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8900) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8931), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8930) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8925), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8924) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8821), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8820) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8887), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8886) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8873), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8871) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8880), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8879) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8962), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8961) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8956), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8955) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8894), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8892) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8802), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8801) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8809), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8808) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8950), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8949) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8938), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8937) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8944), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8943) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9299), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9298) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9309), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9308) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(423), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(432) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(435), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(437) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(440), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(442) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(444), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(446) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(449), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(452) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(454), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(456) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(459), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(461) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(464), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(467) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(469), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(472) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(474), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(476) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(319), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(318) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(328), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(327) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(332), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(331) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(335), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(334) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(338), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(337) });
        }
    }
}
