using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDeXuatNPHNoTNull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "NguoiPhanHoi",
                table: "DeXuatGiangVien",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 593, DateTimeKind.Local).AddTicks(279), new DateTime(2026, 6, 23, 10, 45, 15, 593, DateTimeKind.Local).AddTicks(278) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 593, DateTimeKind.Local).AddTicks(283), new DateTime(2026, 6, 23, 10, 45, 15, 593, DateTimeKind.Local).AddTicks(283) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 593, DateTimeKind.Local).AddTicks(285), new DateTime(2026, 6, 23, 10, 45, 15, 593, DateTimeKind.Local).AddTicks(285) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 593, DateTimeKind.Local).AddTicks(287), new DateTime(2026, 6, 23, 10, 45, 15, 593, DateTimeKind.Local).AddTicks(287) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6417), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6401) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6430), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6430) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6435), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6435) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 593, DateTimeKind.Local).AddTicks(341), new DateTime(2026, 6, 23, 10, 45, 15, 593, DateTimeKind.Local).AddTicks(345) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 593, DateTimeKind.Local).AddTicks(348), new DateTime(2026, 6, 23, 10, 45, 15, 593, DateTimeKind.Local).AddTicks(349) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7256), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7259) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7261), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7262) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7263), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7265) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7266), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7267) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7269), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7270) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7272), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7273) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7274), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7275) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7277), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7278) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7310), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7311) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7313), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7314) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7315), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7316) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7318), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7319) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7321), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7323) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7324), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7325) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7327), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7328) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7329), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7330) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7332), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7333) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7334), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7336) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7337), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7338) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7339), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7341) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7342), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7343) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7345), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7346) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7347), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7348) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7350), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7351) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7352), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7353) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7355), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7356) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7357), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7360) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7361), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7362) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7022), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7025) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7026), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7028) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7029), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7030) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7032), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7033) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7034), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7035) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6506), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6508) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6533), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6534) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6536), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6537) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6540), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6540) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6543), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6544) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6866), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6869) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6870), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6872) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6874), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6875) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6876), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6877) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6879), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6880) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6598), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6597) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6603), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6602) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6607), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6607) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6909), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6911) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6913), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6914) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6916), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6918) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6919), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6921) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6923), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6924) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6926), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6927) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6929), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6931) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6932), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6934) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6935), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6938) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 592, DateTimeKind.Local).AddTicks(9946), new DateTime(2026, 6, 23, 10, 45, 15, 592, DateTimeKind.Local).AddTicks(9895) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 592, DateTimeKind.Local).AddTicks(9951), new DateTime(2026, 6, 23, 10, 45, 15, 592, DateTimeKind.Local).AddTicks(9951) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 592, DateTimeKind.Local).AddTicks(9954), new DateTime(2026, 6, 23, 10, 45, 15, 592, DateTimeKind.Local).AddTicks(9953) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7606), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7608) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7610), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7611) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7612), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7613) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7615), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7616) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7617), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7618) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7559), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7558) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7562), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7562) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7073), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7080) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7083), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7086) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7088), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7090) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7092), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7094) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7096), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7098) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7100), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7103) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7196), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7199) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7402), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7405) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7407), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7409) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7411), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7413) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7415), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7417) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7419), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7421) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7423), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7425) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7427), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7429) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7431), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7434) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7435), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7437) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7513), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7517) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7565), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7565) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7552), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7551) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7555), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7555) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6716), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6715) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6709), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6709) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6712), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6712) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6706), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6705) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6722), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6722) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6719), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6718) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6663), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6662) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6699), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6699) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6692), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6691) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6696), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6695) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6815), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6814) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6811), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6810) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6702), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6702) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6656), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6655) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6659), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6659) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6808), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6807) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6800), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6800) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6804), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6804) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6976), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6976) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6980), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(6980) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7716), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7720) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7721), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7723) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7725), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7726) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7727), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7728) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7730), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7731) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7732), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7733) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7735), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7736) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7737), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7738) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7740), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7741) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7742), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7743) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7669), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7668) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7673), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7673) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7676), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7675) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7677), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7677) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7679), new DateTime(2026, 6, 23, 10, 45, 15, 596, DateTimeKind.Local).AddTicks(7679) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "NguoiPhanHoi",
                table: "DeXuatGiangVien",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4030), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4029) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4033), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4032) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4035), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4035) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4037), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4037) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1084), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1064) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1100), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1099) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1106), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1106) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4092), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4096) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4100), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(4103) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2111), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2115) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2117), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2119) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2120), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2122) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2123), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2125) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2126), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2128) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2129), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2131) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2132), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2134) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2135), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2137) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2173), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2175) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2177), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2178) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2180), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2181) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2183), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2184) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2187), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2189) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2190), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2192) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2193), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2195) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2197), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2199) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2200), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2202) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2203), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2205) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2206), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2208) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2209), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2211) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2212), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2214) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2215), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2217) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2218), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2220) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2221), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2223) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2224), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2225) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2227), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2228) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2230), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2232) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2234), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2236) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1908), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1913) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1915), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1917) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1918), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1919) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1921), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1922) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1924), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1925) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1191), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1203) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1238), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1239) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1241), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1242) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1245), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1246) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1248), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1249) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1723), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1727) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1731), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1732) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1734), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1736) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1738), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1739) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1741), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1742) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1320), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1319) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1325), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1324) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1330), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1329) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1774), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1776) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1778), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1780) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1782), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1783) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1785), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1787) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1789), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1791) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1792), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1794) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1796), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1798) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1800), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1801) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1803), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1806) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(3680), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(3631) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(3685), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(3684) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(3688), new DateTime(2026, 6, 23, 10, 42, 13, 372, DateTimeKind.Local).AddTicks(3687) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2507), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2509) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2511), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2513) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2515), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2516) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2517), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2518) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2520), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2521) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2457), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2457) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2461), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2460) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1974), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1983) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1986), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1989) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2026), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2028) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2031), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2033) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2035), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2038) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2041), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2047) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2050), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2052) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2278), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2280) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2283), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2285) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2288), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2290) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2292), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2294) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2297), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2299) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2301), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2303) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2393), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2396) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2399), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2401) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2403), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2405) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2408), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2411) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2464), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2464) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2450), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2449) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2454), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2453) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1629), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1628) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1494), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1494) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1624), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1623) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1490), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1489) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1637), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1637) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1633), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1633) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1428), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1428) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1482), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1481) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1474), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1473) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1478), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1477) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1662), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1660) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1657), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1656) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1486), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1486) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1417), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1416) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1422), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1421) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1651), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1651) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1642), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1641) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1647), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1646) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1858), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1857) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1863), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(1862) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2634), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2639) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2641), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2643) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2644), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2646) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2647), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2648) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2650), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2651) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2653), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2654) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2655), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2657) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2658), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2659) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2661), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2662) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2664), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2665) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2579), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2579) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2585), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2585) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2588), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2587) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2590), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2589) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2592), new DateTime(2026, 6, 23, 10, 42, 13, 376, DateTimeKind.Local).AddTicks(2591) });
        }
    }
}
