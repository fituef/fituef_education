using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class ThemPhuTrachMoiGiang2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7819), new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7818) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7823), new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7822) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7825), new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7824) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7827), new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7826) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7256), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7239) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7276), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7275) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7282), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7282) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7886), new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7890) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7893), new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7895) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8266), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8271) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8273), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8275) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8277), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8279) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8281), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8282) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8284), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8286) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8288), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8289) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8291), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8293) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8295), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8297) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8335), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8337) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8339), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8341) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8343), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8344) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8346), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8348) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8350), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8352) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8353), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8355) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8357), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8360) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8361), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8363) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8365), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8367) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8369), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8370) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8372), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8374) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8375), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8377) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8379), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8381) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8382), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8384) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8386), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8388) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8389), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8391) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8393), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8395) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8397), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8398) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8400), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8402) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8404), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8405) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8066), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8069) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8071), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8073) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8075), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8077) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8079), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8080) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8082), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8084) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7369), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7374) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7399), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7401) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7404), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7406) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7409), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7410) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7413), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7414) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7869), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7873) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7876), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7877) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7880), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7882) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7885), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7886) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7888), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7890) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7477), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7477) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7484), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7484) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7490), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7489) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7925), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7927) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7930), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7932) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7934), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7936) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7938), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7941) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7943), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7945) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7947), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7949) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7951), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7953) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7955), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7957) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7959), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7961) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7531), new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7513) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7537), new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7536) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7540), new DateTime(2026, 6, 23, 14, 26, 18, 636, DateTimeKind.Local).AddTicks(7540) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8704), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8707) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8710), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8711) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8713), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8715) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8717), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8718) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8720), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8721) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8656), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8656) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8661), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8660) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8131), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8140) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8143), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8147) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8149), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8152) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8187), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8190) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8193), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8196) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8199), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8202) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8204), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8207) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8456), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8459) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8462), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8465) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8468), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8470) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8473), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8475) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8478), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8481) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8483), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8486) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8488), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8491) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8590), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8593) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8597), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8599) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8602), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8605) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8665), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8664) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8646), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8645) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8651), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8650) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7779), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7778) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7612), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7611) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7616), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7616) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7607), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7606) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7789), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7789) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7785), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7784) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7555), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7554) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7598), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7597) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7588), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7587) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7593), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7592) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7811), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7811) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7807), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7806) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7602), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7602) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7544), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7543) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7550), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7549) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7803), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7802) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7794), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7793) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7798), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(7797) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8007), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8007) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8013), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8012) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8828), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8833) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8835), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8837) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8839), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8840) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8842), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8844) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8845), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8847) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8849), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8850) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8852), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8853) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8855), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8857) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8858), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8860) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8862), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8863) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8773), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8772) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8777), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8777) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8780), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8780) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8783), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8782) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8786), new DateTime(2026, 6, 23, 14, 26, 18, 644, DateTimeKind.Local).AddTicks(8785) });
        }
    }
}
