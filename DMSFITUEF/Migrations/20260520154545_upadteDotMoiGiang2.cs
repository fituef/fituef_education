using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class upadteDotMoiGiang2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "StartCompletedAt",
                table: "DotMoiGiangs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3035), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3034) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3038), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3037) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3040), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3039) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3041), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3041) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4900), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4891) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4916), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4916) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4921), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4921) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3084), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3088) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3091), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(3093) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5508), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5512) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5514), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5516) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5518), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5520) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5521), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5523) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5524), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5525) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5527), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5528) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5529), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5531) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5532), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5533) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5564), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5565) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5567), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5568) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5570), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5571) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5572), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5574) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5575), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5576) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5578), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5579) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5581), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5582) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5584), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5585) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5586), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5589) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5590), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5591) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5593), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5594) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5595), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5597) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5598), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5599) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5601), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5602) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5604), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5605) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5606), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5608) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5609), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5610) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5612), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5613) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5614), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5616) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5617), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5618) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5385), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5388) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5390), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5391) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5393), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5394) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5396), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5397) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5399), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5400) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4969), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4972) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4976), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4977) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4980), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4981) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4983), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4984) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4986), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(4987) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5228), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5231) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5233), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5234) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5235), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5236) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5238), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5239) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5241), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5242) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5035), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5035) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5041), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5040) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5045), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5045) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5268), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5270) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5272), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5274) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5275), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5277) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5278), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5280) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5282), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5284) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5285), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5287) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5289), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5290) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5292), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5294) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5295), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5297) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(2813), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(2798) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(2818), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(2817) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(2820), new DateTime(2026, 5, 20, 22, 45, 43, 140, DateTimeKind.Local).AddTicks(2820) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5779), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5782) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5784), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5785) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5786), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5787) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5789), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5790) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5792), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5792) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5740), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5740) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5745), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5744) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5437), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5444) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5446), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5449) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5452), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5454) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5456), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5458) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5461), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5463) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5465), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5467) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5470), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5472) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5659), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5662) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5664), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5666) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5668), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5671) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5674), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5676) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5678), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5680) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5682), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5685) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5687), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5689) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5691), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5693) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5695), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5697) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5700), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5702) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5748), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5748) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5733), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5732) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5737), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5736) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5159), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5159) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5152), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5151) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5156), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5155) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5148), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5148) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5166), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5166) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5163), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5162) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5101), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5100) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5136), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5135) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5128), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5127) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5132), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5131) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5184), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5184) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5181), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5180) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5144), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5144) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5093), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5092) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5097), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5096) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5177), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5177) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5170), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5169) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5174), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5173) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5334), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5333) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5343), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5342) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5884), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5888) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5890), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5891) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5892), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5894) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5895), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5896) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5903), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5905) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5906), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5907) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5909), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5910) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5911), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5912) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5914), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5915) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5916), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5918) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5834), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5833) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5838), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5838) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5840), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5840) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5842), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5842) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5844), new DateTime(2026, 5, 20, 22, 45, 43, 142, DateTimeKind.Local).AddTicks(5844) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StartCompletedAt",
                table: "DotMoiGiangs");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1231), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1230) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1234), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1233) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1236), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1236) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1238), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1238) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3238), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3219) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3254), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3253) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3259), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3258) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1312), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1316) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1320), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(1321) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4135), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4139) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4140), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4142) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4144), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4145) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4147), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4148) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4150), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4151) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4153), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4154) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4156), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4157) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4159), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4160) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4191), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4193) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4195), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4196) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4198), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4199) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4201), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4202) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4205), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4207) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4208), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4210) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4211), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4212) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4214), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4215) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4217), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4218) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4220), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4221) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4223), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4224) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4226), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4227) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4229), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4230) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4232), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4233) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4235), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4236) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4238), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4239) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4241), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4242) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4244), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4245) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4246), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4248) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4251), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4252) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3977), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3980) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3982), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3983) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3985), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3986) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3988), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3990) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3991), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3993) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3379), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3381) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3403), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3404) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3407), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3408) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3411), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3412) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3414), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3415) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3766), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3769) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3771), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3772) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3774), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3775) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3777), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3778) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3779), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3781) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3483), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3482) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3489), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3488) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3493), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3493) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3806), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3808) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3810), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3812) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3814), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3816) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3817), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3819) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3821), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3823) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3824), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3826) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3828), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3830) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3831), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3833) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3835), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3838) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(925), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(906) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(932), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(931) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(935), new DateTime(2026, 5, 20, 22, 29, 52, 651, DateTimeKind.Local).AddTicks(934) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4473), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4474) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4476), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4478) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4479), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4480) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4482), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4483) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4485), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4486) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4427), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4426) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4430), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4430) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4054), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4060) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4063), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4066) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4068), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4070) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4073), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4075) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4078), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4080) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4083), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4086) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4089), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4091) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4338), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4342) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4344), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4347) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4349), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4351) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4353), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4355) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4357), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4360) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4362), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4364) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4366), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4368) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4370), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4373) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4375), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4377) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4379), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4383) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4434), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4433) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4419), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4419) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4424), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4423) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3692), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3691) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3685), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3684) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3688), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3688) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3681), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3680) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3699), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3699) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3696), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3695) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3634), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3633) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3673), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3673) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3665), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3665) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3669), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3669) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3718), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3717) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3714), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3714) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3677), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3676) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3622), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3621) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3630), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3626) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3711), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3710) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3703), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3702) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3707), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3706) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3874), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3873) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3878), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(3877) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4576), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4580) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4582), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4584) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4585), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4587) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4588), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4590) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4639), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4641) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4643), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4644) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4645), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4647) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4648), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4650) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4651), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4653) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4654), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4656) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4528), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4528) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4533), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4533) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4536), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4535) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4538), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4538) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4540), new DateTime(2026, 5, 20, 22, 29, 52, 654, DateTimeKind.Local).AddTicks(4540) });
        }
    }
}
