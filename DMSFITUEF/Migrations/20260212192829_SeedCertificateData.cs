using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class SeedCertificateData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LoaiChungChis",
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
                    table.PrimaryKey("PK_LoaiChungChis", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChungChis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenChungChi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LoaiChungChiId = table.Column<int>(type: "int", nullable: false),
                    GiangVienMaGV = table.Column<string>(type: "nvarchar(20)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChungChis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChungChis_GiangViens_GiangVienMaGV",
                        column: x => x.GiangVienMaGV,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV");
                    table.ForeignKey(
                        name: "FK_ChungChis_LoaiChungChis_LoaiChungChiId",
                        column: x => x.LoaiChungChiId,
                        principalTable: "LoaiChungChis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GiangVienChungChis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaGV = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    ChungChiId = table.Column<int>(type: "int", nullable: false),
                    SoHieu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayCap = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayHetHan = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DiemSo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    XepLoai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiCap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThaiXacMinh = table.Column<int>(type: "int", nullable: false),
                    DuongDanFile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiangVienChungChis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GiangVienChungChis_ChungChis_ChungChiId",
                        column: x => x.ChungChiId,
                        principalTable: "ChungChis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GiangVienChungChis_GiangViens_MaGV",
                        column: x => x.MaGV,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_ChungChis_GiangVienMaGV",
                table: "ChungChis",
                column: "GiangVienMaGV");

            migrationBuilder.CreateIndex(
                name: "IX_ChungChis_LoaiChungChiId",
                table: "ChungChis",
                column: "LoaiChungChiId");

            migrationBuilder.CreateIndex(
                name: "IX_GiangVienChungChis_ChungChiId",
                table: "GiangVienChungChis",
                column: "ChungChiId");

            migrationBuilder.CreateIndex(
                name: "IX_GiangVienChungChis_MaGV",
                table: "GiangVienChungChis",
                column: "MaGV");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GiangVienChungChis");

            migrationBuilder.DropTable(
                name: "ChungChis");

            migrationBuilder.DropTable(
                name: "LoaiChungChis");

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(2812), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(2817) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(2820), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(2822) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3681), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3684) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3686), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3689) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3691), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3692) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3694), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3695) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3696), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3698) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3699), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3700) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3702), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3703) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3704), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3706) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3735), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3736) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3738), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3739) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3740), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3742) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3744), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3746) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3747), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3748) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3750), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3751) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3752), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3754) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3755), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3756) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3758), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3759) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3760), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3762) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3763), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3764) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3766), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3767) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3768), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3770) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3771), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3772) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3774), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3775) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3776), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3777) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3779), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3780) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3781), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3783) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3785), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3786) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3788), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3789) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3542), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3545) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3547), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3548) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3550), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3551) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3552), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3553) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3555), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3556) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3148), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3151) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3153), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3155) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3156), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3157) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3159), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3160) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3162), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3163) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3387), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3390) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3393), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3394) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3396), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3397) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3399), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3400) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3402), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3403) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3218), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3218) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3223), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3223) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3228), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3227) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3429), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3431) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3433), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3434) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3436), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3438) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3440), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3441) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3443), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3445) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3446), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3448) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3450), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3451) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3453), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3456) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3457), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3459) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3957), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3960) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3962), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3963) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3964), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3965) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3967), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3968) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3969), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3970) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3922), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3922) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3926), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3925) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3603), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3608) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3611), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3614) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3617), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3619) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3621), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3623) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3625), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3628) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3630), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3632) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3634), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3637) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3828), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3830) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3841), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3843) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3846), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3848) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3850), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3852) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3854), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3856) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3858), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3860) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3863), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3865) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3867), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3869) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3871), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3874) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3876), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3878) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3929), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3928) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3915), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3914) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3919), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3918) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3324), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3323) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3317), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3316) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3320), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3320) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3314), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3313) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3330), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3330) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3327), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3326) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3273), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3272) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3307), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3306) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3300), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3299) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3304), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3303) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3348), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3347) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3344), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3343) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3310), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3310) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3265), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3265) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3269), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3269) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3340), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3340) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3333), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3333) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3337), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3336) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3499), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3499) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3503), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(3503) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4064), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4068) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4070), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4072) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4073), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4076) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4077), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4079) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4080), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4081) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4083), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4084) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4085), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4087) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4088), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4089) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4091), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4092) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4093), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4094) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4009), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4009) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4015), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4014) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4017), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4017) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4019), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4019) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4021), new DateTime(2026, 2, 13, 2, 26, 46, 540, DateTimeKind.Local).AddTicks(4021) });
        }
    }
}
