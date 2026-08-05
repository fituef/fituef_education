using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updatdeKhoaHoc2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KhoaHocs_Nganhs_NganhMaNganh",
                table: "KhoaHocs");

            migrationBuilder.DropIndex(
                name: "IX_KhoaHocs_NganhMaNganh",
                table: "KhoaHocs");

            migrationBuilder.DropColumn(
                name: "NganhMaNganh",
                table: "KhoaHocs");

            migrationBuilder.AlterColumn<string>(
                name: "IdNganh",
                table: "KhoaHocs",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8912), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8914) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8919), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8920) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8922), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8923) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8927), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8928) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8930), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(8931) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9604), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9607) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9608), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9610) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9611), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9612) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9614), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9615) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9616), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9617) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9331), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9330) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9336), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9335) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9340), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9339) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9647), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9651) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9652), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9654) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9655), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9656) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9658), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9660) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9661), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9663) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9664), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9665) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9668), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9669) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9670), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9672) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9673), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9675) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9528), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9528) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9523), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9522) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9526), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9525) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9520), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9519) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9534), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9533) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9531), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9531) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9401), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9401) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9514), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9514) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9508), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9507) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9511), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9511) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9550), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9549) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9547), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9546) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9517), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9516) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9394), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9394) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9398), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9398) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9544), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9544) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9537), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9536) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9539), new DateTime(2026, 2, 8, 15, 13, 56, 355, DateTimeKind.Local).AddTicks(9539) });

            migrationBuilder.CreateIndex(
                name: "IX_KhoaHocs_IdNganh",
                table: "KhoaHocs",
                column: "IdNganh");

            migrationBuilder.AddForeignKey(
                name: "FK_KhoaHocs_Nganhs_IdNganh",
                table: "KhoaHocs",
                column: "IdNganh",
                principalTable: "Nganhs",
                principalColumn: "MaNganh");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KhoaHocs_Nganhs_IdNganh",
                table: "KhoaHocs");

            migrationBuilder.DropIndex(
                name: "IX_KhoaHocs_IdNganh",
                table: "KhoaHocs");

            migrationBuilder.AlterColumn<string>(
                name: "IdNganh",
                table: "KhoaHocs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NganhMaNganh",
                table: "KhoaHocs",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(3601), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(3603) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(3607), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(3609) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(3610), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(3611) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(3613), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(3614) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(3615), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(3616) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4585), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4591) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4592), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4594) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4595), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4596) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4598), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4599) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4600), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4601) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NganhMaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4295), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4294) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NganhMaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4299), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4299) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NganhMaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4304), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4303) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NganhMaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4624), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4626) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NganhMaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4628), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4629) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NganhMaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4631), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4632) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NganhMaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4634), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4635) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NganhMaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4637), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4638) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NganhMaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4640), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4641) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NganhMaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4643), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4644) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NganhMaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4646), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4647) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NganhMaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4648), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4650) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4518), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4517) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4512), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4512) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4515), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4514) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4509), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4508) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4525), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4524) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4522), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4522) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4374), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4373) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4503), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4502) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4400), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4400) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4403), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4403) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4539), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4538) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4536), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4536) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4506), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4506) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4360), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4359) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4363), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4363) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4533), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4533) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4528), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4527) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4531), new DateTime(2026, 2, 8, 15, 5, 21, 351, DateTimeKind.Local).AddTicks(4530) });

            migrationBuilder.CreateIndex(
                name: "IX_KhoaHocs_NganhMaNganh",
                table: "KhoaHocs",
                column: "NganhMaNganh");

            migrationBuilder.AddForeignKey(
                name: "FK_KhoaHocs_Nganhs_NganhMaNganh",
                table: "KhoaHocs",
                column: "NganhMaNganh",
                principalTable: "Nganhs",
                principalColumn: "MaNganh");
        }
    }
}
