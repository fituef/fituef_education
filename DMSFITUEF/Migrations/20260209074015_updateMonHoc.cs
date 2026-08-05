using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updateMonHoc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KTCK",
                table: "MonHocs");

            migrationBuilder.RenameColumn(
                name: "SoTinChi",
                table: "MonHocs",
                newName: "SoTinChiTH");

            migrationBuilder.AddColumn<int>(
                name: "SoTinChiLT",
                table: "MonHocs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6591), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6594) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6596), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6597) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6599), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6600) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6601), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6602) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6603), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6604) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6058), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6061) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6064), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6065) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6067), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6068) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6070), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6071) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6073), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6073) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6479), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6482) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6493), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6494) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6496), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6497) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6499), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6500) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6501), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6502) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6320), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6319) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6325), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6324) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6329), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6328) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6527), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6529) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6530), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6532) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6534), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6536) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6537), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6539) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6540), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6541) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6543), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6544) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6546), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6548) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6549), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6551) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6552), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6554) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6415), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6415) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6409), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6409) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6412), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6412) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6406), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6406) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6422), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6422) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6418), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6418) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6369), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6369) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6400), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6399) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6393), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6393) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6397), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6396) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6438), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6437) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6435), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6434) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6403), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6403) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6362), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6362) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6366), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6365) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6431), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6431) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6425), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6425) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6428), new DateTime(2026, 2, 9, 14, 40, 14, 67, DateTimeKind.Local).AddTicks(6428) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SoTinChiLT",
                table: "MonHocs");

            migrationBuilder.RenameColumn(
                name: "SoTinChiTH",
                table: "MonHocs",
                newName: "SoTinChi");

            migrationBuilder.AddColumn<string>(
                name: "KTCK",
                table: "MonHocs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9466), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9469) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9471), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9472) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9473), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9475) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9476), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9477) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9479), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9480) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(8650), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(8653) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(8656), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(8657) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(8659), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(8660) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(8662), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(8663) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(8665), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(8666) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9338), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9343) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9345), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9347) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9348), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9349) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9351), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9352) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9354), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9355) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(8996), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(8995) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9001), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9000) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9005), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9005) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9385), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9387) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9388), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9390) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9392), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9393) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9395), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9396) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9398), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9400) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9401), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9403) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9404), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9406) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9407), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9409) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9411), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9412) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9132), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9131) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9125), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9125) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9128), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9128) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9122), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9121) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9141), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9141) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9135), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9134) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9078), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9077) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9116), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9115) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9109), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9108) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9112), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9112) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9157), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9157) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9154), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9154) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9119), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9118) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9071), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9070) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9075), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9074) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9151), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9150) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9145), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9144) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9148), new DateTime(2026, 2, 9, 11, 50, 54, 805, DateTimeKind.Local).AddTicks(9147) });
        }
    }
}
