using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updatedexuat5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DeXuatGiangViens_Nganhs_MaNganh",
                table: "DeXuatGiangViens");

            migrationBuilder.AlterColumn<string>(
                name: "MaNganh",
                table: "DeXuatGiangViens",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "MaGVPhuTrachXuLy",
                table: "DeXuatGiangViens",
                type: "nvarchar(20)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)");

            migrationBuilder.AlterColumn<string>(
                name: "LyDoChuyenAdmin",
                table: "DeXuatGiangViens",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(809), new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(808) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(813), new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(812) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(815), new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(814) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(817), new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(816) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8744), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8722) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8760), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8759) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8764), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8764) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(871), new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(875) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(879), new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(880) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9583), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9586) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9588), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9590) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9591), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9593) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9594), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9596) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9597), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9599) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9600), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9602) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9603), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9605) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9606), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9607) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9643), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9644) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9646), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9647) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9649), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9650) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9652), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9653) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9655), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9656) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9658), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9659) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9661), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9663) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9665), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9666) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9668), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9669) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9671), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9672) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9674), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9675) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9677), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9678) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9680), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9681) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9683), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9684) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9686), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9687) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9689), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9690) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9692), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9693) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9695), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9696) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9698), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9699) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9700), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9702) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9399), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9402) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9404), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9406) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9408), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9409) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9411), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9412) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9414), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9415) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8835), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8839) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8870), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8871) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8874), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8875) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8877), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8878) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8880), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8882) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9222), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9225) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9227), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9229) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9230), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9233) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9235), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9236) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9238), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9239) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8938), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8937) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8943), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8943) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8948), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8948) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9272), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9274) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9276), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9278) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9280), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9282) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9283), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9285) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9288), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9290) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9292), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9294) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9295), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9297) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9299), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9301) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9302), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9304) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(463), new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(405) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(470), new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(470) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(473), new DateTime(2026, 6, 23, 16, 34, 58, 844, DateTimeKind.Local).AddTicks(472) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9980), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9982) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9984), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9986) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9987), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9989) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9990), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9991) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9993), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9994) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9939), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9938) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9942), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9942) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9454), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9462) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9465), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9468) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9470), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9473) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9475), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9477) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9480), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9482) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9511), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9513) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9516), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9518) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9747), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9750) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9753), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9756) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9758), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9760) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9763), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9765) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9768), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9770) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9772), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9774) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9777), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9779) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9781), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9783) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9786), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9788) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9891), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9893) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9946), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9945) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9930), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9929) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9934), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9934) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9063), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9063) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9055), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9055) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9059), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9059) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9052), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9051) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9147), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9146) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9067), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9067) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9007), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9006) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9044), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9043) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9036), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9035) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9040), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9039) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9167), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9166) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9163), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9162) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9048), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9047) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8998), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(8997) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9003), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9002) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9159), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9158) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9151), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9150) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9155), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9154) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9347), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9346) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9351), new DateTime(2026, 6, 23, 16, 34, 58, 848, DateTimeKind.Local).AddTicks(9350) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(96), new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(100) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(102), new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(104) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(105), new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(107) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(108), new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(110) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(111), new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(112) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(114), new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(115) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(116), new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(118) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(119), new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(121) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(122), new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(124) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(125), new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(126) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(38), new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(38) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(48), new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(48) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(50), new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(50) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(53), new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(52) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(55), new DateTime(2026, 6, 23, 16, 34, 58, 849, DateTimeKind.Local).AddTicks(54) });

            migrationBuilder.AddForeignKey(
                name: "FK_DeXuatGiangViens_Nganhs_MaNganh",
                table: "DeXuatGiangViens",
                column: "MaNganh",
                principalTable: "Nganhs",
                principalColumn: "MaNganh");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DeXuatGiangViens_Nganhs_MaNganh",
                table: "DeXuatGiangViens");

            migrationBuilder.AlterColumn<string>(
                name: "MaNganh",
                table: "DeXuatGiangViens",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MaGVPhuTrachXuLy",
                table: "DeXuatGiangViens",
                type: "nvarchar(20)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LyDoChuyenAdmin",
                table: "DeXuatGiangViens",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4564), new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4563) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4568), new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4567) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4570), new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4570) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4572), new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4572) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(885), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(860) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(906), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(906) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(915), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(914) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4627), new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4633) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4636), new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4639) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2363), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2369) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2372), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2375) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2378), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2380) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2383), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2386) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2389), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2391) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2394), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2396) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2399), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2401) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2403), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2406) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2467), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2470) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2473), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2476) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2478), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2481) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2483), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2485) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2488), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2490) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2493), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2495) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2497), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2501) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2503), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2505) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2508), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2510) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2513), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2515) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2518), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2520) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2522), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2525) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2527), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2529) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2533), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2535) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2537), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2539) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2542), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2544) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2546), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2548) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2551), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2553) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2555), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2558) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2560), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2562) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2117), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2124) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2127), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2130) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2133), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2134) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2137), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2139) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2142), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2144) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1038), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1048) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1096), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1099) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1103), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1104) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1108), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1110) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1113), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1115) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1740), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1745) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1748), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1751) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1755), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1758) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1760), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1762) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1765), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1767) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1213), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1212) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1222), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1221) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1230), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1228) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1821), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1826) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1829), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1832) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1836), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1838) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1841), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1844) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1847), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1850) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1853), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1855) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1858), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1860) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1863), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1866) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1869), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1871) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4224), new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4166) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4230), new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4229) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4233), new DateTime(2026, 6, 23, 15, 47, 55, 171, DateTimeKind.Local).AddTicks(4232) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2957), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2962) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2965), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2967) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2971), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2972) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2976), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2978) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2981), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2983) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2876), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2875) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2883), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2882) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2218), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2228) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2233), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2238) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2242), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2245) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2248), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2251) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2254), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2257) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2261), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2264) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2267), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2270) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2712), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2718) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2723), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2727) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2731), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2735) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2739), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2743) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2747), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2750) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2755), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2758) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2762), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2765) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2769), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2773) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2786), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2789) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2793), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2797) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2890), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2889) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2860), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2858) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2868), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2867) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1612), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1611) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1600), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1598) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1606), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1605) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1593), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1592) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1625), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1623) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1618), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1617) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1510), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1509) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1581), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1580) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1568), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1566) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1575), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1574) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1655), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1654) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1649), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1648) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1587), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1586) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1496), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1494) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1503), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1502) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1643), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1642) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1631), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1630) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1637), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1636) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1941), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(1940) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2038), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(2037) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3149), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3155) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3159), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3161) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3164), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3168) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3233), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3235) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3240), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3242) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3245), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3247) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3250), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3252) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3254), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3257) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3259), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3261) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3264), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3266) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3061), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3058) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3068), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3066) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3072), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3071) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3076), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3075) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3080), new DateTime(2026, 6, 23, 15, 47, 55, 178, DateTimeKind.Local).AddTicks(3079) });

            migrationBuilder.AddForeignKey(
                name: "FK_DeXuatGiangViens_Nganhs_MaNganh",
                table: "DeXuatGiangViens",
                column: "MaNganh",
                principalTable: "Nganhs",
                principalColumn: "MaNganh",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
