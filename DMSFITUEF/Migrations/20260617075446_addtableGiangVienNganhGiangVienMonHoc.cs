using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class addtableGiangVienNganhGiangVienMonHoc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GiangVienMonHocs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaGV = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    MaNganh = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaMon = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiangVienMonHocs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GiangVienMonHocs_GiangViens_MaGV",
                        column: x => x.MaGV,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GiangVienMonHocs_MonHocs_MaMon",
                        column: x => x.MaMon,
                        principalTable: "MonHocs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GiangVienMonHocs_Nganhs_MaNganh",
                        column: x => x.MaNganh,
                        principalTable: "Nganhs",
                        principalColumn: "MaNganh",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GiangVienNganhs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaGV = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    MaNganh = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiangVienNganhs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GiangVienNganhs_GiangViens_MaGV",
                        column: x => x.MaGV,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GiangVienNganhs_Nganhs_MaNganh",
                        column: x => x.MaNganh,
                        principalTable: "Nganhs",
                        principalColumn: "MaNganh",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6460), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6459) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6463), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6463) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6465), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6465) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6467), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6467) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6781), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6760) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6796), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6796) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6802), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6801) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6538), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6542) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6546), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6547) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7771), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7775) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7777), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7779) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7781), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7782) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7784), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7785) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7787), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7788) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7791), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7793) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7795), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7797) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7798), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7800) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7829), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7831) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7832), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7834) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7835), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7837) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7838), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7839) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7841), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7842) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7844), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7845) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7847), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7848) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7849), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7851) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7852), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7855) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7856), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7858) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7859), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7861) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7862), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7864) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7865), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7867) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7868), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7869) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7871), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7872) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7874), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7875) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7876), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7878) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7879), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7881) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7882), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7884) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7885), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7887) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7558), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7561) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7563), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7564) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7567), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7568) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7570), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7572) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7573), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7574) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6953), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6958) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6984), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6986) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6988), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6989) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6992), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6993) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6995), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(6996) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7380), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7383) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7385), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7386) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7388), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7389) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7391), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7392) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7394), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7395) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7073), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7072) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7078), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7078) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7083), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7083) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7425), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7427) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7429), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7431) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7433), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7435) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7436), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7438) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7440), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7442) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7443), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7445) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7447), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7449) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7450), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7452) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7454), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7456) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6082), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6066) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6086), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6086) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6089), new DateTime(2026, 6, 17, 14, 54, 35, 273, DateTimeKind.Local).AddTicks(6088) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8098), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8103) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8105), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8107) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8108), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8109) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8111), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8112) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8114), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8115) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8055), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8054) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8059), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8059) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7630), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7637) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7640), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7647) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7650), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7652) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7703), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7706) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7708), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7710) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7712), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7717) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7719), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7722) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7923), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7926) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7929), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7931) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7933), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7936) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7938), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7941) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7943), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7945) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7947), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7949) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7951), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7953) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7955), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7958) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8005), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8007) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8009), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8012) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8063), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8062) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8047), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8047) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8051), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8051) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7309), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7308) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7237), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7237) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7242), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7241) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7234), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7233) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7317), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7316) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7313), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7312) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7190), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7189) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7226), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7226) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7218), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7218) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7222), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7222) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7335), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7335) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7332), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7331) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7230), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7229) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7182), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7181) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7186), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7186) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7328), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7327) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7320), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7320) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7324), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7324) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7498), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7497) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7501), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(7501) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8212), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8216) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8218), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8220) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8221), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8222) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8224), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8225) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8227), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8229) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8230), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8232) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8233), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8234) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8236), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8237) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8238), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8240) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8241), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8242) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8159), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8159) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8163), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8163) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8166), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8165) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8168), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8167) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8170), new DateTime(2026, 6, 17, 14, 54, 35, 276, DateTimeKind.Local).AddTicks(8170) });

            migrationBuilder.CreateIndex(
                name: "IX_GiangVienMonHocs_MaGV",
                table: "GiangVienMonHocs",
                column: "MaGV");

            migrationBuilder.CreateIndex(
                name: "IX_GiangVienMonHocs_MaMon",
                table: "GiangVienMonHocs",
                column: "MaMon");

            migrationBuilder.CreateIndex(
                name: "IX_GiangVienMonHocs_MaNganh",
                table: "GiangVienMonHocs",
                column: "MaNganh");

            migrationBuilder.CreateIndex(
                name: "IX_GiangVienNganhs_MaGV",
                table: "GiangVienNganhs",
                column: "MaGV");

            migrationBuilder.CreateIndex(
                name: "IX_GiangVienNganhs_MaNganh",
                table: "GiangVienNganhs",
                column: "MaNganh");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GiangVienMonHocs");

            migrationBuilder.DropTable(
                name: "GiangVienNganhs");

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
        }
    }
}
