using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updateLicHocPhan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "TongTietTKB",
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
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8612), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8610) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8617), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8617) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8619), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8619) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8621), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8621) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8691), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8674) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8709), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8708) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8715), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8715) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8674), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8678) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8681), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8683) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9794), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9796) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9797), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9799) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9801), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9802) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9804), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9805) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9806), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9808) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9809), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9811) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9812), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9814) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9816), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9818) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9856), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9857) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9859), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9860) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9862), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9864) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9865), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9866) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9868), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9869) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9871), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9872) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9873), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9875) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9876), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9878) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9879), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9881) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9882), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9883) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9885), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9886) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9888), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9889) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9891), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9892) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9893), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9896) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9897), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9899) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9900), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9902) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9903), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9905) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9906), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9907) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9909), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9910) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9912), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9913) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9358), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9361) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9363), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9364) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9366), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9367) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9369), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9370) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9372), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9373) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8793), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8796) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8836), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8837) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8840), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8841) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8844), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8845) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8847), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8848) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9171), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9174) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9176), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9178) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9179), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9181) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9182), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9183) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9185), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9186) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8915), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8915) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8921), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8920) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8926), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8925) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9223), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9226) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9228), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9229) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9231), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9233) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9235), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9237) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9239), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9241) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9243), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9245) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9247), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9248) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9250), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9252) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9254), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9255) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8183), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8121) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8191), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8191) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8194), new DateTime(2026, 5, 8, 11, 29, 39, 884, DateTimeKind.Local).AddTicks(8193) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(165), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(168) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(170), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(171) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(173), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(174) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(177), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(178) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(180), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(181) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(110), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(110) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(114), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(113) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9423), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9431) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9433), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9436) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9439), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9441) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9444), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9446) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9448), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9451) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9453), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9455) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9555), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9558) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9959), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9961) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9964), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9966) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9969), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9971) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9974), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9976) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9978), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9980) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9982), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9985) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9987), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9990) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9992), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9994) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9996), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9998) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(2) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(118), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(117) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(103), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(102) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(107), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(106) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9051), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9050) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9043), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9043) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9047), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9047) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9040), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9039) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9060), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9059) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9055), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9054) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8987), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8987) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9032), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9031) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9024), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9023) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9028), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9027) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9113), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9112) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9109), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9109) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9036), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9035) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8979), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8978) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8983), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(8983) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9105), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9104) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9064), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9063) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9068), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9067) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9301), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9300) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9306), new DateTime(2026, 5, 8, 11, 29, 39, 888, DateTimeKind.Local).AddTicks(9305) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(286), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(295) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(297), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(299) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(300), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(301) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(303), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(304) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(306), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(307) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(309), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(310) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(312), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(313) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(315), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(316) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(318), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(319) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(320), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(322) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(233), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(232) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(238), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(238) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(240), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(240) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(243), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(242) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(245), new DateTime(2026, 5, 8, 11, 29, 39, 889, DateTimeKind.Local).AddTicks(244) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TongTietTKB",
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
    }
}
