using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class UpdateKeyMonHoc2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DangKyMonDays_MonHocs_MaMon",
                table: "DangKyMonDays");

            migrationBuilder.DropForeignKey(
                name: "FK_HinhThucThiMonHocs_MonHocs_MaMon",
                table: "HinhThucThiMonHocs");

            migrationBuilder.DropForeignKey(
                name: "FK_LopHocs_MonHocs_MaMon",
                table: "LopHocs");

            migrationBuilder.DropForeignKey(
                name: "FK_SlideMonHoc_MonHocs_MaMon",
                table: "SlideMonHoc");

            migrationBuilder.DropForeignKey(
                name: "FK_TaiLieuMonHocs_MonHocs_MaMon",
                table: "TaiLieuMonHocs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MonHocs",
                table: "MonHocs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SlideMonHoc",
                table: "SlideMonHoc");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "AI2401");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "CS2502");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT001");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT002");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT003");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT004");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT005");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT006");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT007");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT008");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT009");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT010");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT011");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT012");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT013");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT014");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT015");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT016");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT017");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT1501");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT2201");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT2305");

            migrationBuilder.RenameTable(
                name: "SlideMonHoc",
                newName: "SlideMonHocs");

            migrationBuilder.RenameIndex(
                name: "IX_SlideMonHoc_MaMon",
                table: "SlideMonHocs",
                newName: "IX_SlideMonHocs_MaMon");

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "MonHocs",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MaMon",
                table: "MonHocs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MonHocs",
                table: "MonHocs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SlideMonHocs",
                table: "SlideMonHocs",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(218), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(225) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(226), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(227) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(229), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(230) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(239), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(241) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(242), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(243) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(244), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(246) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(247), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(248) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(249), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(250) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(275), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(276) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(278), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(279) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(280), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(281) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(282), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(284) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(285), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(286) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(288), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(289) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(290), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(291) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(292), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(294) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(295), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(296) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(297), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(298) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(301), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(302) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(303), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(304) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(305), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(307) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(308), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(309) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(310), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(311) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(313), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(314) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(315), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(316) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(317), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(319) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(320), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(321) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(322), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(323) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(117), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(119) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(121), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(122) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(124), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(125) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(126), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(127) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(129), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(130) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9488), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9491) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9494), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9495) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9497), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9498) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9500), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9500) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9502), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9503) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(20), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(23) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(25), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(26) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(27), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(28) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(30), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(31) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(32), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(33) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9844), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9843) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9849), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9849) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9853), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9853) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(57), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(59) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(61), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(62) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(64), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(65) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(66), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(68) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(69), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(71) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(72), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(74) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(75), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(76) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(78), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(79) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(80), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(82) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(472), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(474) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(476), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(477) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(478), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(479) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(481), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(482) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(483), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(484) });

            migrationBuilder.InsertData(
                table: "MonHocs",
                columns: new[] { "Id", "GiaoTrinhUEF", "MaKhoa", "MaMon", "MoTa", "MonHocTQ", "NgayCapNhat", "NgayTao", "Slide", "SoTinChiLT", "SoTinChiTH", "TenMon", "TrangThai" },
                values: new object[,]
                {
                    { "AI2401", 0, 3, "AI2401", "Giới thiệu các thuật toán học máy, tiền xử lý dữ liệu và ứng dụng thực tế.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(435), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(434), 0, 2, 1, "Machine Learning cơ bản", 1 },
                    { "CS2502", 0, 11, "CS2502", "Tìm hiểu về công nghệ chuỗi khối, mạng phi tập trung và hợp đồng thông minh.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(438), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(438), 0, 3, 0, "Blockchain", 1 },
                    { "IT001", 1, 1, "IT001", "Nghiên cứu các phương pháp tổ chức dữ liệu và các thuật toán tối ưu.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(165), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(169), 1, 2, 1, "Cấu trúc dữ liệu và Giải thuật", 1 },
                    { "IT002", 1, 1, "IT002", "Kiến thức về thiết kế database, ngôn ngữ SQL và quản trị dữ liệu.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(171), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(173), 1, 2, 1, "Cơ sở dữ liệu", 1 },
                    { "IT003", 0, 2, "IT003", "Lập trình hướng đối tượng cơ bản và nâng cao với ngôn ngữ C#.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(175), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(177), 1, 2, 1, "Lập trình C#", 1 },
                    { "IT004", 1, 2, "IT004", "Quy trình phân tích yêu cầu và thiết kế kiến trúc phần mềm.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(179), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(180), 0, 3, 0, "Phân tích và Thiết kế hệ thống", 1 },
                    { "IT005", 0, 3, "IT005", "Cung cấp các khái niệm cơ bản về AI, Machine Learning và các ứng dụng.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(182), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(184), 1, 2, 1, "Nhập môn Trí tuệ nhân tạo", 1 },
                    { "IT006", 1, 10, "IT006", "Xây dựng website với ASP.NET Core MVC và Web API.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(186), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(188), 1, 2, 1, "Lập trình Web nâng cao", 1 },
                    { "IT007", 1, 9, "IT007", "Các kỹ thuật mã hóa, phòng chống tấn công mạng và bảo mật hệ thống.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(189), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(191), 1, 3, 0, "An toàn bảo mật thông tin", 1 },
                    { "IT008", 1, 3, "IT008", "Cung cấp kiến thức cơ bản về ngôn ngữ Python và các thư viện xử lý dữ liệu.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(357), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(359), 1, 2, 1, "Lập trình Python", 1 },
                    { "IT009", 1, 3, "IT009", "Nghiên cứu cấu trúc bên trong, tập lệnh và cách vận hành của máy tính.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(361), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(363), 1, 3, 0, "Kiến trúc máy tính", 1 },
                    { "IT010", 1, 3, "IT010", "Tìm hiểu về quản lý tiến trình, bộ nhớ và hệ thống tệp tin trên OS.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(365), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(366), 1, 2, 1, "Hệ điều hành", 1 },
                    { "IT011", 1, 3, "IT011", "Kiến thức về mô hình OSI, TCP/IP và các thiết bị mạng cơ bản.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(368), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(371), 1, 2, 1, "Mạng máy tính cơ bản", 1 },
                    { "IT012", 0, 3, "IT012", "Kỹ thuật hiển thị và xử lý hình ảnh 2D, 3D bằng mã nguồn.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(373), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(374), 0, 2, 1, "Đồ họa máy tính", 1 },
                    { "IT013", 0, 11, "IT013", "Lập trình ứng dụng Android và iOS sử dụng Flutter hoặc React Native.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(376), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(378), 0, 2, 1, "Phát triển ứng dụng di động", 1 },
                    { "IT014", 1, 11, "IT014", "Quy trình kiểm thử, viết Test Case và các công cụ Automation Test.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(380), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(381), 0, 2, 1, "Kiểm thử phần mềm", 1 },
                    { "IT015", 0, 11, "IT015", "Tìm hiểu về Azure, AWS và cách triển khai hệ thống trên Cloud.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(383), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(385), 1, 2, 1, "Điện toán đám mây", 1 },
                    { "IT016", 0, 11, "IT016", "Các thuật toán nâng cao chất lượng hình ảnh và nhận dạng vật thể.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(387), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(389), 0, 2, 1, "Xử lý ảnh số", 1 },
                    { "IT017", 1, 11, "IT017", "Quản lý tiến độ, nguồn lực và rủi ro theo mô hình Agile/Scrum.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(390), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(392), 1, 3, 0, "Quản trị dự án phần mềm", 1 },
                    { "IT1501", 0, 4, "IT1501", "Kiến thức cơ bản về phần cứng, phần mềm máy tính và tư duy lập trình sơ khai.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(441), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(440), 0, 2, 1, "Tin học đại cương", 1 },
                    { "IT2201", 0, 1, "IT2201", "Môn học về các cấu trúc lưu trữ dữ liệu và thuật toán xử lý cơ bản.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(421), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(420), 0, 2, 1, "Cấu trúc dữ liệu và Giải thuật", 1 },
                    { "IT2305", 0, 2, "IT2305", "Xây dựng ứng dụng web theo mô hình MVC với ASP.NET Core và Entity Framework.", null, new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(424), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(423), 0, 2, 1, "Lập trình .NET Core MVC", 1 }
                });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9941), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9940) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9934), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9934) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9938), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9938) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9931), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9931) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9947), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9946) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9944), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9943) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9894), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9893) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9925), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9924) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9918), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9917) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9921), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9921) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9974), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9974) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9971), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9971) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9928), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9928) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9887), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9886) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9891), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9890) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9968), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9968) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9962), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9961) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9965), new DateTime(2026, 2, 12, 17, 22, 12, 656, DateTimeKind.Local).AddTicks(9964) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(553), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(557) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(558), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(560) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(561), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(562) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(563), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(564) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(565), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(566) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(568), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(569) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(570), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(571) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(572), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(573) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(574), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(576) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(577), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(579) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(515), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(515) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(519), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(518) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(521), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(520) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(523), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(522) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(525), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(524) });

            migrationBuilder.AddForeignKey(
                name: "FK_DangKyMonDays_MonHocs_MaMon",
                table: "DangKyMonDays",
                column: "MaMon",
                principalTable: "MonHocs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_HinhThucThiMonHocs_MonHocs_MaMon",
                table: "HinhThucThiMonHocs",
                column: "MaMon",
                principalTable: "MonHocs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LopHocs_MonHocs_MaMon",
                table: "LopHocs",
                column: "MaMon",
                principalTable: "MonHocs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SlideMonHocs_MonHocs_MaMon",
                table: "SlideMonHocs",
                column: "MaMon",
                principalTable: "MonHocs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaiLieuMonHocs_MonHocs_MaMon",
                table: "TaiLieuMonHocs",
                column: "MaMon",
                principalTable: "MonHocs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DangKyMonDays_MonHocs_MaMon",
                table: "DangKyMonDays");

            migrationBuilder.DropForeignKey(
                name: "FK_HinhThucThiMonHocs_MonHocs_MaMon",
                table: "HinhThucThiMonHocs");

            migrationBuilder.DropForeignKey(
                name: "FK_LopHocs_MonHocs_MaMon",
                table: "LopHocs");

            migrationBuilder.DropForeignKey(
                name: "FK_SlideMonHocs_MonHocs_MaMon",
                table: "SlideMonHocs");

            migrationBuilder.DropForeignKey(
                name: "FK_TaiLieuMonHocs_MonHocs_MaMon",
                table: "TaiLieuMonHocs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MonHocs",
                table: "MonHocs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SlideMonHocs",
                table: "SlideMonHocs");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305");

            migrationBuilder.RenameTable(
                name: "SlideMonHocs",
                newName: "SlideMonHoc");

            migrationBuilder.RenameIndex(
                name: "IX_SlideMonHocs_MaMon",
                table: "SlideMonHoc",
                newName: "IX_SlideMonHoc_MaMon");

            migrationBuilder.AlterColumn<string>(
                name: "MaMon",
                table: "MonHocs",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "MonHocs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MonHocs",
                table: "MonHocs",
                column: "MaMon");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SlideMonHoc",
                table: "SlideMonHoc",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6345), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6348) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6350), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6351) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6353), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6354) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6355), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6357) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6358), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6359) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6360), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6362) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6363), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6364) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6365), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6367) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6393), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6395) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6396), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6397) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6399), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6400) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6401), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6402) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6404), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6405) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6406), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6407) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6409), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6410) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6411), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6412) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6414), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6415) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6416), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6417) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6419), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6420) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6421), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6422) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6423), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6425) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6426), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6427) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6428), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6431) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6432), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6433) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6434), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6435) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6437), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6438) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6439), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6440) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6441), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6443) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6230), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6234) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6236), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6237) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6239), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6240) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6241), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6242) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6244), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6245) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5619), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5625) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5638), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5639) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5641), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5642) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5644), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5645) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5646), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5647) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6116), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6118) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6119), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6121) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6122), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6124) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6125), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6126) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6128), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6129) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5948), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5948) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5953), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5953) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5958), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5957) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6154), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6156) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6157), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6159) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6161), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6163) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6164), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6166) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6167), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6169) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6170), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6172) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6174), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6175) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6177), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6179) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6180), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6182) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6592), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6596) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6598), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6599) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6600), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6601) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6603), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6604) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6605), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6606) });

            migrationBuilder.InsertData(
                table: "MonHocs",
                columns: new[] { "MaMon", "GiaoTrinhUEF", "Id", "MaKhoa", "MoTa", "MonHocTQ", "NgayCapNhat", "NgayTao", "Slide", "SoTinChiLT", "SoTinChiTH", "TenMon", "TrangThai" },
                values: new object[,]
                {
                    { "AI2401", 0, null, 3, "Giới thiệu các thuật toán học máy, tiền xử lý dữ liệu và ứng dụng thực tế.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6557), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6556), 0, 2, 1, "Machine Learning cơ bản", 1 },
                    { "CS2502", 0, null, 11, "Tìm hiểu về công nghệ chuỗi khối, mạng phi tập trung và hợp đồng thông minh.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6559), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6559), 0, 3, 0, "Blockchain", 1 },
                    { "IT001", 1, null, 1, "Nghiên cứu các phương pháp tổ chức dữ liệu và các thuật toán tối ưu.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6284), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6292), 1, 2, 1, "Cấu trúc dữ liệu và Giải thuật", 1 },
                    { "IT002", 1, null, 1, "Kiến thức về thiết kế database, ngôn ngữ SQL và quản trị dữ liệu.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6294), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6296), 1, 2, 1, "Cơ sở dữ liệu", 1 },
                    { "IT003", 0, null, 2, "Lập trình hướng đối tượng cơ bản và nâng cao với ngôn ngữ C#.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6299), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6300), 1, 2, 1, "Lập trình C#", 1 },
                    { "IT004", 1, null, 2, "Quy trình phân tích yêu cầu và thiết kế kiến trúc phần mềm.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6302), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6304), 0, 3, 0, "Phân tích và Thiết kế hệ thống", 1 },
                    { "IT005", 0, null, 3, "Cung cấp các khái niệm cơ bản về AI, Machine Learning và các ứng dụng.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6306), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6307), 1, 2, 1, "Nhập môn Trí tuệ nhân tạo", 1 },
                    { "IT006", 1, null, 10, "Xây dựng website với ASP.NET Core MVC và Web API.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6309), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6311), 1, 2, 1, "Lập trình Web nâng cao", 1 },
                    { "IT007", 1, null, 9, "Các kỹ thuật mã hóa, phòng chống tấn công mạng và bảo mật hệ thống.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6313), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6314), 1, 3, 0, "An toàn bảo mật thông tin", 1 },
                    { "IT008", 1, null, 3, "Cung cấp kiến thức cơ bản về ngôn ngữ Python và các thư viện xử lý dữ liệu.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6480), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6482), 1, 2, 1, "Lập trình Python", 1 },
                    { "IT009", 1, null, 3, "Nghiên cứu cấu trúc bên trong, tập lệnh và cách vận hành của máy tính.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6484), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6485), 1, 3, 0, "Kiến trúc máy tính", 1 },
                    { "IT010", 1, null, 3, "Tìm hiểu về quản lý tiến trình, bộ nhớ và hệ thống tệp tin trên OS.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6487), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6489), 1, 2, 1, "Hệ điều hành", 1 },
                    { "IT011", 1, null, 3, "Kiến thức về mô hình OSI, TCP/IP và các thiết bị mạng cơ bản.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6497), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6499), 1, 2, 1, "Mạng máy tính cơ bản", 1 },
                    { "IT012", 0, null, 3, "Kỹ thuật hiển thị và xử lý hình ảnh 2D, 3D bằng mã nguồn.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6501), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6502), 0, 2, 1, "Đồ họa máy tính", 1 },
                    { "IT013", 0, null, 11, "Lập trình ứng dụng Android và iOS sử dụng Flutter hoặc React Native.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6504), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6506), 0, 2, 1, "Phát triển ứng dụng di động", 1 },
                    { "IT014", 1, null, 11, "Quy trình kiểm thử, viết Test Case và các công cụ Automation Test.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6507), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6509), 0, 2, 1, "Kiểm thử phần mềm", 1 },
                    { "IT015", 0, null, 11, "Tìm hiểu về Azure, AWS và cách triển khai hệ thống trên Cloud.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6511), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6513), 1, 2, 1, "Điện toán đám mây", 1 },
                    { "IT016", 0, null, 11, "Các thuật toán nâng cao chất lượng hình ảnh và nhận dạng vật thể.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6515), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6517), 0, 2, 1, "Xử lý ảnh số", 1 },
                    { "IT017", 1, null, 11, "Quản lý tiến độ, nguồn lực và rủi ro theo mô hình Agile/Scrum.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6519), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6520), 1, 3, 0, "Quản trị dự án phần mềm", 1 },
                    { "IT1501", 0, null, 4, "Kiến thức cơ bản về phần cứng, phần mềm máy tính và tư duy lập trình sơ khai.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6562), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6561), 0, 2, 1, "Tin học đại cương", 1 },
                    { "IT2201", 0, null, 1, "Môn học về các cấu trúc lưu trữ dữ liệu và thuật toán xử lý cơ bản.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6551), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6551), 0, 2, 1, "Cấu trúc dữ liệu và Giải thuật", 1 },
                    { "IT2305", 0, null, 2, "Xây dựng ứng dụng web theo mô hình MVC với ASP.NET Core và Entity Framework.", null, new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6554), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6554), 0, 2, 1, "Lập trình .NET Core MVC", 1 }
                });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6055), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6054) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6049), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6047) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6052), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6051) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6045), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6044) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6061), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6061) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6058), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6057) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6004), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6003) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6038), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6038) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6031), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6031) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6035), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6034) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6077), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6076) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6073), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6073) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6041), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6041) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5997), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(5996) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6001), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6000) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6070), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6070) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6064), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6064) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6067), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6067) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2720), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2728) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2731), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2733) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2734), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2735) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2737), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2738) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2740), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2741) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2742), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2743) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2744), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2746) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2747), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2748) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2749), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2750) });

            migrationBuilder.UpdateData(
                table: "SlideMonHoc",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2752), new DateTime(2026, 2, 12, 16, 41, 26, 700, DateTimeKind.Local).AddTicks(2753) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6642), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6641) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6647), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6647) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6649), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6649) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6651), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6651) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6654), new DateTime(2026, 2, 12, 16, 41, 26, 697, DateTimeKind.Local).AddTicks(6654) });

            migrationBuilder.AddForeignKey(
                name: "FK_DangKyMonDays_MonHocs_MaMon",
                table: "DangKyMonDays",
                column: "MaMon",
                principalTable: "MonHocs",
                principalColumn: "MaMon",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_HinhThucThiMonHocs_MonHocs_MaMon",
                table: "HinhThucThiMonHocs",
                column: "MaMon",
                principalTable: "MonHocs",
                principalColumn: "MaMon",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LopHocs_MonHocs_MaMon",
                table: "LopHocs",
                column: "MaMon",
                principalTable: "MonHocs",
                principalColumn: "MaMon",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SlideMonHoc_MonHocs_MaMon",
                table: "SlideMonHoc",
                column: "MaMon",
                principalTable: "MonHocs",
                principalColumn: "MaMon",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaiLieuMonHocs_MonHocs_MaMon",
                table: "TaiLieuMonHocs",
                column: "MaMon",
                principalTable: "MonHocs",
                principalColumn: "MaMon",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
