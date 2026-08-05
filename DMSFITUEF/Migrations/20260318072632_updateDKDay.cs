using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updateDKDay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GhiChu",
                table: "DangKyMonDays",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SoNamKinhNghiem",
                table: "DangKyMonDays",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4967), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4965) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4971), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4971) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4974), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4973) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4975), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4975) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5159), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5154) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5177), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5176) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5182), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5182) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5051), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5061) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5065), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5068) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6315), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6321) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6324), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6327) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6329), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6331) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6333), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6335) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6338), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6341) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6343), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6345) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6347), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6349) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6351), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6353) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6411), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6413) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6416), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6417) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6420), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6422) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6424), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6426) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6428), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6430) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6432), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6433) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6435), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6437) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6439), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6441) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6443), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6445) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6447), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6449) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6451), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6454) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6456), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6458) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6460), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6462) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6464), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6465) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6467), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6469) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6471), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6473) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6475), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6476) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6489), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6490) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6492), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6495) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6497), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6499) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6057), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6061) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6064), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6066) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6068), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6070) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6073), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6074) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6077), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6081) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5244), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5247) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5292), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5294) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5297), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5299) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5302), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5303) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5306), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5308) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5786), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5790) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5793), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5796) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5799), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5801) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5803), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5805) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5808), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5809) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5473), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5472) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5481), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5479) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5488), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5487) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5861), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5864) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5867), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5870) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5872), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5875) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5878), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5880) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5882), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5885) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5897), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5899) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5902), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5905) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5907), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5910) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5912), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5914) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4249), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4224) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4256), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4255) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4259), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4258) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6831), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6833) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6836), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6838) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6841), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6842) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6845), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6847) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6849), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6852) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6757), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6756) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6763), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6762) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6195), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6205) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6210), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6215) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6218), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6221) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6225), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6228) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6232), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6235) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6238), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6242) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6246), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6249) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6616), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6621) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6625), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6628) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6631), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6634) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6638), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6643) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6646), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6650) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6655), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6658) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6662), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6666) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6669), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6673) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6676), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6679) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6683), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6686) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6768), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6767) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6745), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6744) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6751), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6750) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5670), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5669) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5659), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5657) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5664), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5663) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5653), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5652) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5681), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5680) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5676), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5675) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5575), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5574) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5641), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5640) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5629), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5628) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5635), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5634) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5710), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5709) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5704), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5703) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5647), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5646) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5562), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5561) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5569), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5568) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5698), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5697) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5687), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5686) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5692), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5691) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5981), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5980) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5988), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5987) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7015), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7020) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7023), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7025) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7027), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7030) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7033), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7034) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7036), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7038) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7040), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7042) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7044), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7046) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7049), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7050) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7052), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7054) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7055), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7057) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6922), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6921) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6928), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6927) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6932), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6931) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6935), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6934) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6946), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6946) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GhiChu",
                table: "DangKyMonDays");

            migrationBuilder.DropColumn(
                name: "SoNamKinhNghiem",
                table: "DangKyMonDays");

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
    }
}
