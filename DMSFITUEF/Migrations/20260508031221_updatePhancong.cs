using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updatePhancong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SoTietChuan",
                table: "PhanCongGiangVien",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SoTietThucTe",
                table: "PhanCongGiangVien",
                type: "int",
                nullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SoTietChuan",
                table: "PhanCongGiangVien");

            migrationBuilder.DropColumn(
                name: "SoTietThucTe",
                table: "PhanCongGiangVien");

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
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7509), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7513) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7521), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7522) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7525), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7527) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7530), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7531) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7534), new DateTime(2026, 5, 7, 16, 2, 25, 110, DateTimeKind.Local).AddTicks(7535) });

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
    }
}
