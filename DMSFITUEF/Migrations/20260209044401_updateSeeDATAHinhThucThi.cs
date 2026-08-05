using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updateSeeDATAHinhThucThi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HinhThucThi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHinhThuc = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TenHinhThuc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HinhThucThi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HinhThucThiMonHoc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaMon = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenHinhThuc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrongSo = table.Column<int>(type: "int", nullable: false),
                    MaHinhThucThi = table.Column<int>(type: "int", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HinhThucThiMonHoc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HinhThucThiMonHoc_HinhThucThi_MaHinhThucThi",
                        column: x => x.MaHinhThucThi,
                        principalTable: "HinhThucThi",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_HinhThucThiMonHoc_MonHocs_MaMon",
                        column: x => x.MaMon,
                        principalTable: "MonHocs",
                        principalColumn: "MaMon",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "HinhThucThi",
                columns: new[] { "Id", "MaHinhThuc", "MoTa", "NgayCapNhat", "NgayTao", "TenHinhThuc", "TrangThai" },
                values: new object[,]
                {
                    { 1, "TL", "Sinh viên làm bài trên giấy thi.", new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4068), new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4072), "Tự luận", 1 },
                    { 2, "TN", "Làm bài trên máy tính hoặc phiếu trả lời trắc nghiệm.", new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4079), new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4080), "Trắc nghiệm", 1 },
                    { 3, "TH", "Sử dụng máy tính tại phòng Lab để hoàn thành bài thi.", new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4083), new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4085), "Thực hành trên máy", 1 },
                    { 4, "DATN", "Thực hiện sản phẩm và thuyết trình trước hội đồng.", new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4087), new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4088), "Bảo vệ đồ án/Báo cáo", 1 },
                    { 5, "VD", "Trả lời câu hỏi trực tiếp với giảng viên.", new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4090), new DateTime(2026, 2, 9, 11, 43, 55, 196, DateTimeKind.Local).AddTicks(4092), "Vấn đáp", 1 }
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_HinhThucThiMonHoc_MaHinhThucThi",
                table: "HinhThucThiMonHoc",
                column: "MaHinhThucThi");

            migrationBuilder.CreateIndex(
                name: "IX_HinhThucThiMonHoc_MaMon",
                table: "HinhThucThiMonHoc",
                column: "MaMon");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HinhThucThiMonHoc");

            migrationBuilder.DropTable(
                name: "HinhThucThi");

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2303), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2305) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2309), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2310) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2311), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2312) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2314), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2315) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2316), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2317) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2754), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2757) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2759), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2760) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2762), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2763) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2764), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2765) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2767), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2768) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2589), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2588) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2594), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2593) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2597), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2597) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2791), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2793) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2795), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2797) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2798), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2800) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2801), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2803) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2804), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2805) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2807), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2809) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2810), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2812) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2814), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2815) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2817), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2818) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2680), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2680) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2674), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2674) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2677), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2677) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2670), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2670) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2686), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2686) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2683), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2683) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2635), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2634) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2664), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2664) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2658), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2658) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2662), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2661) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2700), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2700) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2698), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2697) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2667), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2667) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2628), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2628) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2632), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2631) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2695), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2694) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2689), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2689) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2692), new DateTime(2026, 2, 9, 11, 41, 40, 286, DateTimeKind.Local).AddTicks(2691) });
        }
    }
}
