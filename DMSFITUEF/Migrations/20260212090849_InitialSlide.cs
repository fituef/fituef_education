using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class InitialSlide : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SlideMonHoc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenSlide = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SoChuong = table.Column<int>(type: "int", nullable: false),
                    DuongDanFile = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaMon = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SlideMonHoc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SlideMonHoc_MonHocs_MaMon",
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
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(696), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(700) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(702), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(704) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(705), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(706) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(708), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(709) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(711), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(712) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(722), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(723) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(724), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(726) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(727), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(728) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(756), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(758) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(760), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(761) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(763), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(764) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(765), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(767) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(768), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(769) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(771), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(772) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(773), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(775) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(776), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(777) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(779), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(780) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(782), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(783) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(784), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(785) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(787), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(788) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(790), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(791) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(792), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(794) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(795), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(796) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(797), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(799) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(801), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(803) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(804), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(805) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(807), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(808) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(810), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(811) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(549), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(552) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(554), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(555) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(557), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(558) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(560), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(561) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(562), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(563) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9470), new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9474) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9478), new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9479) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9481), new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9482) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9484), new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9485) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9486), new DateTime(2026, 2, 12, 16, 8, 47, 977, DateTimeKind.Local).AddTicks(9487) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(406), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(412) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(414), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(415) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(417), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(418) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(420), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(421) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(423), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(424) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(167), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(166) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(172), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(171) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(176), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(176) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(455), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(457) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(458), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(460) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(462), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(463) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(466), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(468) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(470), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(471) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(474), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(475) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(477), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(479) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(480), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(482) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(483), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(485) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(991), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(994) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(996), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(997) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(998), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(999) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1002), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1003) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1005), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1006) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(941), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(940) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(943), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(943) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(629), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(637) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(639), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(641) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(643), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(646) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(648), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(650) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(652), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(653) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(656), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(657) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(660), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(661) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(853), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(855) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(859), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(861) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(864), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(866) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(868), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(870) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(872), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(873) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(875), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(877) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(879), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(880) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(882), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(884) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(886), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(887) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(889), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(892) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(946), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(946) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(935), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(934) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(938), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(937) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(304), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(303) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(296), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(295) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(299), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(299) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(293), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(292) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(310), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(309) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(307), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(306) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(247), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(246) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(286), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(286) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(278), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(278) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(283), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(283) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(349), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(349) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(346), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(345) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(290), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(289) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(239), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(239) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(244), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(243) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(343), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(342) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(336), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(335) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(339), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(338) });

            migrationBuilder.InsertData(
                table: "SlideMonHoc",
                columns: new[] { "Id", "DuongDanFile", "GhiChu", "MaMon", "NgayCapNhat", "NgayTao", "SoChuong", "TenSlide", "TrangThai" },
                values: new object[,]
                {
                    { 1, "/uploads/slides/IT2201_Ch1.pptx", null, "IT2201", new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5392), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5397), 1, "Slide Chương 1: Phân tích giải thuật", 1 },
                    { 2, "/uploads/slides/IT2201_Ch2.pptx", null, "IT2201", new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5399), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5401), 2, "Slide Chương 2: Danh sách liên kết", 1 },
                    { 3, "/uploads/slides/IT2201_Ch3.pptx", null, "IT2201", new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5402), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5403), 3, "Slide Chương 3: Ngăn xếp và Hàng đợi", 1 },
                    { 4, "/uploads/slides/IT2305_Ch1.pdf", null, "IT2305", new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5405), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5406), 1, "Slide Chương 1: Giới thiệu ASP.NET Core MVC", 1 },
                    { 5, "/uploads/slides/IT2305_Ch2.pdf", null, "IT2305", new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5407), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5408), 2, "Slide Chương 2: Entity Framework Core", 1 },
                    { 6, "/uploads/slides/IT2305_Ch3.pdf", null, "IT2305", new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5410), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5411), 3, "Slide Chương 3: Authentication & Authorization", 1 },
                    { 7, "/uploads/slides/AI2401_Ch1.pptx", null, "AI2401", new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5412), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5414), 1, "Slide Chương 1: Tổng quan về Machine Learning", 1 },
                    { 8, "/uploads/slides/AI2401_Ch2.pptx", null, "AI2401", new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5415), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5416), 2, "Slide Chương 2: Thuật toán Hồi quy tuyến tính", 1 },
                    { 9, "/uploads/slides/CS2502_Ch1.pdf", null, "CS2502", new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5417), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5419), 1, "Slide Chương 1: Mạng ngang hàng P2P", 1 },
                    { 10, "/uploads/slides/CS2502_Ch2.pdf", null, "CS2502", new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5420), new DateTime(2026, 2, 12, 16, 8, 47, 981, DateTimeKind.Local).AddTicks(5421), 2, "Slide Chương 2: Cơ chế đồng thuận", 1 }
                });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1049), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1048) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1057), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1056) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1059), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1059) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1062), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1061) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1064), new DateTime(2026, 2, 12, 16, 8, 47, 978, DateTimeKind.Local).AddTicks(1063) });

            migrationBuilder.CreateIndex(
                name: "IX_SlideMonHoc_MaMon",
                table: "SlideMonHoc",
                column: "MaMon");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SlideMonHoc");

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9003), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9007) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9008), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9010) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9012), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9013) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9015), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9016) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9017), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9019) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9020), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9022) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9023), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9025) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9026), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9027) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9060), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9062) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9064), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9065) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9067), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9068) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9070), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9071) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9072), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9074) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9075), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9077) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9078), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9080) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9081), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9082) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9084), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9085) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9087), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9088) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9090), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9091) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9092), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9094) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9095), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9097) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9098), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9100) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9101), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9102) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9104), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9105) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9108), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9109) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9111), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9112) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9114), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9115) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9116), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9118) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8872), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8876) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8878), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8879) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8881), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8882) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8884), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8885) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8887), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8888) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8070), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8072) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8076), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8077) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8080), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8081) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8083), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8084) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8086), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8087) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8645), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8648) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8650), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8651) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8653), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8654) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8656), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8657) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8659), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8660) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8454), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8453) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8460), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8459) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8464), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8464) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8693), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8696) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8786), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8788) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8791), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8793) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8795), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8797) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8799), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8801) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8802), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8804) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8806), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8808) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8809), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8811) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8813), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8815) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9295), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9299) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9301), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9302) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9304), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9305) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9306), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9307) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9309), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9310) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9253), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9252) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9256), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9255) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8934), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8940) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8942), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8944) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8947), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8948) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8951), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8952) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8955), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8956) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8959), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8960) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8963), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8964) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9167), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9169) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9172), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9174) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9176), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9178) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9180), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9182) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9185), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9187) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9190), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9191) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9194), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9196) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9198), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9200) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9202), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9203) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9206), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9209) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9259), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9258) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9247), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9246) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9250), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9249) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8570), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8568) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8562), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8561) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8566), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8565) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8558), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8558) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8577), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8576) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8573), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8573) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8515), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8514) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8552), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8551) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8544), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8544) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8548), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8547) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8594), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8594) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8591), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8590) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8555), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8554) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8507), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8507) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8511), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8511) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8587), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8587) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8581), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8580) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8584), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(8583) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9354), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9353) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9358), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9358) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9361), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9360) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9364), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9363) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9366), new DateTime(2026, 2, 12, 15, 57, 35, 38, DateTimeKind.Local).AddTicks(9365) });
        }
    }
}
