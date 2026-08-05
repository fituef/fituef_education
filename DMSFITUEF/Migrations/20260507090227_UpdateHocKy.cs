using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class UpdateHocKy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ThuTu",
                table: "HocKys",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(4241), new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(4240) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(4245), new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(4244) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(4247), new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(4247) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(4250), new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(4249) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7422), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7413) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7439), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7439) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7447), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7445) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(4291), new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(4295) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(4299), new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(4301) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8349), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8354) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8357), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8359) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8361), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8363) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8365), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8367) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8369), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8370) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8373), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8375) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8377), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8379) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8381), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8382) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8421), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8423) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8425), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8427) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8429), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8431) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8432), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8434) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8436), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8438) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8440), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8441) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8443), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8445) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8447), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8448) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8450), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8452) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8454), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8455) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8457), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8459) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8461), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8464) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8465), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8467) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8469), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8471) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8472), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8474) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8476), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8478) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8479), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8481) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8483), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8485) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8486), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8488) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8490), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8492) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8039), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8043) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8046), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8048) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8050), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8051) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8053), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8055) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8057), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8058) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao", "ThuTu" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7509), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7513), 0 });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao", "ThuTu" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7521), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7522), 0 });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao", "ThuTu" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7525), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7527), 0 });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao", "ThuTu" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7530), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7531), 0 });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao", "ThuTu" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7534), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7535), 0 });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7848), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7852) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7854), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7856) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7859), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7860) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7862), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7863) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7866), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7867) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7597), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7596) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7604), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7604) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7610), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7609) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7902), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7905) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7907), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7910) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7912), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7915) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7917), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7920) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7922), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7924) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7926), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7928) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7931), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7933) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7935), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7937) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7939), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7941) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(3980), new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(3966) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(3986), new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(3985) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(3989), new DateTime(2026, 5, 7, 16, 2, 25, 108, DateTimeKind.Local).AddTicks(3989) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8714), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8718) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8720), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8722) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8724), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8725) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8727), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8729) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8731), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8732) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8660), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8659) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8664), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8664) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8110), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8119) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8122), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8126) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8128), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8131) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8134), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8137) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8140), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8143) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8146), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8149) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8152), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8154) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8551), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8555) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8558), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8561) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8565), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8567) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8570), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8573) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8577), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8581) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8584), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8587) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8590), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8593) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8596), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8598) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8601), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8604) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8607), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8610) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8669), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8669) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8651), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8650) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8655), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8655) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7750), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7749) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7740), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7739) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7744), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7743) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7735), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7734) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7759), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7758) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7755), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7754) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7680), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7679) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7725), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7725) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7716), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7715) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7721), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7720) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7783), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7782) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7778), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7777) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7730), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7729) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7669), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7668) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7675), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7674) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7773), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7773) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7764), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7763) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7769), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7768) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7985), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7984) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7989), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7988) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8845), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8850) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8852), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8854) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8856), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8857) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8859), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8861) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8863), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8864) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8873), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8875) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8877), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8878) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8880), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8883) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8885), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8886) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8888), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8890) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8787), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8786) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8793), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8792) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8796), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8796) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8799), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8798) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8802), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(8801) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ThuTu",
                table: "HocKys");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6591), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6590) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6595), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6595) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6598), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6597) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6601), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6600) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3576), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3564) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3594), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3593) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3602), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3601) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6660), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6665) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6669), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6672) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4498), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4502) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4505), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4507) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4509), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4511) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4513), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4515) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4517), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4519) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4522), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4524) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4526), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4528) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4530), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4532) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4579), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4581) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4583), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4585) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4587), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4589) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4591), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4593) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4595), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4597) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4599), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4601) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4603), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4604) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4607), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4609) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4610), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4612) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4614), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4616) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4618), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4620) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4629), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4633) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4635), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4637) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4639), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4641) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4643), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4645) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4647), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4649) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4651), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4652) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4654), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4656) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4658), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4660) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4662), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4664) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4319), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4322) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4325), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4327) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4330), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4331) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4334), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4335) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4338), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4339) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3674), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3678) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3724), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3726) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3729), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3730) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3742), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3743) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3746), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3748) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4096), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4100) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4103), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4104) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4107), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4108) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4111), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4112) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4115), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4116) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3817), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3816) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3824), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3823) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3830), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3830) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4159), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4162) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4165), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4167) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4178), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4182) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4184), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4187) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4189), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4191) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4194), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4196) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4199), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4201) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4203), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4206) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4208), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4210) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6133), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6116) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6152), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6152) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6156), new DateTime(2026, 5, 7, 13, 41, 19, 245, DateTimeKind.Local).AddTicks(6155) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4892), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4897) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4900), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4902) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4904), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4905) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4908), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4909) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4912), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4913) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4836), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4835) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4841), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4841) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4393), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4401) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4406), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4409) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4412), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4415) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4419), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4422) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4425), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4428) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4431), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4434) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4437), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4440) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4720), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4723) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4726), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4729) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4732), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4735) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4738), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4741) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4744), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4748) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4751), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4753) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4756), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4759) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4762), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4765) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4768), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4770) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4773), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4776) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4846), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4846) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4826), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4825) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4831), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4830) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3998), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3998) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3984), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3983) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3989), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3988) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3978), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3977) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4008), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4008) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4003), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4003) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3912), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3911) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3968), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3967) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3957), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3956) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3963), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3962) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4033), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4033) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4028), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4028) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3973), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3972) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3900), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3899) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3907), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(3906) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4023), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4022) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4013), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4012) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4018), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4017) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4261), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4261) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4266), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4265) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5047), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5052) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5054), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5057) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5059), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5060) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5062), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5064) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5066), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5068) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5070), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5072) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5074), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5076) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5078), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5080) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5082), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5084) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5086), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(5088) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4978), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4978) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4985), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4984) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4988), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4988) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4991), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4991) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4994), new DateTime(2026, 5, 7, 13, 41, 19, 248, DateTimeKind.Local).AddTicks(4993) });
        }
    }
}
