using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class SeedCertificateData2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5571), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5576) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5579), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5580) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6098), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6101) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6103), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6105) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6106), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6107) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6109), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6110) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6111), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6113) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6114), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6115) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6116), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6118) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6119), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6120) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6150), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6152) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6154), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6155) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6156), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6157) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6159), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6160) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6161), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6162) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6164), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6165) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6166), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6167) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6169), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6171) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6172), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6173) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6175), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6176) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6177), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6178) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6180), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6181) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6182), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6183) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6185), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6186) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6187), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6188) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6190), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6191) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6192), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6193) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6195), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6196) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6197), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6198) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6199), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6201) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5999), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6002) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6004), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6005) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6007), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6008) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6010), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6011) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6012), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6013) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5655), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5658) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5660), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5661) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5663), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5664) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5666), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5667) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5668), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5669) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5867), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5873) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5875), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5876) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5878), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5879) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5880), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5881) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5884), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5885) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5706), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5706) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5711), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5711) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5716), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5715) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5909), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5911) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5912), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5914) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5916), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5918) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5920), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5921) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5923), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5924) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5926), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5928) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5929), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5931) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5932), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5934) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5936), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5937) });

            migrationBuilder.InsertData(
                table: "LoaiChungChis",
                columns: new[] { "Id", "MoTa", "NgayCapNhat", "NgayTao", "TenLoai", "TrangThai" },
                values: new object[,]
                {
                    { 1, "MOS, IC3, Microsoft Certifications", new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5250), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5235), "Tin học văn phòng", 1 },
                    { 2, "IELTS, TOEIC, JLPT, HSK", new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5254), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5254), "Ngoại ngữ", 1 },
                    { 3, "PMP, AWS, Google Cloud, Cisco", new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5265), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5264), "Chứng chỉ chuyên môn", 1 }
                });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6385), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6387) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6388), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6390) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6391), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6392) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6394), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6394) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6396), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6397) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6306), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6306) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6309), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6309) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6039), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6046) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6048), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6051) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6053), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6055) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6057), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6059) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6061), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6063) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6065), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6067) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6069), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6071) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6230), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6233) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6235), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6239) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6241), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6243) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6245), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6247) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6249), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6251) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6253), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6255) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6257), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6259) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6261), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6264) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6266), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6268) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6270), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6272) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6359), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6358) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6298), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6297) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6302), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6302) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5801), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5801) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5795), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5795) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5798), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5798) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5792), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5791) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5807), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5807) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5804), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5804) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5756), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5756) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5785), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5785) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5779), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5778) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5782), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5782) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5823), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5822) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5820), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5819) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5789), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5788) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5749), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5748) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5753), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5752) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5817), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5816) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5811), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5810) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5814), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5813) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5967), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5966) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5970), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5969) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6462), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6466) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6467), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6469) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6470), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6472) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6473), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6474) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6475), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6476) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6478), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6479) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6480), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6481) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6483), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6484) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6485), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6486) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6487), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6488) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6424), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6424) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6429), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6429) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6431), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6431) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6433), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6433) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6435), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6435) });

            migrationBuilder.InsertData(
                table: "ChungChis",
                columns: new[] { "Id", "GiangVienMaGV", "LoaiChungChiId", "NgayCapNhat", "NgayTao", "TenChungChi", "TrangThai" },
                values: new object[,]
                {
                    { 1, null, 1, new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5534), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5533), "MOS Excel 2019", 1 },
                    { 2, null, 2, new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5537), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5536), "IELTS Academic", 1 },
                    { 3, null, 2, new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5539), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5538), "JLPT N2", 1 },
                    { 4, null, 3, new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5540), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5540), "AWS Certified Developer", 1 }
                });

            migrationBuilder.InsertData(
                table: "GiangVienChungChis",
                columns: new[] { "Id", "ChungChiId", "DiemSo", "DuongDanFile", "GhiChu", "MaGV", "NgayCap", "NgayCapNhat", "NgayHetHan", "NgayTao", "NoiCap", "SoHieu", "TrangThai", "TrangThaiXacMinh", "XepLoai" },
                values: new object[,]
                {
                    { 1, 1, "950/1000", "/uploads/certs/gv001_mos.pdf", null, "GV001", new DateTime(2025, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5603), null, new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5602), "IIG Việt Nam", "MOS-EX-2025-01", 1, 1, "Master" },
                    { 2, 2, "8.0", "/uploads/certs/gv001_ielts.pdf", null, "GV001", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5620), new DateTime(2028, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5619), "IDP Education", "IELTS-AN-2026", 1, 1, "C1" },
                    { 3, 3, "150/180", "/uploads/certs/gv002_jlpt.pdf", null, "GV001", new DateTime(2025, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5626), null, new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5626), "Japan Foundation", "JLPT-N2-2025-009", 1, 0, "N2" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(6621), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(6625) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(6628), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(6630) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7477), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7480) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7481), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7483) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7484), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7485) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7486), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7487) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7489), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7490) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7491), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7492) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7493), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7495) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7496), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7497) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7523), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7524) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7525), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7527) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7528), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7529) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7530), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7533) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7534), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7535) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7537), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7538) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7539), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7540) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7541), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7542) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7544), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7545) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7546), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7547) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7548), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7550) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7551), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7552) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7553), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7554) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7555), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7557) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7558), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7559) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7560), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7561) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7562), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7564) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7565), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7566) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7567), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7569) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7571), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7572) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7352), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7356) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7358), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7359) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7361), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7362) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7363), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7364) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7366), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7366) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(6971), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(6973) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(6975), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(6976) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(6978), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(6979) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(6980), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(6981) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(6982), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(6983) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7222), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7225) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7227), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7228) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7229), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7230) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7232), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7233) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7234), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7235) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7027), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7026) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7032), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7031) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7035), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7035) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7257), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7259) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7260), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7262) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7263), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7265) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7266), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7268) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7269), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7270) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7272), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7273) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7275), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7276) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7277), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7279) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7280), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7283) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7715), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7717) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7719), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7720) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7721), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7722) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7723), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7724) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7726), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7727) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7681), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7681) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7684), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7683) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7398), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7406) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7408), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7410) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7412), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7414) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7416), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7418) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7420), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7422) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7424), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7429) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7439), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7441) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7605), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7607) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7609), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7611) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7612), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7614) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7616), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7618) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7620), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7622) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7623), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7625) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7627), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7629) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7631), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7632) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7634), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7636) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7638), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7641) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7687), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7686) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7674), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7674) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7677), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7677) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7117), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7116) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7111), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7111) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7114), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7113) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7108), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7108) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7132), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7131) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7129), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7128) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7075), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7074) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7102), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7102) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7097), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7096) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7100), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7099) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7181), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7181) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7143), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7143) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7105), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7105) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7068), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7068) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7072), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7071) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7140), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7140) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7135), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7134) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7137), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7137) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7311), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7311) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7315), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7314) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7808), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7812) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7813), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7814) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7816), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7817) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7818), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7819) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7820), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7821) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7823), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(8167) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(8168), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(8169) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(8170), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(8171) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(8173), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(8174) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(8175), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(8176) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7762), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7761) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7767), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7767) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7769), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7769) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7771), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7770) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7772), new DateTime(2026, 2, 13, 2, 28, 27, 626, DateTimeKind.Local).AddTicks(7772) });
        }
    }
}
