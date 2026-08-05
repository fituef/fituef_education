using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class AddNganhToImportTKBMoiGiang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MaNganh",
                table: "ImportTKBMoiGiang",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TenNganh",
                table: "ImportTKBMoiGiang",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1896), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1896) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1900), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1899) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1902), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1901) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1903), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1903) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4092), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4073) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4105), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4104) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4110), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4109) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1950), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1954) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1957), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1959) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4700), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4707) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4708), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4710) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4711), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4713) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4714), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4715) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4717), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4718) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4719), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4721) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4722), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4723) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4724), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4726) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4752), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4753) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4755), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4756) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4757), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4759) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4760), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4761) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4762), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4764) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4765), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4766) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4768), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4769) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4770), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4771) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4773), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4774) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4775), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4777) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4778), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4779) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4780), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4782) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4783), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4784) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4785), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4787) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4788), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4790) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4791), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4793) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4794), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4795) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4797), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4798) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4799), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4800) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4802), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4803) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4574), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4577) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4579), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4580) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4582), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4583) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4584), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4585) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4587), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4588) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4165), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4167) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4172), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4173) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4175), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4176) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4178), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4179) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4181), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4182) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4422), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4426) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4428), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4429) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4430), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4431) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4433), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4434) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4435), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4437) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4230), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4229) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4239), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4239) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4243), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4243) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4463), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4465) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4467), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4468) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4470), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4471) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4473), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4474) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4476), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4479) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4480), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4482) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4483), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4485) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4486), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4488) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4489), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4491) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1505), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1480) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1511), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1511) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1514), new DateTime(2026, 5, 7, 10, 40, 59, 560, DateTimeKind.Local).AddTicks(1513) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4959), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4961) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4963), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4964) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4966), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4967) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4969), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4969) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4971), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4973) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4923), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4923) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4926), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4926) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4633), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4638) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4641), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4643) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4646), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4648) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4651), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4653) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4655), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4657) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4659), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4661) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4663), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4665) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4846), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4849) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4851), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4853) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4855), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4857) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4859), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4861) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4863), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4865) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4868), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4869) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4871), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4874) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4876), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4878) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4880), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4882) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4884), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4886) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4929), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4929) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4917), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4916) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4920), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4920) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4355), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4354) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4348), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4348) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4351), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4351) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4345), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4344) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4361), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4361) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4358), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4357) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4302), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4301) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4338), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4337) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4331), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4330) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4334), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4334) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4380), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4379) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4376), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4376) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4341), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4341) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4294), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4293) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4298), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4298) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4373), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4372) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4366), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4365) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4369), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4369) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4524), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4524) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4528), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(4528) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5064), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5068) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5070), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5071) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5072), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5073) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5074), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5076) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5083), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5084) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5085), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5086) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5088), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5089) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5090), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5091) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5092), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5093) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5095), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5096) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5020), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5019) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5023), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5023) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5025), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5025) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5027), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5027) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5029), new DateTime(2026, 5, 7, 10, 40, 59, 562, DateTimeKind.Local).AddTicks(5028) });

            migrationBuilder.CreateIndex(
                name: "IX_ImportTKBMoiGiang_MaNganh",
                table: "ImportTKBMoiGiang",
                column: "MaNganh");

            migrationBuilder.AddForeignKey(
                name: "FK_ImportTKBMoiGiang_Nganhs_MaNganh",
                table: "ImportTKBMoiGiang",
                column: "MaNganh",
                principalTable: "Nganhs",
                principalColumn: "MaNganh");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ImportTKBMoiGiang_Nganhs_MaNganh",
                table: "ImportTKBMoiGiang");

            migrationBuilder.DropIndex(
                name: "IX_ImportTKBMoiGiang_MaNganh",
                table: "ImportTKBMoiGiang");

            migrationBuilder.DropColumn(
                name: "MaNganh",
                table: "ImportTKBMoiGiang");

            migrationBuilder.DropColumn(
                name: "TenNganh",
                table: "ImportTKBMoiGiang");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4658), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4657) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4662), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4662) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4665), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4664) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4667), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4666) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9376), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9356) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9393), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9392) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9405), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9404) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4714), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4718) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4722), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4724) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(539), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(543) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(546), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(548) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(551), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(553) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(555), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(558) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(560), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(562) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(564), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(566) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(568), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(570) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(575), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(577) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(631), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(633) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(651), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(654) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(656), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(659) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(661), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(663) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(665), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(667) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(671), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(673) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(675), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(677) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(679), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(681) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(683), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(685) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(688), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(690) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(693), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(694) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(697), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(699) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(700), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(703) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(705), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(707) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(709), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(711) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(713), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(715) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(716), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(718) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(720), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(723) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(726), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(728) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(730), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(732) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(307), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(311) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(315), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(317) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(321), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(323) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(326), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(328) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(331), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(332) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9527), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9531) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9577), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9579) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9583), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9585) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9588), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9590) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9594), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9595) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(5), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(10) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(15), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(17) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(19), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(21) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(25), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(26) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(41), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(43) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9681), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9680) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9690), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9689) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9699), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9697) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(100), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(104) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(108), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(111) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(115), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(118) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(122), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(125) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(129), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(132) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(135), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(138) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(142), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(145) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(148), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(151) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(155), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(157) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4174), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4157) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4181), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4180) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4184), new DateTime(2026, 5, 6, 14, 29, 55, 154, DateTimeKind.Local).AddTicks(4184) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1026), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1029) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1033), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1035) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1038), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1040) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1043), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1045) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1047), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1049) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(943), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(942) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(949), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(948) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(401), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(412) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(417), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(420) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(424), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(428) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(432), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(436) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(440), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(444) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(449), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(452) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(456), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(461) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(800), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(806) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(811), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(815) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(819), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(822) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(827), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(830) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(835), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(838) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(842), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(845) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(849), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(852) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(856), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(860) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(864), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(867) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(872), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(875) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(964), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(964) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(931), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(930) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(937), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(936) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9888), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9887) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9875), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9874) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9881), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9880) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9868), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9867) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9901), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9900) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9894), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9893) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9791), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9790) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9856), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9854) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9842), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9841) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9849), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9848) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9934), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9932) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9927), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9926) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9862), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9861) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9778), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9776) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9785), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9784) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9920), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9919) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9907), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9906) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9914), new DateTime(2026, 5, 6, 14, 29, 55, 159, DateTimeKind.Local).AddTicks(9913) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(233), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(232) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(239), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(238) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1193), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1199) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1202), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1204) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1207), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1209) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1211), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1213) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1215), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1217) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1219), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1221) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1223), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1225) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1227), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1228) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1230), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1232) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1234), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1235) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1115), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1114) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1121), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1121) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1125), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1124) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1128), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1127) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1131), new DateTime(2026, 5, 6, 14, 29, 55, 160, DateTimeKind.Local).AddTicks(1130) });
        }
    }
}
