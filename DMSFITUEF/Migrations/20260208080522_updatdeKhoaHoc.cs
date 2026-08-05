using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updatdeKhoaHoc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(6814), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(6816) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(6820), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(6822) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(6824), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(6825) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(6827), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(6828) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(6830), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(6831) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7391), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7394) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7396), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7398) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7399), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7401) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7402), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7403) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7405), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7406) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7142), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7141) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7148), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7147) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7153), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7152) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7435), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7438) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7439), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7441) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7443), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7445) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7446), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7448) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7450), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7451) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7453), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7455) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7456), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7458) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7460), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7461) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7463), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7465) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7318), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7317) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7311), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7311) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7315), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7314) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7308), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7307) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7324), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7324) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7321), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7320) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7267), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7267) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7302), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7301) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7295), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7294) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7298), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7298) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7340), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7340) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7337), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7337) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7305), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7304) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7259), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7259) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7264), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7263) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7334), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7334) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7328), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7327) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7331), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7330) });
        }
    }
}
