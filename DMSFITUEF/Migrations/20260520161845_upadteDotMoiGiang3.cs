using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class upadteDotMoiGiang3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DotMoiGiangs_MaHocKy_DotSo",
                table: "DotMoiGiangs");

            migrationBuilder.DropColumn(
                name: "DotSo",
                table: "DotMoiGiangs");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1901), new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1900) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1906), new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1905) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1909), new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1908) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1912), new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1911) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6194), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6141) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6239), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6238) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6250), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6249) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1988), new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1993) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1997), new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(2000) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8175), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8189) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8191), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8194) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8200), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8202) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8204), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8206) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8208), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8212) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8214), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8215) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8217), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8219) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8221), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8223) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8315), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8318) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8321), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8323) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8325), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8327) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8329), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8332) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8334), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8336) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8338), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8340) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8342), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8344) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8346), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8348) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8350), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8355) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8357), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8359) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8361), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8363) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8366), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8370) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8372), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8374) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8377), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8379) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8381), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8383) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8384), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8386) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8388), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8390) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8392), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8394) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8397), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8399) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8401), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8402) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7761), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7766) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7769), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7771) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7774), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7777) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7779), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7781) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7783), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7785) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6473), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6477) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6557), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6560) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6564), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6566) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6569), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6570) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6573), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6574) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7223), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7227) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7230), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7232) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7235), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7237) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7240), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7242) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7244), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7246) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6680), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6679) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6689), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6688) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6694), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6694) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7303), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7308) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7311), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7313) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7315), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7318) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7323), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7325) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7327), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7329) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7331), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7333) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7336), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7338) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7339), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7342) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7344), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7346) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1482), new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1458) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1490), new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1489) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1492), new DateTime(2026, 5, 20, 23, 18, 42, 577, DateTimeKind.Local).AddTicks(1492) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9255), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9259) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9264), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9266) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9269), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9270) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9272), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9274) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9276), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9277) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9152), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9151) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9159), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9158) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7874), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7890) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7893), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7897) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8010), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8014) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8018), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8021) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8024), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8027) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8030), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8033) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8036), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8039) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8553), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8557) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8574), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8576) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8582), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8590) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8593), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8596) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8600), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8602) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8606), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8614) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8963), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8969) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8975), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8978) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8981), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8984) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8986), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(8989) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9163), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9163) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9141), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9139) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9147), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9146) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7049), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7048) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6893), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6892) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7043), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7042) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6888), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6887) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7064), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7063) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7057), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7056) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6808), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6807) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6874), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6873) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6862), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6861) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6868), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6867) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7095), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7094) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7090), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7089) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6883), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6882) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6796), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6795) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6802), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(6802) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7084), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7081) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7070), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7069) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7076), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7075) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7656), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7646) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7661), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(7660) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9561), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9567) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9570), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9572) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9575), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9577) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9579), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9581) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9583), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9589) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9592), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9594) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9596), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9599) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9601), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9603) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9605), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9607) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9609), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9611) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9371), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9370) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9379), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9378) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9383), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9382) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9386), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9385) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9489), new DateTime(2026, 5, 20, 23, 18, 42, 585, DateTimeKind.Local).AddTicks(9488) });

            migrationBuilder.CreateIndex(
                name: "IX_DotMoiGiangs_MaHocKy",
                table: "DotMoiGiangs",
                column: "MaHocKy");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DotMoiGiangs_MaHocKy",
                table: "DotMoiGiangs");

            migrationBuilder.AddColumn<int>(
                name: "DotSo",
                table: "DotMoiGiangs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3035), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3034) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3038), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3037) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3040), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3039) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3041), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3041) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4900), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4891) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4916), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4916) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4921), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4921) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3084), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3088) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3091), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3093) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5508), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5512) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5514), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5516) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5518), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5520) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5521), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5523) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5524), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5525) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5527), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5528) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5529), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5531) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5532), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5533) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5564), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5565) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5567), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5568) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5570), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5571) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5572), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5574) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5575), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5576) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5578), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5579) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5581), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5582) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5584), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5585) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5586), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5589) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5590), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5591) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5593), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5594) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5595), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5597) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5598), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5599) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5601), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5602) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5604), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5605) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5606), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5608) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5609), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5610) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5612), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5613) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5614), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5616) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5617), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5618) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5385), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5388) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5390), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5391) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5393), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5394) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5396), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5397) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5399), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5400) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4969), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4972) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4976), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4977) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4980), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4981) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4983), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4984) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4986), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4987) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5228), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5231) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5233), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5234) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5235), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5236) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5238), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5239) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5241), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5242) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5035), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5035) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5041), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5040) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5045), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5045) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5268), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5270) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5272), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5274) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5275), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5277) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5278), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5280) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5282), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5284) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5285), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5287) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5289), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5290) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5292), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5294) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5295), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5297) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(2813), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(2798) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(2818), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(2817) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(2820), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(2820) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5779), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5782) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5784), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5785) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5786), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5787) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5789), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5790) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5792), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5792) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5740), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5740) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5745), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5744) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5437), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5444) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5446), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5449) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5452), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5454) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5456), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5458) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5461), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5463) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5465), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5467) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5470), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5472) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5659), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5662) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5664), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5666) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5668), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5671) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5674), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5676) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5678), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5680) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5682), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5685) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5687), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5689) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5691), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5693) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5695), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5697) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5700), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5702) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5748), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5748) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5733), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5732) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5737), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5736) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5159), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5159) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5152), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5151) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5156), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5155) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5148), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5148) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5166), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5166) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5163), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5162) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5101), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5100) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5136), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5135) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5128), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5127) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5132), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5131) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5184), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5184) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5181), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5180) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5144), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5144) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5093), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5092) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5097), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5096) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5177), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5177) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5170), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5169) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5174), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5173) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5334), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5333) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5343), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5342) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5884), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5888) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5890), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5891) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5892), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5894) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5895), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5896) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5903), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5905) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5906), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5907) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5909), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5910) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5911), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5912) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5914), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5915) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5916), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5918) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5834), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5833) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5838), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5838) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5840), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5840) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5842), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5842) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5844), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5844) });

            migrationBuilder.CreateIndex(
                name: "IX_DotMoiGiangs_MaHocKy_DotSo",
                table: "DotMoiGiangs",
                columns: new[] { "MaHocKy", "DotSo" },
                unique: true);
        }
    }
}
