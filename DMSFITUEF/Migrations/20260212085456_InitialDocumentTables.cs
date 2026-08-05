using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class InitialDocumentTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LoaiTaiLieus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiTaiLieus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TaiLieuMonHocs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaMon = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenTaiLieu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaLoaiTaiLieu = table.Column<int>(type: "int", nullable: false),
                    NguonGoc = table.Column<int>(type: "int", nullable: false),
                    DuongDan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiLieuMonHocs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaiLieuMonHocs_LoaiTaiLieus_MaLoaiTaiLieu",
                        column: x => x.MaLoaiTaiLieu,
                        principalTable: "LoaiTaiLieus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaiLieuMonHocs_MonHocs_MaMon",
                        column: x => x.MaMon,
                        principalTable: "MonHocs",
                        principalColumn: "MaMon",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9947), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9954) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9956), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9959) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9961), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9963) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9965), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9967) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9969), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9971) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9973), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9976) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9978), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9980) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9982), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9984) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(36), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(39) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(42), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(44) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(48), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(50) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(52), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(54) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(57), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(59) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(61), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(63) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(65), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(67) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(69), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(71) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(72), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(74) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(76), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(78) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(80), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(82) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(84), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(86) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(88), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(90) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(91), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(93) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(96), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(97) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(100), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(102) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(105), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(107) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(109), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(110) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(112), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(113) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(115), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(117) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9702), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9708) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9711), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9712) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9715), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9716) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9741), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9742) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9744), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9746) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(8158), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(8162) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(8169), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(8171) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(8177), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(8178) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(8180), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(8181) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(8183), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(8184) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9539), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9543) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9545), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9547) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9549), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9550) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9552), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9554) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9556), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9557) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9253), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9252) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9261), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9261) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9267), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9266) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9603), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9605) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9608), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9610) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9612), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9614) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9618), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9620) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9622), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9624) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9626), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9628) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9630), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9632) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9634), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9636) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9638), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9640) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9842), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9851) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9854), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9858) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9861), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9865) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9868), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9870) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9874), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9875) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9878), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9880) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9883), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9885) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(190), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(194) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(199), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(202) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(205), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(207) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(209), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(211) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(214), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(216) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(219), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(221) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(234), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(237) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(240), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(243) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(246), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(248) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(251), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(254) });

            migrationBuilder.InsertData(
                table: "MonHocs",
                columns: new[] { "MaMon", "GiaoTrinhUEF", "MaKhoa", "MoTa", "MonHocTQ", "NgayCapNhat", "NgayTao", "Slide", "SoTinChiLT", "SoTinChiTH", "TenMon", "TrangThai" },
                values: new object[,]
                {
                    { "AI2401", 0, 3, "Giới thiệu các thuật toán học máy, tiền xử lý dữ liệu và ứng dụng thực tế.", null, new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(329), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(328), 0, 2, 1, "Machine Learning cơ bản", 1 },
                    { "CS2502", 0, 11, "Tìm hiểu về công nghệ chuỗi khối, mạng phi tập trung và hợp đồng thông minh.", null, new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(333), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(332), 0, 3, 0, "Blockchain", 1 },
                    { "IT1501", 0, 4, "Kiến thức cơ bản về phần cứng, phần mềm máy tính và tư duy lập trình sơ khai.", null, new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(337), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(336), 0, 2, 1, "Tin học đại cương", 1 },
                    { "IT2201", 0, 1, "Môn học về các cấu trúc lưu trữ dữ liệu và thuật toán xử lý cơ bản.", null, new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(320), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(319), 0, 2, 1, "Cấu trúc dữ liệu và Giải thuật", 1 },
                    { "IT2305", 0, 2, "Xây dựng ứng dụng web theo mô hình MVC với ASP.NET Core và Entity Framework.", null, new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(325), new DateTime(2026, 2, 12, 15, 54, 54, 762, DateTimeKind.Local).AddTicks(324), 0, 2, 1, "Lập trình .NET Core MVC", 1 }
                });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9436), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9434) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9425), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9425) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9430), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9429) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9420), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9420) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9445), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9444) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9440), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9440) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9351), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9350) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9411), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9408) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9400), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9399) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9404), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9404) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9467), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9466) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9463), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9462) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9416), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9416) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9341), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9341) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9346), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9346) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9458), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9457) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9450), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9449) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9454), new DateTime(2026, 2, 12, 15, 54, 54, 761, DateTimeKind.Local).AddTicks(9453) });

            migrationBuilder.CreateIndex(
                name: "IX_TaiLieuMonHocs_MaLoaiTaiLieu",
                table: "TaiLieuMonHocs",
                column: "MaLoaiTaiLieu");

            migrationBuilder.CreateIndex(
                name: "IX_TaiLieuMonHocs_MaMon",
                table: "TaiLieuMonHocs",
                column: "MaMon");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaiLieuMonHocs");

            migrationBuilder.DropTable(
                name: "LoaiTaiLieus");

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
                keyValue: "IT1501");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT2201");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT2305");

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6357), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6360) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6361), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6363) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6365), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6366) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6368), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6369) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6371), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6372) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6374), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6375) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6377), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6378) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6380), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6381) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6409), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6411) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6413), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6414) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6416), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6418) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6419), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6421) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6422), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6424) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6425), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6427) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6428), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6430) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6431), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6433) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6434), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6436) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6437), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6439) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6440), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6442) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6443), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6445) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6446), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6448) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6450), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6451) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6453), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6454) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6456), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6457) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6459), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6460) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6463), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6464) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6466), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6467) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6469), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6470) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6229), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6232) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6234), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6235) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6237), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6238) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6240), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6241) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6243), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6244) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5599), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5602) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5606), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5608) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5610), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5611) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5613), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5614) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5616), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5617) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6107), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6110) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6113), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6114) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6116), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6118) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6120), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6121) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6123), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6124) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5903), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5903) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5909), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5909) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5914), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5914) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6151), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6153) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6155), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6157) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6159), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6160) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6162), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6164) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6167), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6169) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6171), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6173) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6175), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6177) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6178), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6180) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6182), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6184) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6283), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6288) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6291), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6293) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6303), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6304) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6307), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6309) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6311), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6313) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6315), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6317) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6319), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6321) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6508), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6510) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6512), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6514) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6516), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6518) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6520), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6522) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6524), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6526) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6528), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6529) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6531), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6533) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6535), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6537) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6539), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6541) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6543), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6544) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6034), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6033) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6027), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6026) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6030), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6030) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6023), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6022) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6042), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6041) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6037), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6037) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5979), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5978) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6016), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6015) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6008), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6007) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6012), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6011) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6060), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6059) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6057), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6056) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6019), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6019) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5970), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5969) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5975), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(5974) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6053), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6052) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6046), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6045) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6049), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6049) });
        }
    }
}
