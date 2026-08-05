using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updateSeeDATAMHHTT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5290), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5294) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5296), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5297) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5300), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5301) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5303), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5305) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5307), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5308) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4477), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4481) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4485), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4486) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4489), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4490) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4493), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4494) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4496), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4497) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5142), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5146) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5149), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5151) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5154), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5155) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5158), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5159) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5162), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5164) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4904), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4903) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4911), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4910) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4916), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4915) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5199), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5201) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5204), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5206) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5208), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5210) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5212), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5214) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5216), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5218) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5220), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5222) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5224), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5226) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5228), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5230) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5232), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5234) });

            migrationBuilder.InsertData(
                table: "MonHocs",
                columns: new[] { "MaMon", "GiaoTrinhUEF", "MaKhoa", "MoTa", "NgayCapNhat", "NgayTao", "Slide", "SoTinChiLT", "SoTinChiTH", "TenMon", "TrangThai" },
                values: new object[,]
                {
                    { "IT001", 1, 1, "Nghiên cứu các phương pháp tổ chức dữ liệu và các thuật toán tối ưu.", new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5350), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5355), 1, 2, 1, "Cấu trúc dữ liệu và Giải thuật", 1 },
                    { "IT002", 1, 1, "Kiến thức về thiết kế database, ngôn ngữ SQL và quản trị dữ liệu.", new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5358), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5361), 1, 2, 1, "Cơ sở dữ liệu", 1 },
                    { "IT003", 0, 2, "Lập trình hướng đối tượng cơ bản và nâng cao với ngôn ngữ C#.", new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5363), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5365), 1, 2, 1, "Lập trình C#", 1 },
                    { "IT004", 1, 2, "Quy trình phân tích yêu cầu và thiết kế kiến trúc phần mềm.", new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5367), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5369), 0, 3, 0, "Phân tích và Thiết kế hệ thống", 1 },
                    { "IT005", 0, 3, "Cung cấp các khái niệm cơ bản về AI, Machine Learning và các ứng dụng.", new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5372), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5374), 1, 2, 1, "Nhập môn Trí tuệ nhân tạo", 1 },
                    { "IT006", 1, 10, "Xây dựng website với ASP.NET Core MVC và Web API.", new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5376), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5378), 1, 2, 1, "Lập trình Web nâng cao", 1 },
                    { "IT007", 1, 9, "Các kỹ thuật mã hóa, phòng chống tấn công mạng và bảo mật hệ thống.", new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5381), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5382), 1, 3, 0, "An toàn bảo mật thông tin", 1 }
                });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5053), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5052) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5043), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5042) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5048), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5047) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5038), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5037) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5063), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5062) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5058), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5057) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4969), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4969) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5028), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5027) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5006), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5005) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5022), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5021) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5085), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5084) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5080), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5079) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5033), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5032) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4960), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4960) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4965), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(4964) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5076), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5075) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5068), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5067) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5072), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5071) });

            migrationBuilder.InsertData(
                table: "HinhThucThiMonHocs",
                columns: new[] { "Id", "MaHinhThucThi", "MaMon", "NgayCapNhat", "NgayTao", "TenHinhThuc", "TrangThai", "TrongSo" },
                values: new object[,]
                {
                    { 1, 1, "IT001", new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5430), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5434), "Giữa kỳ", 1, 30 },
                    { 2, 1, "IT001", new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5436), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5438), "Cuối kỳ", 1, 70 },
                    { 3, 2, "IT002", new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5440), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5442), "Giữa kỳ", 1, 40 },
                    { 4, 3, "IT002", new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5444), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5446), "Cuối kỳ", 1, 60 },
                    { 5, 3, "IT003", new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5448), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5449), "Giữa kỳ", 1, 50 },
                    { 6, 3, "IT003", new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5451), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5453), "Cuối kỳ", 1, 50 },
                    { 7, 1, "IT004", new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5455), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5456), "Giữa kỳ", 1, 30 },
                    { 8, 4, "IT004", new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5458), new DateTime(2026, 2, 9, 14, 43, 21, 109, DateTimeKind.Local).AddTicks(5459), "Cuối kỳ", 1, 70 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT005");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT006");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT007");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT001");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT002");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT003");

            migrationBuilder.DeleteData(
                table: "MonHocs",
                keyColumn: "MaMon",
                keyValue: "IT004");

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
    }
}
