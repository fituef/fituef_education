using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class aupdateTLMH : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SoLuotXem",
                table: "TaiLieuMonHocs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2669), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2666) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2676), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2675) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2680), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2679) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2683), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2682) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2842), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2841) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2860), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2859) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2869), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2869) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2762), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2768) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2774), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2777) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4110), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4114) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4117), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4120) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4122), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4124) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4127), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4129) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4131), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4134) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4136), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4138) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4141), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4143) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4145), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4147) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4198), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4200) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4203), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4205) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4208), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4210) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4212), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4214) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4217), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4219) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4221), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4225) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4227), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4229) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4232), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4234) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4236), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4238) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4240), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4242) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4245), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4247) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4249), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4251) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4254), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4256) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4258), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4260) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4263), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4265) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4267), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4379) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4383), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4385) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4387), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4390) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4392), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4394) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4396), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4399) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3863), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3867) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3871), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3872) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3875), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3877) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3880), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3882) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3885), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3887) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2929), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2933) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2987), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2991) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2994), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(2996) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3000), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3002) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3006), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3008) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3520), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3525) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3531), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3533) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3536), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3538) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3542), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3543) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3547), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3549) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3159), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3158) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3170), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3168) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3178), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3177) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3642), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3646) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3649), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3652) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3658), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3661) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3668), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3671) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3674), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3677) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3680), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3683) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3687), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3690) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3694), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3698) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3702), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3705) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(1717), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(1685) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(1725), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(1724) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(1752), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(1751) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4737), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4741) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4744), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4746) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4749), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4751) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4754), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4755) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4758), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4760) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4660), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4659) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4667), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4666) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3961), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3973) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3979), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3982) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3986), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3989) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3993), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3996) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4001), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4004) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4007), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4010) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4015), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4019) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4476), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4482) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4487), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4491) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4496), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4499) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4504), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4507) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4512), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4516) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4520), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4524) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4530), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4533) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4538), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4541) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4546), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4550) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4555), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4558) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4674), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4673) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4643), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4641) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4653), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4652) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3374), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3373) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3360), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3359) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3367), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3366) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3353), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3352) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3387), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3386) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3381), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3380) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3269), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3268) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3339), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3338) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3325), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3323) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3332), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3331) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3441), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3439) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3434), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3432) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3346), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3345) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3252), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3251) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3261), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3260) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3426), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3425) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3395), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3394) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3419), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3417) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3781), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3780) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3789), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(3788) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5060), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5067) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5070), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5072) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5074), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5076) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5079), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5080) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5083), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5085) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5087), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5089) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5092), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5094) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5096), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5098) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5101), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5102) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5105), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(5107) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao", "SoLuotXem" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4972), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4970), 0 });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao", "SoLuotXem" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4979), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4978), 0 });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao", "SoLuotXem" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4983), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4982), 0 });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao", "SoLuotXem" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4986), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4985), 0 });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao", "SoLuotXem" },
                values: new object[] { new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4989), new DateTime(2026, 2, 14, 15, 37, 3, 376, DateTimeKind.Local).AddTicks(4988), 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SoLuotXem",
                table: "TaiLieuMonHocs");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5534), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5533) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5537), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5536) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5539), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5538) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5540), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5540) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5603), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5602) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5620), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5619) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5626), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5626) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5571), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5576) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5579), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5580) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6098), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6101) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6103), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6105) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6106), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6107) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6109), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6110) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6111), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6113) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6114), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6115) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6116), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6118) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6119), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6120) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6150), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6152) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6154), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6155) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6156), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6157) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6159), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6160) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6161), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6162) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6164), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6165) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6166), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6167) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6169), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6171) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6172), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6173) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6175), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6176) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6177), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6178) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6180), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6181) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6182), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6183) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6185), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6186) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6187), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6188) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6190), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6191) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6192), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6193) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6195), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6196) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6197), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6198) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6199), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6201) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5999), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6002) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6004), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6005) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6007), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6008) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6010), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6011) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6012), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6013) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5655), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5658) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5660), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5661) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5663), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5664) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5666), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5667) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5668), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5669) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5867), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5873) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5875), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5876) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5878), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5879) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5880), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5881) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5884), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5885) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5706), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5706) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5711), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5711) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5716), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5715) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5909), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5911) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5912), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5914) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5916), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5918) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5920), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5921) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5923), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5924) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5926), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5928) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5929), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5931) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5932), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5934) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5936), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5937) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5250), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5235) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5254), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5254) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5265), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5264) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6385), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6387) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6388), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6390) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6391), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6392) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6394), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6394) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6396), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6397) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6306), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6306) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6309), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6309) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6039), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6046) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6048), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6051) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6053), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6055) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6057), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6059) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6061), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6063) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6065), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6067) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6069), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6071) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6230), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6233) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6235), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6239) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6241), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6243) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6245), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6247) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6249), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6251) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6253), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6255) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6257), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6259) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6261), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6264) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6266), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6268) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6270), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6272) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6359), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6358) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6298), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6297) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6302), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6302) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5801), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5801) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5795), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5795) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5798), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5798) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5792), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5791) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5807), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5807) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5804), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5804) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5756), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5756) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5785), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5785) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5779), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5778) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5782), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5782) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5823), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5822) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5820), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5819) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5789), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5788) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5749), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5748) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5753), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5752) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5817), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5816) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5811), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5810) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5814), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5813) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5967), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5966) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5970), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(5969) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6462), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6466) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6467), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6469) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6470), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6472) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6473), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6474) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6475), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6476) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6478), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6479) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6480), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6481) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6483), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6484) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6485), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6486) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6487), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6488) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6424), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6424) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6429), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6429) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6431), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6431) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6433), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6433) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6435), new DateTime(2026, 2, 13, 2, 30, 0, 654, DateTimeKind.Local).AddTicks(6435) });
        }
    }
}
