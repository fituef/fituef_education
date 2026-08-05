using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updatHK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HienTai",
                table: "HocKys",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HoanThanh",
                table: "HocKys",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8272), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8271) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8281), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8280) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8286), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8283) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8288), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8288) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5209), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5188) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5231), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5230) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5238), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5237) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8370), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8377) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8383), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(8385) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6400), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6404) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6406), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6408) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6410), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6411) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6413), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6414) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6416), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6417) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6419), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6420) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6422), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6423) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6425), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6426) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6457), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6459) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6461), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6462) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6464), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6465) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6467), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6468) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6469), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6471) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6472), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6474) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6475), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6476) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6478), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6481) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6482), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6483) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6485), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6486) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6488), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6489) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6491), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6492) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6494), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6495) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6497), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6498) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6500), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6501) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6502), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6504) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6505), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6507) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6508), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6509) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6511), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6512) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6514), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6515) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6213), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6216) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6219), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6221) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6223), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6224) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6226), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6226) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6228), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6230) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "HienTai", "HoanThanh", "NgayCapNhat", "NgayTao" },
                values: new object[] { false, false, new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5345), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5348) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "HienTai", "HoanThanh", "NgayCapNhat", "NgayTao" },
                values: new object[] { false, false, new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5394), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5395) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "HienTai", "HoanThanh", "NgayCapNhat", "NgayTao" },
                values: new object[] { false, false, new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5399), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5400) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "HienTai", "HoanThanh", "NgayCapNhat", "NgayTao" },
                values: new object[] { false, false, new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5403), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5404) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "HienTai", "HoanThanh", "NgayCapNhat", "NgayTao" },
                values: new object[] { false, false, new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5408), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5409) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5916), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5920) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5923), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5925) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5928), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5930) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5932), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5933) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5937), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5939) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5489), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5488) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5629), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5628) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5634), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5634) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5985), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5988) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5991), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5993) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5995), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5997) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6000), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6002) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6005), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6007) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6010), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6012) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6014), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6017) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6019), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6021) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6104), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6107) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(7711), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(7689) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(7719), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(7716) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(7723), new DateTime(2026, 6, 19, 12, 58, 36, 426, DateTimeKind.Local).AddTicks(7722) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6731), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6732) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6735), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6736) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6738), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6739) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6740), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6741) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6743), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6744) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6683), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6682) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6687), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6686) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6303), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6312) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6315), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6317) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6320), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6322) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6324), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6327) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6329), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6331) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6333), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6336) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6338), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6340) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6602), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6605) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6608), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6611) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6613), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6615) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6618), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6620) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6622), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6624) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6627), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6629) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6631), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6633) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6635), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6637) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6639), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6641) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6643), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6646) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6690), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6690) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6676), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6675) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6680), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6679) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5809), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5808) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5799), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5798) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5803), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5803) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5792), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5792) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5819), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5818) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5813), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5813) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5728), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5727) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5782), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5781) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5770), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5769) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5776), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5775) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5845), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5845) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5839), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5839) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5788), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5787) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5717), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5716) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5723), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5722) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5834), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5833) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5823), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5823) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5829), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(5829) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6163), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6163) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6167), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6167) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6884), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6888) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6890), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6891) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6893), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6894) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6896), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6898) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6899), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6901) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6902), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6903) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6905), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6906) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6908), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6909) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6910), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6911) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6913), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6914) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6788), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6788) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6792), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6792) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6795), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6794) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6797), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6796) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6799), new DateTime(2026, 6, 19, 12, 58, 36, 432, DateTimeKind.Local).AddTicks(6798) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HienTai",
                table: "HocKys");

            migrationBuilder.DropColumn(
                name: "HoanThanh",
                table: "HocKys");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9804), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9803) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9807), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9806) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9809), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9808) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9811), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9810) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3550), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3541) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3564), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3563) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3568), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3568) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9849), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9853) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9856), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9857) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4233), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4237) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4238), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4240) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4241), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4242) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4244), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4245) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4246), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4248) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4249), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4251) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4252), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4253) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4254), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4256) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4283), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4284) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4286), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4288) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4289), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4291) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4292), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4294) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4296), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4297) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4298), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4300) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4301), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4302) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4303), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4305) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4306), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4308) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4309), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4310) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4311), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4313) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4314), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4315) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4317), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4318) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4319), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4321) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4360), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4362) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4363), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4364) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4366), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4367) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4368), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4370) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4371), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4374) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4375), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4561) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4109), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4112) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4114), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4116) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4117), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4118) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4120), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4121) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4122), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4123) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3612), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3615) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3642), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3643) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3645), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3646) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3649), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3649) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3693), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3694) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3921), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3924) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3926), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3928) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3929), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3930) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3932), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3933) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3935), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3936) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3743), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3743) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3748), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3748) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3753), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3752) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3963), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3965) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3967), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3968) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3970), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3972) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4014), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4016) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4018), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4020) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4021), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4023) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4024), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4026) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4028), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4029) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4031), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4034) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9525), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9508) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9535), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9535) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9538), new DateTime(2026, 6, 19, 12, 6, 12, 131, DateTimeKind.Local).AddTicks(9537) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4725), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4727) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4729), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4730) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4732), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4733) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4734), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4735) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4737), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4738) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4684), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4683) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4688), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4687) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4160), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4166) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4168), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4171) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4173), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4175) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4178), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4180) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4182), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4184) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4186), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4189) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4192), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4194) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4607), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4611) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4613), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4615) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4617), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4619) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4621), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4624) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4626), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4628) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4630), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4632) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4634), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4636) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4638), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4640) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4642), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4644) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4646), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4649) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4691), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4690) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4678), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4677) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4681), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4680) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3856), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3855) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3849), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3848) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3852), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3852) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3845), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3844) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3862), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3862) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3859), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3858) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3806), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3805) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3838), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3837) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3831), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3830) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3834), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3834) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3880), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3879) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3876), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3875) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3842), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3841) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3798), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3798) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3802), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3802) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3872), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3872) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3866), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3865) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3869), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(3868) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4071), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4070) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4075), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4074) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4876), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4880) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4882), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4883) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4885), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4886) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4887), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4888) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4890), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4891) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4892), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4894) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4895), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4896) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4897), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4899) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4900), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4901) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4902), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4903) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4826), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4825) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4831), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4830) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4833), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4832) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4835), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4834) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4837), new DateTime(2026, 6, 19, 12, 6, 12, 134, DateTimeKind.Local).AddTicks(4836) });
        }
    }
}
