using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updateHinhThucThi2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HinhThucThiMonHoc_HinhThucThi_MaHinhThucThi",
                table: "HinhThucThiMonHoc");

            migrationBuilder.DropForeignKey(
                name: "FK_HinhThucThiMonHoc_MonHocs_MaMon",
                table: "HinhThucThiMonHoc");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HinhThucThiMonHoc",
                table: "HinhThucThiMonHoc");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HinhThucThi",
                table: "HinhThucThi");

            migrationBuilder.RenameTable(
                name: "HinhThucThiMonHoc",
                newName: "HinhThucThiMonHocs");

            migrationBuilder.RenameTable(
                name: "HinhThucThi",
                newName: "HinhThucThis");

            migrationBuilder.RenameIndex(
                name: "IX_HinhThucThiMonHoc_MaMon",
                table: "HinhThucThiMonHocs",
                newName: "IX_HinhThucThiMonHocs_MaMon");

            migrationBuilder.RenameIndex(
                name: "IX_HinhThucThiMonHoc_MaHinhThucThi",
                table: "HinhThucThiMonHocs",
                newName: "IX_HinhThucThiMonHocs_MaHinhThucThi");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HinhThucThiMonHocs",
                table: "HinhThucThiMonHocs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HinhThucThis",
                table: "HinhThucThis",
                column: "Id");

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

            migrationBuilder.AddForeignKey(
                name: "FK_HinhThucThiMonHocs_HinhThucThis_MaHinhThucThi",
                table: "HinhThucThiMonHocs",
                column: "MaHinhThucThi",
                principalTable: "HinhThucThis",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_HinhThucThiMonHocs_MonHocs_MaMon",
                table: "HinhThucThiMonHocs",
                column: "MaMon",
                principalTable: "MonHocs",
                principalColumn: "MaMon",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HinhThucThiMonHocs_HinhThucThis_MaHinhThucThi",
                table: "HinhThucThiMonHocs");

            migrationBuilder.DropForeignKey(
                name: "FK_HinhThucThiMonHocs_MonHocs_MaMon",
                table: "HinhThucThiMonHocs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HinhThucThis",
                table: "HinhThucThis");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HinhThucThiMonHocs",
                table: "HinhThucThiMonHocs");

            migrationBuilder.RenameTable(
                name: "HinhThucThis",
                newName: "HinhThucThi");

            migrationBuilder.RenameTable(
                name: "HinhThucThiMonHocs",
                newName: "HinhThucThiMonHoc");

            migrationBuilder.RenameIndex(
                name: "IX_HinhThucThiMonHocs_MaMon",
                table: "HinhThucThiMonHoc",
                newName: "IX_HinhThucThiMonHoc_MaMon");

            migrationBuilder.RenameIndex(
                name: "IX_HinhThucThiMonHocs_MaHinhThucThi",
                table: "HinhThucThiMonHoc",
                newName: "IX_HinhThucThiMonHoc_MaHinhThucThi");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HinhThucThi",
                table: "HinhThucThi",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HinhThucThiMonHoc",
                table: "HinhThucThiMonHoc",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "HinhThucThi",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4068), new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4072) });

            migrationBuilder.UpdateData(
                table: "HinhThucThi",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4079), new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4080) });

            migrationBuilder.UpdateData(
                table: "HinhThucThi",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4083), new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4085) });

            migrationBuilder.UpdateData(
                table: "HinhThucThi",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4087), new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4088) });

            migrationBuilder.UpdateData(
                table: "HinhThucThi",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4090), new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4092) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8020), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8023) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8026), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8027) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8030), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8031) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8033), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8034) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8036), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8037) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8555), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8558) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8561), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8562) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8564), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8565) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8567), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8568) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8570), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8571) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8337), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8336) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8342), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8342) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8347), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8347) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8601), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8603) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8605), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8607) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8609), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8611) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8612), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8614) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8616), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8618) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8620), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8622) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8624), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8626) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8627), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8629) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8631), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8633) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8471), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8470) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8462), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8461) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8467), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8466) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8458), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8457) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8478), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8477) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8474), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8474) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8401), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8400) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8451), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8450) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8433), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8432) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8447), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8446) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8496), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8495) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8492), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8492) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8454), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8454) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8392), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8392) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8397), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8396) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8489), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8488) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8482), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8481) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8485), new DateTime(2026, 2, 9, 11, 43, 55, 188, DateTimeKind.Local).AddTicks(8485) });

            migrationBuilder.AddForeignKey(
                name: "FK_HinhThucThiMonHoc_HinhThucThi_MaHinhThucThi",
                table: "HinhThucThiMonHoc",
                column: "MaHinhThucThi",
                principalTable: "HinhThucThi",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_HinhThucThiMonHoc_MonHocs_MaMon",
                table: "HinhThucThiMonHoc",
                column: "MaMon",
                principalTable: "MonHocs",
                principalColumn: "MaMon",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
