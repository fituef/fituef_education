using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class UPDATEuSER : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(8965), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(8963) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(8969), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(8968) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(8971), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(8971) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(8975), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(8974) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9502), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9500) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9528), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9527) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9537), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9536) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9080), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9084) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9089), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9091) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(777), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(782) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(784), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(786) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(789), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(791) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(792), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(794) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(797), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(798) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(800), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(802) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(804), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(805) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(808), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(809) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(862), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(864) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(867), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(868) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(870), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(873) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(875), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(877) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(879), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(881) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(883), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(884) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(886), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(887) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(889), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(891) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(893), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(895) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(896), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(898) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(899), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(902) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(904), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(905) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(907), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(909) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(911), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(912) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(914), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(916) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(917), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(919) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(921), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(923) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(924), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(928) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(929), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(931) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(933), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(935) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(538), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(547) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(550), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(551) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(553), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(555) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(557), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(558) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(560), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(562) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9599), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9611) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9614), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9616) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9619), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9620) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9628), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9630) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9632), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9634) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(281), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(286) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(289), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(290) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(292), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(294) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(296), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(298) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(300), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(302) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9774), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9773) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9781), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9781) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9788), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9787) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(350), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(354) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(357), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(359) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(361), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(364) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(366), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(368) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(370), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(372) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(374), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(376) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(379), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(381) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(383), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(386) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(388), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(390) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(7981), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(7949) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(7988), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(7988) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(7991), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(7990) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1215), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1218) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1220), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1222) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1223), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1224) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1226), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1227) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1229), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1230) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1142), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1141) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1146), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1145) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(639), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(652) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(655), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(659) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(663), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(667) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(683), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(686) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(690), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(695) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(698), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(701) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(704), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(706) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1015), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1018) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1022), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1025) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1028), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1031) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1034), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1037) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1040), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1042) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1045), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1047) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1050), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1052) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1055), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1058) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1070), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1074) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1077), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1079) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1150), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1149) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1132), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1131) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1137), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1137) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(150), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(149) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(133), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(132) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(139), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(138) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(129), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(128) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(158), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(157) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(154), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(153) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9878), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9877) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(119), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(117) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(62), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(61) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(66), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(65) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(185), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(184) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(179), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(178) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(123), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(123) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9868), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9867) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9873), new DateTime(2026, 2, 28, 22, 57, 23, 149, DateTimeKind.Local).AddTicks(9872) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(169), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(169) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(162), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(161) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(166), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(165) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(460), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(459) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(469), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(469) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1368), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1374) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1375), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1377) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1379), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1380) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1382), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1383) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1385), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1386) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1388), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1389) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1391), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1392) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1393), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1395) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1396), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1398) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1399), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1401) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1294), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1293) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1300), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1299) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1303), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1302) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1306), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1306) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1309), new DateTime(2026, 2, 28, 22, 57, 23, 150, DateTimeKind.Local).AddTicks(1309) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "AspNetUsers",
                type: "nvarchar(21)",
                maxLength: 21,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2669), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2666) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2676), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2675) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2680), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2679) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2683), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2682) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2842), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2841) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2860), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2859) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2869), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2869) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2762), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2768) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2774), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2777) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4110), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4114) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4117), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4120) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4122), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4124) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4127), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4129) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4131), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4134) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4136), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4138) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4141), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4143) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4145), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4147) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4198), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4200) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4203), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4205) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4208), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4210) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4212), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4214) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4217), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4219) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4221), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4225) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4227), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4229) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4232), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4234) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4236), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4238) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4240), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4242) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4245), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4247) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4249), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4251) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4254), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4256) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4258), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4260) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4263), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4265) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4267), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4379) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4383), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4385) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4387), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4390) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4392), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4394) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4396), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4399) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3863), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3867) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3871), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3872) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3875), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3877) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3880), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3882) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3885), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3887) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2929), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2933) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2987), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2991) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2994), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2996) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3000), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3002) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3006), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3008) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3520), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3525) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3531), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3533) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3536), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3538) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3542), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3543) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3547), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3549) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3159), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3158) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3170), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3168) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3178), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3177) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3642), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3646) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3649), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3652) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3658), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3661) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3668), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3671) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3674), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3677) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3680), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3683) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3687), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3690) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3694), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3698) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3702), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3705) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(1717), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(1685) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(1725), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(1724) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(1752), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(1751) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4737), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4741) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4744), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4746) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4749), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4751) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4754), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4755) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4758), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4760) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4660), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4659) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4667), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4666) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3961), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3973) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3979), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3982) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3986), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3989) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3993), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3996) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4001), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4004) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4007), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4010) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4015), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4019) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4476), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4482) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4487), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4491) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4496), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4499) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4504), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4507) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4512), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4516) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4520), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4524) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4530), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4533) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4538), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4541) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4546), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4550) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4555), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4558) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4674), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4673) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4643), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4641) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4653), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4652) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3374), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3373) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3360), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3359) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3367), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3366) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3353), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3352) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3387), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3386) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3381), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3380) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3269), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3268) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3339), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3338) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3325), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3323) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3332), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3331) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3441), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3439) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3434), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3432) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3346), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3345) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3252), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3251) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3261), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3260) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3426), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3425) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3395), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3394) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3419), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3417) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3781), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3780) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3789), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3788) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5060), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5067) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5070), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5072) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5074), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5076) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5079), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5080) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5083), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5085) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5087), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5089) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5092), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5094) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5096), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5098) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5101), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5102) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5105), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5107) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4972), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4970) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4979), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4978) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4983), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4982) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4986), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4985) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4989), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4988) });
        }
    }
}
