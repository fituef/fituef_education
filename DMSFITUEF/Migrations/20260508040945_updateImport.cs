using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updateImport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "TietBD",
                table: "LichHocPhan",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "SoTiet",
                table: "LichHocPhan",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(4839), new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(4837) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(4842), new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(4842) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(4844), new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(4844) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(4846), new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(4845) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(648), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(636) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(661), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(661) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(666), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(665) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(6086), new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(6089) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(6093), new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(6095) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1268), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1271) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1272), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1274) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1275), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1276) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1277), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1278) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1280), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1281) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1283), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1284) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1286), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1287) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1288), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1289) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1315), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1316) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1317), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1319) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1320), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1321) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1323), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1324) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1325), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1326) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1328), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1329) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1330), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1331) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1332), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1333) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1335), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1336) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1337), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1338) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1352), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1354) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1356), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1357) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1359), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1360) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1361), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1362) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1363), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1365) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1366), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1367) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1368), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1369) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1370), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1372) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1373), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1374) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1375), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1376) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1145), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1148) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1150), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1151) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1152), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1154) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1155), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1156) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1157), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1158) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(711), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(714) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(744), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(746) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(755), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(756) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(758), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(759) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(762), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(764) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1001), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1003) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1005), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1006) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1008), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1009) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1011), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1011) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1013), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1014) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(810), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(809) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(814), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(814) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(818), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(818) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1045), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1047) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1055), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1057) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1058), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1060) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1062), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1063) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1065), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1066) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1068), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1069) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1071), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1072) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1074), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1075) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1077), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1078) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(4407), new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(4388) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(4412), new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(4412) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(4415), new DateTime(2026, 5, 8, 11, 9, 43, 300, DateTimeKind.Local).AddTicks(4414) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1548), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1551) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1552), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1553) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1555), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1556) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1557), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1558) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1559), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1560) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1512), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1511) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1515), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1514) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1197), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1206) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1208), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1211) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1213), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1215) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1217), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1219) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1221), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1222) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1224), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1226) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1228), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1230) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1439), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1441) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1443), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1445) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1447), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1449) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1451), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1453) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1455), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1458) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1460), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1462) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1464), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1465) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1467), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1469) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1471), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1473) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1475), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1477) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1518), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1517) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1505), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1505) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1508), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1508) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(927), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(926) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(919), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(919) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(923), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(922) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(916), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(916) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(933), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(933) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(930), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(930) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(876), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(875) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(909), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(909) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(903), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(902) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(906), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(906) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(950), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(949) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(946), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(946) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(913), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(912) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(869), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(868) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(872), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(872) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(943), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(942) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(937), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(936) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(940), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(939) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1109), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1109) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1112), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1112) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1642), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1646) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1647), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1648) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1649), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1651) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1652), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1653) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1654), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1655) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1656), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1658) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1659), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1660) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1661), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1663) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1664), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1665) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1666), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1668) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1600), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1599) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1604), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1603) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1606), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1605) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1607), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1607) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1609), new DateTime(2026, 5, 8, 11, 9, 43, 304, DateTimeKind.Local).AddTicks(1609) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TietBD",
                table: "LichHocPhan",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SoTiet",
                table: "LichHocPhan",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3816), new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3814) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3820), new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3820) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3823), new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3822) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3825), new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3824) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8668), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8651) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8689), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8689) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8696), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8695) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3873), new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3878) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3884), new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3886) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9400), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9404) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9406), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9408) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9410), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9411) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9413), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9414) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9416), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9418) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9419), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9421) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9422), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9424) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9427), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9428) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9460), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9461) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9463), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9465) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9466), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9468) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9469), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9471) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9472), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9474) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9475), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9477) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9478), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9480) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9481), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9483) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9485), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9486) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9488), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9489) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9491), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9492) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9494), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9495) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9497), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9498) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9500), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9503) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9504), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9505) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9507), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9508) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9510), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9511) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9513), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9514) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9516), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9517) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9519), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9520) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9243), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9246) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9248), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9249) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9251), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9253) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9254), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9256) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9258), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9259) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8757), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8760) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8790), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8792) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8794), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8795) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8798), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8799) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8801), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8802) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9075), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9079) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9081), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9083) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9085), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9087) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9089), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9090) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9092), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9093) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8860), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8859) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8866), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8865) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8871), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8870) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9125), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9127) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9129), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9131) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9133), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9135) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9136), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9139) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9141), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9143) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9145), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9147) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9149), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9150) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9152), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9154) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9156), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9158) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3390), new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3366) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3395), new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3395) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3398), new DateTime(2026, 5, 8, 10, 12, 16, 439, DateTimeKind.Local).AddTicks(3398) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9704), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9706) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9709), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9710) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9712), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9713) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9715), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9716) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9718), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9719) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9660), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9659) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9663), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9663) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9303), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9310) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9313), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9316) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9319), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9321) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9324), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9326) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9329), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9331) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9341), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9344) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9347), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9349) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9561), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9564) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9567), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9569) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9572), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9574) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9577), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9579) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9581), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9584) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9586), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9589) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9591), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9594) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9596), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9598) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9601), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9603) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9605), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9608) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9667), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9667) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9652), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9652) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9656), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9656) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8986), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8985) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8978), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8977) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8982), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8981) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8974), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8973) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8998), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8997) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8994), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8989) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8927), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8926) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8965), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8965) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8957), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8956) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8961), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8961) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9024), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9024) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9020), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9020) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8970), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8969) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8918), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8917) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8923), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(8922) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9017), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9016) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9009), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9008) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9013), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9012) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9196), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9196) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9200), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9200) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9818), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9822) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9825), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9827) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9828), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9830) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9831), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9833) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9834), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9836) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9837), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9839) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9840), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9842) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9843), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9845) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9846), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9848) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9849), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9852) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9765), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9764) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9771), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9770) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9774), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9773) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9776), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9775) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9778), new DateTime(2026, 5, 8, 10, 12, 16, 441, DateTimeKind.Local).AddTicks(9778) });
        }
    }
}
