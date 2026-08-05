using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class AdddataKhoaHoc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.InsertData(
                table: "KhoaHocs",
                columns: new[] { "Id", "ChuyenNganhId", "FileMoTaCTDT", "IdNganh", "KeHoachHocTap", "MoTa", "NgayCapNhat", "NgayTao", "SoLuongHienTai", "SoLuongMonCoGiaoTrinh", "SoLuongMonCoSlide", "SoLuongSinhVienDauVao", "TenKhoa", "TrangThai" },
                values: new object[,]
                {
                    { 4, null, null, "7480201", null, "Hệ kỹ sư CNTT - Khóa 15", new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7435), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7438), 110, 45, 45, 120, "Khóa 2015", 1 },
                    { 5, null, null, "7480201", null, "Hệ kỹ sư CNTT - Khóa 16", new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7439), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7441), 125, 48, 48, 130, "Khóa 2016", 1 },
                    { 6, null, null, "7480103", null, "Hệ kỹ sư CNTT - Khóa 17", new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7443), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7445), 138, 50, 50, 140, "Khóa 2017", 1 },
                    { 7, null, null, "7480103", null, "Hệ kỹ sư CNTT - Khóa 18", new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7446), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7448), 155, 52, 52, 160, "Khóa 2018", 1 },
                    { 8, null, null, "7480104", null, "Hệ kỹ sư CNTT - Khóa 19", new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7450), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7451), 165, 48, 50, 170, "Khóa 2019", 1 },
                    { 9, null, null, "7480104", null, "Hệ kỹ sư CNTT - Khóa 20", new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7453), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7455), 178, 42, 45, 180, "Khóa 2020", 1 },
                    { 10, null, null, "7480201", null, "Hệ kỹ sư CNTT - Khóa 21", new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7456), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7458), 188, 40, 42, 190, "Khóa 2021", 1 },
                    { 11, null, null, "7480109", null, "Khóa đào tạo kỹ sư CNTT năm 2025", new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7460), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7461), 210, 5, 10, 210, "Khóa 2025", 1 },
                    { 12, null, null, "7480107", null, "Khóa đào tạo kỹ sư CNTT năm 2026 (Dự kiến)", new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7463), new DateTime(2026, 2, 8, 14, 19, 16, 103, DateTimeKind.Local).AddTicks(7465), 220, 0, 0, 220, "Khóa 2026", 1 }
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8346), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8348) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8351), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8352) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8354), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8355) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8356), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8357) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8359), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8359) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8810), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8812) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8814), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8816) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8817), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8818) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8820), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8821) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8823), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8823) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8604), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8603) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8609), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8609) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8616), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8615) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8696), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8695) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8690), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8690) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8693), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8693) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8687), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8687) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8753), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8752) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8699), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8698) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8652), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8651) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8682), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8681) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8676), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8675) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8679), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8678) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8768), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8767) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8765), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8765) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8684), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8684) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8646), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8645) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8649), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8648) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8762), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8761) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8756), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8756) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8759), new DateTime(2026, 2, 8, 9, 44, 29, 921, DateTimeKind.Local).AddTicks(8758) });
        }
    }
}
