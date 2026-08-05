using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class addDeXuat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DanhMucDeXuat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDanhMuc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhMucDeXuat", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DeXuatGiangVien",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaGV = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    HocKyId = table.Column<int>(type: "int", nullable: false),
                    DanhMucDeXuatId = table.Column<int>(type: "int", nullable: false),
                    TieuDe = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhanHoi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayGui = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayPhanHoi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiPhanHoi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeXuatGiangVien", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeXuatGiangVien_DanhMucDeXuat_DanhMucDeXuatId",
                        column: x => x.DanhMucDeXuatId,
                        principalTable: "DanhMucDeXuat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DeXuatGiangVien_GiangViens_MaGV",
                        column: x => x.MaGV,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DeXuatGiangVien_HocKys_HocKyId",
                        column: x => x.HocKyId,
                        principalTable: "HocKys",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2206), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2204) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2209), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2209) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2211), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2210) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2212), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2212) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9664), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9646) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9677), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9677) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9685), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9685) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2284), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2288) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2292), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(2294) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(496), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(500) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(502), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(504) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(505), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(506) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(508), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(509) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(510), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(511) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(513), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(514) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(515), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(517) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(518), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(519) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(550), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(551) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(553), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(554) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(556), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(557) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(558), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(560) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(561), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(562) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(563), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(565) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(566), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(567) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(569), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(570) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(571), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(572) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(574), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(575) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(576), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(578) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(579), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(580) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(581), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(583) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(584), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(585) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(587), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(588) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(590), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(592) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(593), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(594) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(596), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(597) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(598), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(599) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(601), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(602) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(246), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(249) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(251), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(252) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(254), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(255) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(257), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(258) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(259), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(260) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9749), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9752) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9780), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9782) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9784), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9785) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9787), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9788) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9790), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9791) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(93), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(97) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(99), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(100) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(101), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(102) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(104), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(105) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(106), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(107) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9842), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9841) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9847), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9847) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9851), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9851) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(132), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(135) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(137), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(138) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(140), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(142) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(143), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(145) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(147), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(148) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(150), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(153) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(154), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(156) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(158), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(159) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(161), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(163) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(1544), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(1505) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(1549), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(1549) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(1552), new DateTime(2026, 6, 23, 10, 38, 41, 407, DateTimeKind.Local).AddTicks(1551) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(852), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(855) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(857), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(858) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(859), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(860) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(862), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(863) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(864), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(865) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(805), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(805) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(808), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(808) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(303), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(311) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(313), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(316) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(318), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(321) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(427), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(430) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(432), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(434) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(436), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(438) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(440), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(442) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(634), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(637) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(639), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(641) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(644), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(646) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(648), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(650) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(651), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(653) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(655), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(657) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(660), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(664) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(666), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(668) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(761), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(764) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(766), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(768) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(811), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(811) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(799), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(798) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(802), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(802) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9952), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9951) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9945), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9945) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9948), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9948) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9942), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9941) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(2), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(1) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9998), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9997) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9903), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9902) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9935), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9934) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9928), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9927) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9932), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9931) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(50), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(49) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(46), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(46) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9938), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9938) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9895), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9894) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9899), new DateTime(2026, 6, 23, 10, 38, 41, 418, DateTimeKind.Local).AddTicks(9899) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(13), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(12) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(6), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(5) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(10), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(9) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(197), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(197) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(201), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(201) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(959), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(963) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(965), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(966) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(968), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(969) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(970), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(971) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(972), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(974) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(975), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(976) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(977), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(979) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(980), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(981) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(982), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(984) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(985), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(986) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(912), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(911) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(917), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(916) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(919), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(919) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(921), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(920) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(923), new DateTime(2026, 6, 23, 10, 38, 41, 419, DateTimeKind.Local).AddTicks(922) });

            migrationBuilder.CreateIndex(
                name: "IX_DeXuatGiangVien_DanhMucDeXuatId",
                table: "DeXuatGiangVien",
                column: "DanhMucDeXuatId");

            migrationBuilder.CreateIndex(
                name: "IX_DeXuatGiangVien_HocKyId",
                table: "DeXuatGiangVien",
                column: "HocKyId");

            migrationBuilder.CreateIndex(
                name: "IX_DeXuatGiangVien_MaGV",
                table: "DeXuatGiangVien",
                column: "MaGV");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeXuatGiangVien");

            migrationBuilder.DropTable(
                name: "DanhMucDeXuat");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3421), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3420) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3424), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3424) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3426), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3426) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3428), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3427) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1430), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1424) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1442), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1442) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1446), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1446) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3456), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3461) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3464), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3465) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2061), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2065) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2066), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2068) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2069), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2070) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2071), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2072) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2074), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2075) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2076), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2077) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2078), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2079) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2081), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2082) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2105), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2106) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2108), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2109) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2110), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2111) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2112), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2114) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2116), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2117) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2118), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2119) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2121), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2122) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2123), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2124) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2125), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2126) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2127), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2129) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2130), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2131) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2132), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2133) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2134), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2135) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2136), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2138) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2139), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2140) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2141), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2142) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2143), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2144) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2146), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2147) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2148), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2149) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2151), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2152) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1959), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1962) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1963), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1965) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1966), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1967) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1968), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1969) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1971), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1972) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1491), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1493) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1496), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1497) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1499), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1499) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1501), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1502) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1504), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1505) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1763), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1767) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1768), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1770) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1771), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1772) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1774), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1775) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1776), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1777) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1541), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1540) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1612), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1611) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1616), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1616) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1801), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1803) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1805), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1806) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1808), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1809) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1811), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1812) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1814), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1815) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1817), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1818) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1820), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1821) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1823), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1824) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1883), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1886) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3285), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3270) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3289), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3289) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3292), new DateTime(2026, 6, 20, 11, 16, 2, 391, DateTimeKind.Local).AddTicks(3291) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2364), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2366) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2367), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2368) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2370), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2370) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2372), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2373) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2374), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2375) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2326), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2325) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2329), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2328) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1999), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2005) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2008), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2010) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2012), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2014) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2016), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2018) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2020), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2022) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2024), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2026) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2028), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2030) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2257), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2259) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2261), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2263) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2265), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2267) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2268), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2270) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2272), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2274) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2275), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2277) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2279), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2281) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2282), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2284) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2286), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2288) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2289), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2292) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2331), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2331) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2319), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2319) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2323), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2322) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1703), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1702) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1697), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1696) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1700), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1699) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1694), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1693) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1709), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1709) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1706), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1705) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1657), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1656) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1687), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1687) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1681), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1680) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1684), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1684) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1725), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1724) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1722), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1721) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1690), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1690) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1650), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1649) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1653), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1653) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1719), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1718) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1713), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1712) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1716), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1715) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1922), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1922) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1925), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(1925) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2487), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2491) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2493), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2494) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2495), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2496) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2497), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2498) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2500), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2501) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2502), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2503) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2504), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2505) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2506), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2507) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2508), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2510) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2511), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2512) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2404), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2404) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2408), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2408) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2411), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2410) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2412), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2412) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2414), new DateTime(2026, 6, 20, 11, 16, 2, 393, DateTimeKind.Local).AddTicks(2414) });
        }
    }
}
