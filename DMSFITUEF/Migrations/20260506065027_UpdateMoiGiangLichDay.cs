using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMoiGiangLichDay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DangKyLichDays_MaGV",
                table: "DangKyLichDays");

            migrationBuilder.DropColumn(
                name: "CaDay",
                table: "DangKyLichDays");

            migrationBuilder.RenameColumn(
                name: "CapThu",
                table: "DangKyLichDays",
                newName: "GhiChu");

            migrationBuilder.AddColumn<int>(
                name: "HocKyId",
                table: "LopHocPhan",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaHocKy",
                table: "DangKyMonDays",
                type: "int",
                nullable: false,
                defaultValue:1);

            migrationBuilder.AddColumn<int>(
                name: "CaHocId",
                table: "DangKyLichDays",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CapThuId",
                table: "DangKyLichDays",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MaHocKy",
                table: "DangKyLichDays",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CaHocs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoCa = table.Column<int>(type: "int", nullable: false),
                    GioBatDau = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GioKetThuc = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaHocs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CapThus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaCapThu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TenCapThu = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CapThus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LichLopHocPhans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LopHocPhanId = table.Column<int>(type: "int", nullable: false),
                    CapThuId = table.Column<int>(type: "int", nullable: false),
                    CaHocId = table.Column<int>(type: "int", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichLopHocPhans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichLopHocPhans_CaHocs_CaHocId",
                        column: x => x.CaHocId,
                        principalTable: "CaHocs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LichLopHocPhans_CapThus_CapThuId",
                        column: x => x.CapThuId,
                        principalTable: "CapThus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LichLopHocPhans_LopHocPhan_LopHocPhanId",
                        column: x => x.LopHocPhanId,
                        principalTable: "LopHocPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "CaHocs",
                columns: new[] { "Id", "GioBatDau", "GioKetThuc", "SoCa" },
                values: new object[,]
                {
                    { 1, "07:00", "09:15", 1 },
                    { 2, "09:25", "11:40", 2 },
                    { 3, "13:00", "15:15", 3 },
                    { 4, "15:25", "17:40", 4 }
                });

            migrationBuilder.InsertData(
                table: "CapThus",
                columns: new[] { "Id", "MaCapThu", "TenCapThu" },
                values: new object[,]
                {
                    { 1, "T2_T5", "Thứ 2-5" },
                    { 2, "T3_T6", "Thứ 3-6" },
                    { 3, "T4_T7", "Thứ 4-7" },
                    { 4, "T2_T4_T6", "Thứ 2-4-6" },
                    { 5, "T3_T5_T7", "Thứ 3-5-7" }
                });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(658), new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(655) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(663), new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(662) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(666), new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(665) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(669), new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(668) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8231), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8200) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8267), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8266) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8280), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8279) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(769), new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(775) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(781), new DateTime(2026, 5, 6, 13, 50, 15, 349, DateTimeKind.Local).AddTicks(786) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9668), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9671) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9674), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9677) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9680), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9682) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9685), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9687) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9689), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9692) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9694), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9696) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9699), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9701) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9719), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9722) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9778), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9781) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9784), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9787) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9790), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9792) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9795), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9797) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9799), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9804) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9807), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9809) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9811), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9813) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9816), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9818) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9822), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9825) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9827), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9829) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9831), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9833) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9835), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9837) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9840), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9842) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9844), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9847) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9849), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9851) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9853), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9855) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9858), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9860) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9862), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9864) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9867), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9869) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9871), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9876) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9387), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9393) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9397), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9399) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9402), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9404) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9407), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9409) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9412), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9414) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8472), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8478) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8532), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8535) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8539), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8541) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8545), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8546) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8550), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8552) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9071), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9081) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9085), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9088) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9091), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9093) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9098), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9100) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9103), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9105) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8678), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8677) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8695), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8693) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8704), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8703) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9162), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9166) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9170), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9173) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9175), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9178) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9181), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9184) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9187), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9190) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9192), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9195) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9198), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9200) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9203), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9206) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9209), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9212) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 348, DateTimeKind.Local).AddTicks(9461), new DateTime(2026, 5, 6, 13, 50, 15, 348, DateTimeKind.Local).AddTicks(9433) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 348, DateTimeKind.Local).AddTicks(9468), new DateTime(2026, 5, 6, 13, 50, 15, 348, DateTimeKind.Local).AddTicks(9467) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 348, DateTimeKind.Local).AddTicks(9472), new DateTime(2026, 5, 6, 13, 50, 15, 348, DateTimeKind.Local).AddTicks(9471) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(214), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(219) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(224), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(225) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(228), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(229) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(232), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(234) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(236), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(238) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(125), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(124) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(132), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(131) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9510), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9526) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9531), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9535) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9539), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9542) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9546), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9549) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9553), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9556) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9561), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9564) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9570), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9573) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9960), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9964) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9969), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9972) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9976), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9979) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9984), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9987) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9991), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9995) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9999), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(2) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(6), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(10) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(14), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(17) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(22), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(26) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(30), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(33) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(139), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(137) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(97), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(95) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(104), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(103) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8920), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8918) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8907), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8906) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8913), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8912) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8901), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8900) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8931), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8930) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8925), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8924) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8821), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8820) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8887), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8886) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8873), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8871) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8880), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8879) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8962), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8961) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8956), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8955) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8894), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8892) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8802), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8801) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8809), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8808) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8950), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8949) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8938), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8937) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8944), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(8943) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9299), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9298) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9309), new DateTime(2026, 5, 6, 13, 50, 15, 360, DateTimeKind.Local).AddTicks(9308) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(423), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(432) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(435), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(437) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(440), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(442) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(444), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(446) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(449), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(452) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(454), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(456) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(459), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(461) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(464), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(467) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(469), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(472) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(474), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(476) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(319), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(318) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(328), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(327) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(332), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(331) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(335), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(334) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(338), new DateTime(2026, 5, 6, 13, 50, 15, 361, DateTimeKind.Local).AddTicks(337) });

            migrationBuilder.CreateIndex(
                name: "IX_LopHocPhan_HocKyId",
                table: "LopHocPhan",
                column: "HocKyId");

            migrationBuilder.CreateIndex(
                name: "IX_LopHocPhan_MaMH",
                table: "LopHocPhan",
                column: "MaMH",
                filter: "[MaMH] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyMonDays_MaGV_MaMon_MaHocKy",
                table: "DangKyMonDays",
                columns: new[] { "MaGV", "MaMon", "MaHocKy" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DangKyMonDays_MaHocKy",
                table: "DangKyMonDays",
                column: "MaHocKy");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyLichDays_CaHocId",
                table: "DangKyLichDays",
                column: "CaHocId");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyLichDays_CapThuId",
                table: "DangKyLichDays",
                column: "CapThuId");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyLichDays_MaGV_MaHocKy_CapThuId_CaHocId",
                table: "DangKyLichDays",
                columns: new[] { "MaGV", "MaHocKy", "CapThuId", "CaHocId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DangKyLichDays_MaHocKy",
                table: "DangKyLichDays",
                column: "MaHocKy");

            migrationBuilder.CreateIndex(
                name: "IX_LichLopHocPhans_CaHocId",
                table: "LichLopHocPhans",
                column: "CaHocId");

            migrationBuilder.CreateIndex(
                name: "IX_LichLopHocPhans_CapThuId",
                table: "LichLopHocPhans",
                column: "CapThuId");

            migrationBuilder.CreateIndex(
                name: "IX_LichLopHocPhans_LopHocPhanId_CapThuId_CaHocId",
                table: "LichLopHocPhans",
                columns: new[] { "LopHocPhanId", "CapThuId", "CaHocId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DangKyLichDays_CaHocs_CaHocId",
                table: "DangKyLichDays",
                column: "CaHocId",
                principalTable: "CaHocs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DangKyLichDays_CapThus_CapThuId",
                table: "DangKyLichDays",
                column: "CapThuId",
                principalTable: "CapThus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DangKyLichDays_HocKys_MaHocKy",
                table: "DangKyLichDays",
                column: "MaHocKy",
                principalTable: "HocKys",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DangKyMonDays_HocKys_MaHocKy",
                table: "DangKyMonDays",
                column: "MaHocKy",
                principalTable: "HocKys",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LopHocPhan_HocKys_HocKyId",
                table: "LopHocPhan",
                column: "HocKyId",
                principalTable: "HocKys",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DangKyLichDays_CaHocs_CaHocId",
                table: "DangKyLichDays");

            migrationBuilder.DropForeignKey(
                name: "FK_DangKyLichDays_CapThus_CapThuId",
                table: "DangKyLichDays");

            migrationBuilder.DropForeignKey(
                name: "FK_DangKyLichDays_HocKys_MaHocKy",
                table: "DangKyLichDays");

            migrationBuilder.DropForeignKey(
                name: "FK_DangKyMonDays_HocKys_MaHocKy",
                table: "DangKyMonDays");

            migrationBuilder.DropForeignKey(
                name: "FK_LopHocPhan_HocKys_HocKyId",
                table: "LopHocPhan");

            migrationBuilder.DropTable(
                name: "LichLopHocPhans");

            migrationBuilder.DropTable(
                name: "CaHocs");

            migrationBuilder.DropTable(
                name: "CapThus");

            migrationBuilder.DropIndex(
                name: "IX_LopHocPhan_HocKyId",
                table: "LopHocPhan");

            migrationBuilder.DropIndex(
                name: "IX_LopHocPhan_MaMH",
                table: "LopHocPhan");

            migrationBuilder.DropIndex(
                name: "IX_DangKyMonDays_MaGV_MaMon_MaHocKy",
                table: "DangKyMonDays");

            migrationBuilder.DropIndex(
                name: "IX_DangKyMonDays_MaHocKy",
                table: "DangKyMonDays");

            migrationBuilder.DropIndex(
                name: "IX_DangKyLichDays_CaHocId",
                table: "DangKyLichDays");

            migrationBuilder.DropIndex(
                name: "IX_DangKyLichDays_CapThuId",
                table: "DangKyLichDays");

            migrationBuilder.DropIndex(
                name: "IX_DangKyLichDays_MaGV_MaHocKy_CapThuId_CaHocId",
                table: "DangKyLichDays");

            migrationBuilder.DropIndex(
                name: "IX_DangKyLichDays_MaHocKy",
                table: "DangKyLichDays");

            migrationBuilder.DropColumn(
                name: "HocKyId",
                table: "LopHocPhan");

            migrationBuilder.DropColumn(
                name: "MaHocKy",
                table: "DangKyMonDays");

            migrationBuilder.DropColumn(
                name: "CaHocId",
                table: "DangKyLichDays");

            migrationBuilder.DropColumn(
                name: "CapThuId",
                table: "DangKyLichDays");

            migrationBuilder.DropColumn(
                name: "MaHocKy",
                table: "DangKyLichDays");

            migrationBuilder.RenameColumn(
                name: "GhiChu",
                table: "DangKyLichDays",
                newName: "CapThu");

            migrationBuilder.AddColumn<string>(
                name: "CaDay",
                table: "DangKyLichDays",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3942), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3941) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3945), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3944) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3947), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3946) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3948), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3948) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3624), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3612) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3638), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3638) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3642), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3642) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3978), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3981) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3984), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3986) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4199), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4203) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4205), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4206) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4208), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4209) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4210), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4212) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4213), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4214) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4215), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4217) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4218), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4219) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4220), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4222) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4246), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4248) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4250), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4251) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4252), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4254) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4255), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4256) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4257), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4259) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4260), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4261) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4262), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4264) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4265), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4266) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4267), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4268) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4270), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4271) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4272), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4273) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4275), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4276) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4277), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4278) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4279), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4281) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4282), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4283) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4284), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4286) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4288), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4289) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4290), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4291) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4292), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4294) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4295), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4296) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4079), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4082) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4083), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4085) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4086), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4087) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4089), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4090) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4091), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4092) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3685), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3687) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3713), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3714) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3716), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3717) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3718), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3719) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3721), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3721) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3945), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3948) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3950), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3951) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3953), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3954) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3955), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3956) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3958), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3960) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3764), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3763) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3769), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3768) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3774), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3773) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3983), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3985) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3987), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3989) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3990), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3992) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3993), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3995) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3996), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3998) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4000), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4002) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4004), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4005) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4007), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4008) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4010), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4011) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3628), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3613) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3632), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3632) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3635), new DateTime(2026, 5, 6, 10, 54, 7, 80, DateTimeKind.Local).AddTicks(3634) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4448), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4451) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4452), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4453) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4455), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4456) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4458), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4458) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4460), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4461) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4411), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4411) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4414), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4414) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4126), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4133) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4135), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4137) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4140), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4142) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4143), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4146) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4149), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4150) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4153), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4155) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4157), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4158) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4333), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4336) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4338), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4340) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4342), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4344) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4345), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4347) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4349), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4351) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4353), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4355) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4357), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4359) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4360), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4363) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4365), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4367) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4369), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4371) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4417), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4416) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4398), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4398) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4408), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4408) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3872), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3872) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3866), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3865) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3869), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3868) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3863), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3862) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3879), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3878) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3876), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3875) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3826), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3825) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3856), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3856) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3848), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3847) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3852), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3851) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3904), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3904) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3893), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3892) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3859), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3859) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3818), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3817) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3822), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3821) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3889), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3889) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3882), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3881) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3886), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(3886) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4044), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4043) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4047), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4047) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4545), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4549) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4551), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4552) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4554), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4555) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4556), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4557) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4559), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4560) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4561), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4562) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4563), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4564) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4566), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4567) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4568), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4569) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4570), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4572) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4503), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4502) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4508), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4508) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4510), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4510) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4512), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4512) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4514), new DateTime(2026, 5, 6, 10, 54, 7, 81, DateTimeKind.Local).AddTicks(4513) });

            migrationBuilder.CreateIndex(
                name: "IX_DangKyLichDays_MaGV",
                table: "DangKyLichDays",
                column: "MaGV");
        }
    }
}
