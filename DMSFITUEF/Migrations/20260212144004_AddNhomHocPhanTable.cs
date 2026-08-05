using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class AddNhomHocPhanTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NhomHocPhanId",
                table: "MonHocs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "NhomHocPhans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNhom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MaKhoa = table.Column<int>(type: "int", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhomHocPhans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NhomHocPhans_KhoaHocs_MaKhoa",
                        column: x => x.MaKhoa,
                        principalTable: "KhoaHocs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5385), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5390) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5392), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5393) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5395), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5396) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5398), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5399) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5401), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5402) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5404), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5405) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5406), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5408) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5409), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5411) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5439), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5440) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5442), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5443) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5445), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5446) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5447), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5449) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5450), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5452) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5453), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5454) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5456), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5457) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5460), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5461) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5463), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5464) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5465), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5467) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5468), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5470) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5478), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5479) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5481), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5482) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5484), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5485) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5487), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5488) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5489), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5491) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5492), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5494) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5495), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5497) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5498), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5499) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5501), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5502) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5266), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5270) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5272), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5273) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5275), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5276) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5278), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5279) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5281), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5282) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4647), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4650) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4653), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4655) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4657), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4658) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4660), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4661) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4663), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4664) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5108), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5111) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5113), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5114) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5116), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5117) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5119), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5120) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5121), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5123) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4936), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4935) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4942), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4942) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4947), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4947) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5151), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5154) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5164), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5166) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5168), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5170) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5171), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5173) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5175), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5177) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5179), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5180) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5182), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5184) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5186), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5188) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5189), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5191) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5665), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5667) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5669), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5670) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5672), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5673) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5675), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5676) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5678), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5678) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5628), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5628), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5632), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5631), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5318), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5325), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5327), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5330), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5332), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5335), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5337), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5339), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5341), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5343), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5345), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5348), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5350), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5352), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5540), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5543), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5546), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5548), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5551), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5553), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5555), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5557), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5559), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5562), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5564), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5566), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5569), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5572), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5574), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5576), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5579), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5581), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5583), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5585), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5635), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5635), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5621), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5620), 1 });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao", "NhomHocPhanId" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5625), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5624), 1 });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5040), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5040) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5033), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5032) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5037), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5036) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5030), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5029) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5047), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5047) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5044), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5043) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4989), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4988) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5022), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5021) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5015), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5014) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5018), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5018) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5065), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5064) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5061), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5061) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5026), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5025) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4981), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4981) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4985), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(4985) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5058), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5057) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5051), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5050) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5054), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5054) });

            migrationBuilder.InsertData(
                table: "NhomHocPhans",
                columns: new[] { "Id", "MaKhoa", "MoTa", "NgayCapNhat", "NgayTao", "TenNhom", "TrangThai" },
                values: new object[,]
                {
                    { 1, 1, null, new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5229), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5228), "Kiến thức cơ sở ngành", 1 },
                    { 2, 1, null, new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5233), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5232), "Kiến thức chuyên ngành", 1 }
                });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5756), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5759) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5760), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5762) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5764), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5765) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5766), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5768) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5769), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5771) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5772), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5773) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5775), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5776) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5778), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5779) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5781), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5782) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5784), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5785) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5715), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5715) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5719), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5719) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5722), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5721) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5724), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5724) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5726), new DateTime(2026, 2, 12, 21, 40, 3, 35, DateTimeKind.Local).AddTicks(5726) });

            migrationBuilder.CreateIndex(
                name: "IX_MonHocs_NhomHocPhanId",
                table: "MonHocs",
                column: "NhomHocPhanId");

            migrationBuilder.CreateIndex(
                name: "IX_NhomHocPhans_MaKhoa",
                table: "NhomHocPhans",
                column: "MaKhoa");

            migrationBuilder.AddForeignKey(
                name: "FK_MonHocs_NhomHocPhans_NhomHocPhanId",
                table: "MonHocs",
                column: "NhomHocPhanId",
                principalTable: "NhomHocPhans",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MonHocs_NhomHocPhans_NhomHocPhanId",
                table: "MonHocs");

            migrationBuilder.DropTable(
                name: "NhomHocPhans");

            migrationBuilder.DropIndex(
                name: "IX_MonHocs_NhomHocPhanId",
                table: "MonHocs");

            migrationBuilder.DropColumn(
                name: "NhomHocPhanId",
                table: "MonHocs");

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

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(435), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(434) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(438), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(438) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(165), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(169) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(171), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(173) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(175), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(177) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(179), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(180) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(182), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(184) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(186), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(188) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(189), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(191) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(357), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(359) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(361), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(363) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(365), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(366) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(368), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(371) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(373), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(374) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(376), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(378) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(380), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(381) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(383), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(385) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(387), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(389) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(390), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(392) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(441), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(440) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(421), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(420) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(424), new DateTime(2026, 2, 12, 17, 22, 12, 657, DateTimeKind.Local).AddTicks(423) });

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
        }
    }
}
