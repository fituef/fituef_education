using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updateMonHoc2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MonHocTQ",
                table: "MonHocs",
                type: "nvarchar(max)",
                nullable: true);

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
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6283), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6288) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT002",
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6291), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6293) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT003",
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6303), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6304) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT004",
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6307), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6309) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT005",
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6311), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6313) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT006",
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6315), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6317) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT007",
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6319), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6321) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT008",
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6508), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6510) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT009",
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6512), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6514) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT010",
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6516), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6518) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT011",
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6520), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6522) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT012",
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6524), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6526) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT013",
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6528), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6529) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT014",
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6531), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6533) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT015",
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6535), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6537) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT016",
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6539), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6541) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT017",
                columns: new[] { "MonHocTQ", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6543), new DateTime(2026, 2, 12, 14, 0, 4, 922, DateTimeKind.Local).AddTicks(6544) });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MonHocTQ",
                table: "MonHocs");

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9904), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9908) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9910), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9912) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9914), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9916) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9918), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9919) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9921), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9923) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9924), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9926) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9927), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9929) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9932), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9933) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9977), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9979) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9981), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9983) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9985), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9986) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9988), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9990) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9991), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9993) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9995), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9996) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9997), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9999) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(2) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(3), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(4) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(6), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(7) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(8), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(9) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(11), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(12) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(14), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(16) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(17), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(19) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(20), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(22) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(23), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(25) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(26), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(27) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(32), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(33) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(34), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(36) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(38), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(39) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9326), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9329) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9332), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9334) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9335), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9336) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9338), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9339) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9341), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9342) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8280), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8284) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8288), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8290) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8292), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8294) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8296), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8297) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8299), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8300) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9147), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9151) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9154), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9156) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9158), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9159) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9161), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9163) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9166), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9167) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8902), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8900) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8909), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8908) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8913), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8913) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9204), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9207) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9209), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9211) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9228), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9229) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9231), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9233) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9236), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9238) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9240), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9242) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9244), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9246) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9247), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9249) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9252), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9254) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9814), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9822) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9825), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9828) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9830), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9832) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9834), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9838) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9840), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9842) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9844), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9846) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9848), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9850) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(105), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(107) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(123), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(125) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(127), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(129) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(131), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(133) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(135), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(137) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(139), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(140) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(142), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(143) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(145), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(147) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(149), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(151) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(153), new DateTime(2026, 2, 9, 16, 40, 22, 449, DateTimeKind.Local).AddTicks(154) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9049), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9048) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9041), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9040) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9045), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9044) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9036), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9036) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9058), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9057) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9053), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9052) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8977), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8977) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9028), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9027) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9020), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9020) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9024), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9024) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9080), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9079) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9076), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9075) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9032), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9031) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8969), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8968) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8974), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(8973) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9071), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9070) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9062), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9061) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9067), new DateTime(2026, 2, 9, 16, 40, 22, 448, DateTimeKind.Local).AddTicks(9066) });
        }
    }
}
