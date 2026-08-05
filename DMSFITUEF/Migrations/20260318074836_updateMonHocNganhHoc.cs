using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class updateMonHocNganhHoc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MaNganh",
                table: "MonHocs",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7931), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7931) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7934), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7933) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7936), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7936) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7938), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7938) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8009), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8008) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8022), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8021) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8026), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8026) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7969), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7975) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7978), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7980) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8521), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8525) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8526), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8528) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8529), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8530) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8532), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8533) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8536), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8537) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8538), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8540) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8541), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8542) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8544), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8545) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8570), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8571) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8573), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8574) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8576), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8577) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8578), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8580) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8581), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8582) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8584), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8585) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8586), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8587) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8589), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8590) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8591), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8593) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8594), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8595) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8596), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8599) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8600), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8601) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8603), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8604) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8605), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8607) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8608), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8609) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8610), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8612) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8613), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8614) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8616), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8617) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8618), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8620) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8621), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8622) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8401), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8404) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8406), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8407) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8409), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8410) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8412), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8413) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8415), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8417) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8053), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8055) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8057), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8058) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8060), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8061) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8062), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8063) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8065), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8066) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8265), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8268) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8270), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8271) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8273), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8274) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8275), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8276) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8278), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8279) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8102), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8102) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8107), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8107) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8112), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8111) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8303), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8305) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8308), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8309) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8311), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8312) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8314), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8315) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8317), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8318) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8320), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8322) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8323), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8325) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8327), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8328) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8330), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8331) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7596), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7581) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7601), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7601) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7604), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(7603) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8779), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8781) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8783), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8785) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8786), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8787) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8789), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8790) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8792), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8793) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8743), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8742) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8746), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8746) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8448), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8455) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8458), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8460) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8463), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8465) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8467), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8469) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8471), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8473) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8475), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8477) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8487), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8489) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8656), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8658) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8660), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8662) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8664), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8666) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8669), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8672) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8674), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8676) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8678), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8680) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8682), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8684) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8686), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8688) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8690), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8692) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8694), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8696) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8749), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8749) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8736), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8735) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "MaNganh", "NgayCapNhat", "NgayTao" },
                values: new object[] { null, new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8739), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8739) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8197), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8196) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8190), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8190) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8193), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8193) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8186), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8185) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8203), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8203) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8200), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8199) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8151), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8151) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8179), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8179) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8173), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8172) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8176), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8175) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8227), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8227) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8224), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8224) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8183), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8182) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8144), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8143) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8148), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8147) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8221), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8221) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8206), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8206) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8218), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8217) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8365), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8364) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8368), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8368) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8862), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8869) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8871), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8872) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8874), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8875) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8876), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8877) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8879), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8880) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8881), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8882) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8883), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8886) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8887), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8888) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8889), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8891) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8892), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8893) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8823), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8823) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8827), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8827) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8830), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8829) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8832), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8832) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8834), new DateTime(2026, 3, 18, 14, 48, 34, 617, DateTimeKind.Local).AddTicks(8834) });

            migrationBuilder.CreateIndex(
                name: "IX_MonHocs_MaNganh",
                table: "MonHocs",
                column: "MaNganh");

            migrationBuilder.AddForeignKey(
                name: "FK_MonHocs_Nganhs_MaNganh",
                table: "MonHocs",
                column: "MaNganh",
                principalTable: "Nganhs",
                principalColumn: "MaNganh");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MonHocs_Nganhs_MaNganh",
                table: "MonHocs");

            migrationBuilder.DropIndex(
                name: "IX_MonHocs_MaNganh",
                table: "MonHocs");

            migrationBuilder.DropColumn(
                name: "MaNganh",
                table: "MonHocs");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4967), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4965) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4971), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4971) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4974), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4973) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4975), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4975) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5159), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5154) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5177), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5176) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5182), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5182) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5051), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5061) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5065), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5068) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6315), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6321) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6324), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6327) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6329), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6331) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6333), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6335) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6338), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6341) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6343), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6345) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6347), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6349) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6351), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6353) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6411), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6413) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6416), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6417) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6420), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6422) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6424), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6426) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6428), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6430) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6432), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6433) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6435), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6437) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6439), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6441) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6443), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6445) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6447), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6449) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6451), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6454) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6456), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6458) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6460), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6462) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6464), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6465) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6467), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6469) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6471), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6473) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6475), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6476) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6489), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6490) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6492), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6495) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6497), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6499) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6057), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6061) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6064), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6066) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6068), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6070) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6073), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6074) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6077), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6081) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5244), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5247) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5292), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5294) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5297), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5299) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5302), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5303) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5306), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5308) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5786), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5790) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5793), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5796) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5799), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5801) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5803), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5805) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5808), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5809) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5473), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5472) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5481), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5479) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5488), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5487) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5861), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5864) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5867), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5870) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5872), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5875) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5878), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5880) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5882), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5885) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5897), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5899) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5902), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5905) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5907), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5910) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5912), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5914) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4249), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4224) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4256), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4255) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4259), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(4258) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6831), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6833) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6836), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6838) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6841), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6842) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6845), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6847) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6849), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6852) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6757), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6756) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6763), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6762) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6195), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6205) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6210), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6215) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6218), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6221) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6225), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6228) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6232), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6235) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6238), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6242) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6246), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6249) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6616), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6621) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6625), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6628) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6631), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6634) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6638), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6643) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6646), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6650) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6655), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6658) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6662), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6666) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6669), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6673) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6676), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6679) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6683), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6686) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6768), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6767) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6745), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6744) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6751), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6750) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5670), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5669) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5659), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5657) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5664), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5663) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5653), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5652) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5681), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5680) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5676), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5675) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5575), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5574) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5641), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5640) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5629), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5628) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5635), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5634) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5710), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5709) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5704), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5703) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5647), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5646) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5562), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5561) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5569), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5568) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5698), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5697) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5687), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5686) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5692), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5691) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5981), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5980) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5988), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(5987) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7015), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7020) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7023), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7025) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7027), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7030) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7033), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7034) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7036), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7038) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7040), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7042) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7044), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7046) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7049), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7050) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7052), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7054) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7055), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(7057) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6922), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6921) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6928), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6927) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6932), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6931) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6935), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6934) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6946), new DateTime(2026, 3, 18, 14, 26, 24, 317, DateTimeKind.Local).AddTicks(6946) });
        }
    }
}
