using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updateGiangVienNganh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NganhId",
                table: "GiangViens",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7816), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7815) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7819), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7819) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7822), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7821) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7823), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7823) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7900), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7900) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7914), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7914) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7919), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7919) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NganhId", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7859), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7863) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NganhId", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7866), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7868) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8552), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8557) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8558), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8560) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8562), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8563) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8565), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8566) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8568), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8569) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8570), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8572) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8573), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8575) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8576), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8578) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8605), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8607) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8609), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8610) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8612), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8613) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8615), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8616) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8617), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8619) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8620), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8622) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8623), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8624) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8626), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8627) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8629), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8630) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8632), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8633) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8634), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8636) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8637), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8639) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8640), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8642) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8643), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8644) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8646), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8647) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8649), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8650) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8651), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8655) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8656), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8658) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8659), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8661) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8662), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8664) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8425), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8428) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8430), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8432) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8434), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8435) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8445), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8446) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8447), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8449) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7947), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7952) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7997), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7998) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8000), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8001) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8003), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8004) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8006), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8007) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8280), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8283) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8285), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8287) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8288), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8289) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8291), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8292) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8294), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8295) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8089), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8089) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8095), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8094) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8101), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8099) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8322), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8324) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8326), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8328) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8329), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8331) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8333), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8335) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8336), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8338) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8339), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8341) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8343), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8346) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8347), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8349) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8351), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8352) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7451), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7405) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7456), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7456) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7459), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(7459) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8833), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8836) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8837), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8839) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8840), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8842) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8843), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8844) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8846), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8847) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8794), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8793) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8797), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8797) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8483), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8491) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8494), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8497) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8499), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8502) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8504), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8506) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8509), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8512) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8514), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8516) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8518), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8520) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8704), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8707) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8709), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8711) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8722), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8724) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8726), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8728) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8730), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8732) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8735), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8737) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8739), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8741) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8743), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8746) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8749), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8751) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8753), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8755) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8801), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8800) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8787), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8786) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8790), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8790) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8209), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8209) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8203), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8202) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8206), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8205) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8199), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8198) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8216), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8216) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8213), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8212) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8147), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8146) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8192), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8191) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8184), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8184) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8188), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8188) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8235), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8234) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8231), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8231) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8195), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8195) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8138), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8138) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8142), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8142) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8228), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8227) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8220), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8219) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8223), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8223) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8383), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8383) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8387), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8386) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8922), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8926) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8928), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8930) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8931), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8933) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8934), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8935) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8937), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8938) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8940), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8941) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8942), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8943) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8945), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8946) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8947), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8949) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8950), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8951) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8880), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8879) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8884), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8884) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8886), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8886) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8888), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8888) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8890), new DateTime(2026, 3, 18, 17, 3, 11, 75, DateTimeKind.Local).AddTicks(8890) });

            migrationBuilder.CreateIndex(
                name: "IX_GiangViens_NganhId",
                table: "GiangViens",
                column: "NganhId");

            migrationBuilder.AddForeignKey(
                name: "FK_GiangViens_Nganhs_NganhId",
                table: "GiangViens",
                column: "NganhId",
                principalTable: "Nganhs",
                principalColumn: "MaNganh");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GiangViens_Nganhs_NganhId",
                table: "GiangViens");

            migrationBuilder.DropIndex(
                name: "IX_GiangViens_NganhId",
                table: "GiangViens");

            migrationBuilder.DropColumn(
                name: "NganhId",
                table: "GiangViens");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7931), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7931) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7934), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7933) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7936), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7936) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7938), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7938) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8009), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8008) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8022), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8021) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8026), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8026) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7969), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7975) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7978), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7980) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8521), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8525) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8526), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8528) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8529), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8530) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8532), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8533) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8536), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8537) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8538), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8540) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8541), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8542) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8544), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8545) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8570), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8571) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8573), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8574) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8576), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8577) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8578), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8580) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8581), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8582) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8584), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8585) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8586), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8587) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8589), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8590) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8591), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8593) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8594), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8595) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8596), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8599) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8600), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8601) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8603), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8604) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8605), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8607) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8608), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8609) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8610), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8612) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8613), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8614) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8616), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8617) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8618), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8620) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8621), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8622) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8401), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8404) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8406), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8407) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8409), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8410) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8412), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8413) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8415), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8417) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8053), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8055) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8057), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8058) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8060), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8061) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8062), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8063) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8065), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8066) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8265), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8268) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8270), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8271) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8273), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8274) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8275), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8276) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8278), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8279) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8102), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8102) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8107), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8107) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8112), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8111) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8303), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8305) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8308), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8309) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8311), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8312) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8314), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8315) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8317), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8318) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8320), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8322) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8323), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8325) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8327), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8328) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8330), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8331) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7596), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7581) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7601), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7601) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7604), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7603) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8779), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8781) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8783), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8785) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8786), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8787) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8789), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8790) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8792), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8793) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8743), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8742) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8746), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8746) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8448), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8455) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8458), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8460) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8463), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8465) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8467), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8469) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8471), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8473) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8475), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8477) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8487), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8489) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8656), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8658) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8660), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8662) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8664), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8666) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8669), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8672) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8674), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8676) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8678), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8680) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8682), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8684) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8686), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8688) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8690), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8692) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8694), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8696) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8749), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8749) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8736), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8735) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8739), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8739) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8197), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8196) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8190), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8190) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8193), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8193) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8186), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8185) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8203), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8203) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8200), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8199) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8151), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8151) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8179), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8179) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8173), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8172) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8176), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8175) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8227), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8227) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8224), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8224) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8183), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8182) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8144), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8143) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8148), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8147) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8221), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8221) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8206), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8206) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8218), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8217) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8365), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8364) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8368), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8368) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8862), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8869) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8871), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8872) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8874), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8875) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8876), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8877) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8879), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8880) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8881), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8882) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8883), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8886) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8887), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8888) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8889), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8891) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8892), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8893) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8823), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8823) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8827), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8827) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8830), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8829) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8832), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8832) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8834), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8834) });
        }
    }
}
