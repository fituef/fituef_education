using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class AddImportTKBMoiGiang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ImportTKBMoiGiangs",
                table: "ImportTKBMoiGiangs");

            migrationBuilder.DropColumn(
                name: "DSTuanHoc",
                table: "ImportTKBMoiGiangs");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "ImportTKBMoiGiangs");

            migrationBuilder.DropColumn(
                name: "GioHoc",
                table: "ImportTKBMoiGiangs");

            migrationBuilder.DropColumn(
                name: "LoaiBuoi",
                table: "ImportTKBMoiGiangs");

            migrationBuilder.DropColumn(
                name: "NgayBD",
                table: "ImportTKBMoiGiangs");

            migrationBuilder.DropColumn(
                name: "NgayKT",
                table: "ImportTKBMoiGiangs");

            migrationBuilder.DropColumn(
                name: "SiSoDDK",
                table: "ImportTKBMoiGiangs");

            migrationBuilder.DropColumn(
                name: "SoTiet",
                table: "ImportTKBMoiGiangs");

            migrationBuilder.DropColumn(
                name: "ThuKieuSo",
                table: "ImportTKBMoiGiangs");

            migrationBuilder.DropColumn(
                name: "TietBD",
                table: "ImportTKBMoiGiangs");

            migrationBuilder.DropColumn(
                name: "TongSoSV",
                table: "ImportTKBMoiGiangs");

            migrationBuilder.DropColumn(
                name: "TongTietTKB",
                table: "ImportTKBMoiGiangs");

            migrationBuilder.DropColumn(
                name: "TuanBD",
                table: "ImportTKBMoiGiangs");

            migrationBuilder.DropColumn(
                name: "TuanKT",
                table: "ImportTKBMoiGiangs");

            migrationBuilder.RenameTable(
                name: "ImportTKBMoiGiangs",
                newName: "ImportTKBMoiGiang");

            migrationBuilder.RenameColumn(
                name: "TenDayDuNV",
                table: "ImportTKBMoiGiang",
                newName: "DuLieuGocJson");

            migrationBuilder.RenameColumn(
                name: "MaPH",
                table: "ImportTKBMoiGiang",
                newName: "DanhSachLichHocJson");

            migrationBuilder.RenameColumn(
                name: "MaNV",
                table: "ImportTKBMoiGiang",
                newName: "DanhSachGiangVienJson");

            migrationBuilder.AlterColumn<string>(
                name: "TenMH",
                table: "ImportTKBMoiGiang",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SheetName",
                table: "ImportTKBMoiGiang",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NhomTo",
                table: "ImportTKBMoiGiang",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayImport",
                table: "ImportTKBMoiGiang",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "MaMH",
                table: "ImportTKBMoiGiang",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MaHocKy",
                table: "ImportTKBMoiGiang",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FileName",
                table: "ImportTKBMoiGiang",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "DaXuLy",
                table: "ImportTKBMoiGiang",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ImportTKBMoiGiang",
                table: "ImportTKBMoiGiang",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6288), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6287) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6290), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6290) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6292), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6292) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6294), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6294) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2478), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2466) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2515), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2514) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2522), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2521) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6331), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6335) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6343), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(6345) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3449), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3453) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3455), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3456) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3458), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3459) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3461), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3462) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3464), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3465) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3466), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3468) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3469), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3470) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3472), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3473) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3540), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3543) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3544), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3546) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3554), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3556) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3557), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3558) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3560), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3561) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3562), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3564) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3565), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3566) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3568), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3569) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3570), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3572) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3573), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3574) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3576), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3578) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3579), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3580) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3582), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3583) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3585), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3586) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3587), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3588) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3590), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3592) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3594), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3595) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3596), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3597) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3599), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3600) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3602), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3603) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3296), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3300) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3302), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3303) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3305), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3306) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3308), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3309) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3311), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3311) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2701), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2704) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2730), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2732) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2734), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2735) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2737), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2737) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2739), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2740) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3009), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3013) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3015), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3016) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3018), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3019) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3020), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3022) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3023), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3024) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2807), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2806) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2812), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2812) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2817), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2816) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3063), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3065) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3067), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3069) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3070), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3072) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3074), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3075) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3077), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3079) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3080), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3084) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3085), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3087) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3089), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3090) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3092), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3094) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(5959), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(5940) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(5965), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(5965) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(5968), new DateTime(2026, 5, 6, 10, 19, 3, 737, DateTimeKind.Local).AddTicks(5967) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3805), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3809) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3811), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3812) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3814), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3815) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3816), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3817) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3819), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3820) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3749), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3748) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3752), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3751) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3364), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3372) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3375), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3378) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3380), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3382) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3384), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3386) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3389), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3391) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3393), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3395) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3397), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3400) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3660), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3663) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3665), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3667) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3670), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3672) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3674), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3676) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3677), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3680) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3682), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3684) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3686), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3688) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3691), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3693) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3695), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3697) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3698), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3702) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3755), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3755) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3741), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3740) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3745), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3745) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2936), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2935) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2927), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2927) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2931), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2930) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2924), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2923) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2943), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2942) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2939), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2939) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2878), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2877) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2917), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2916) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2910), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2909) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2913), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2913) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2961), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2961) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2958), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2958) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2920), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2920) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2870), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2869) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2874), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2873) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2955), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2954) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2946), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2946) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2951), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(2951) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3248), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3247) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3252), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3252) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3920), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3924) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3926), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3927) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3929), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3931) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3932), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3933) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3934), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3936) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3937), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3938) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3939), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3941) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3942), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3943) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3945), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3946) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3947), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3948) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3867), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3867) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3873), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3872) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3875), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3875) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3877), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3877) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3879), new DateTime(2026, 5, 6, 10, 19, 3, 738, DateTimeKind.Local).AddTicks(3879) });

            migrationBuilder.CreateIndex(
                name: "IX_ImportTKBMoiGiang_MaHocKy_MaMH_NhomTo",
                table: "ImportTKBMoiGiang",
                columns: new[] { "MaHocKy", "MaMH", "NhomTo" });

            migrationBuilder.CreateIndex(
                name: "IX_ImportTKBMoiGiang_MaMH",
                table: "ImportTKBMoiGiang",
                column: "MaMH");

            migrationBuilder.CreateIndex(
                name: "IX_ImportTKBMoiGiang_NhomTo",
                table: "ImportTKBMoiGiang",
                column: "NhomTo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ImportTKBMoiGiang",
                table: "ImportTKBMoiGiang");

            migrationBuilder.DropIndex(
                name: "IX_ImportTKBMoiGiang_MaHocKy_MaMH_NhomTo",
                table: "ImportTKBMoiGiang");

            migrationBuilder.DropIndex(
                name: "IX_ImportTKBMoiGiang_MaMH",
                table: "ImportTKBMoiGiang");

            migrationBuilder.DropIndex(
                name: "IX_ImportTKBMoiGiang_NhomTo",
                table: "ImportTKBMoiGiang");

            migrationBuilder.RenameTable(
                name: "ImportTKBMoiGiang",
                newName: "ImportTKBMoiGiangs");

            migrationBuilder.RenameColumn(
                name: "DuLieuGocJson",
                table: "ImportTKBMoiGiangs",
                newName: "TenDayDuNV");

            migrationBuilder.RenameColumn(
                name: "DanhSachLichHocJson",
                table: "ImportTKBMoiGiangs",
                newName: "MaPH");

            migrationBuilder.RenameColumn(
                name: "DanhSachGiangVienJson",
                table: "ImportTKBMoiGiangs",
                newName: "MaNV");

            migrationBuilder.AlterColumn<string>(
                name: "TenMH",
                table: "ImportTKBMoiGiangs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SheetName",
                table: "ImportTKBMoiGiangs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NhomTo",
                table: "ImportTKBMoiGiangs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayImport",
                table: "ImportTKBMoiGiangs",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "MaMH",
                table: "ImportTKBMoiGiangs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MaHocKy",
                table: "ImportTKBMoiGiangs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FileName",
                table: "ImportTKBMoiGiangs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "DaXuLy",
                table: "ImportTKBMoiGiangs",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "DSTuanHoc",
                table: "ImportTKBMoiGiangs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "ImportTKBMoiGiangs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GioHoc",
                table: "ImportTKBMoiGiangs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LoaiBuoi",
                table: "ImportTKBMoiGiangs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayBD",
                table: "ImportTKBMoiGiangs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayKT",
                table: "ImportTKBMoiGiangs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SiSoDDK",
                table: "ImportTKBMoiGiangs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SoTiet",
                table: "ImportTKBMoiGiangs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThuKieuSo",
                table: "ImportTKBMoiGiangs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TietBD",
                table: "ImportTKBMoiGiangs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TongSoSV",
                table: "ImportTKBMoiGiangs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TongTietTKB",
                table: "ImportTKBMoiGiangs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TuanBD",
                table: "ImportTKBMoiGiangs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TuanKT",
                table: "ImportTKBMoiGiangs",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ImportTKBMoiGiangs",
                table: "ImportTKBMoiGiangs",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6720), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6717) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6724), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6724) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6727), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6726) });

            migrationBuilder.UpdateData(
                table: "ChungChis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6729), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6729) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6975), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6974) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6995), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6994) });

            migrationBuilder.UpdateData(
                table: "GiangVienChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7003), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7002) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6833), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6840) });

            migrationBuilder.UpdateData(
                table: "GiangViens",
                keyColumn: "MaGV",
                keyValue: "GV002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6893), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(6896) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8177), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8185) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8187), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8189) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8194), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8197) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8198), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8200) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8203), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8204) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8206), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8208) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8211), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8213) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8215), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8216) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8300), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8302) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8304), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8306) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8310), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8312) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8315), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8316) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8318), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8320) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8322), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8328) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8329), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8331) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8333), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8334) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8336), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8338) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8341), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8343) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8345), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8349) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8352), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8354) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8356), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8358) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8360), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8361) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8363), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8365) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8366), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8368) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8370), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8374) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8376), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8378) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8380), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8381) });

            migrationBuilder.UpdateData(
                table: "HinhThucThiMonHocs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8383), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8385) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7931), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7936) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7939), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7941) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7944), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7945) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7947), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7949) });

            migrationBuilder.UpdateData(
                table: "HinhThucThis",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7951), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7952) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7081), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7084) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7124), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7126) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7130), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7132) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7134), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7136) });

            migrationBuilder.UpdateData(
                table: "HocKys",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7140), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7142) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7642), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7646) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7649), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7652) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7654), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7656) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7658), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7659) });

            migrationBuilder.UpdateData(
                table: "HocVis",
                keyColumn: "MaHocVi",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7661), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7663) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7306), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7305) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7320), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7319) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7326), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7324) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7723), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7727) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7730), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7732) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7735), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7737) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7739), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7741) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7743), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7745) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7748), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7750) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7752), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7756) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7758), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7760) });

            migrationBuilder.UpdateData(
                table: "KhoaHocs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7762), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7765) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(5536), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(5503) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(5550), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(5549) });

            migrationBuilder.UpdateData(
                table: "LoaiChungChis",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(5554), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(5553) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8758), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8761) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8764), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8765) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8768), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8770) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8773), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8774) });

            migrationBuilder.UpdateData(
                table: "LoaiTaiLieus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8777), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8779) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "AI2401",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8655), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8654) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "CS2502",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8677), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8676) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT001",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8041), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8054) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT002",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8060), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8064) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT003",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8068), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8071) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT004",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8074), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8077) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT005",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8083), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8086) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT006",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8089), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8092) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT007",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8096), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8099) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT008",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8484), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8489) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT009",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8495), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8498) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT010",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8502), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8505) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT011",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8509), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8512) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT012",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8515), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8519) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT013",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8522), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8525) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT014",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8529), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8532) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT015",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8535), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8538) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT016",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8543), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8546) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT017",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8549), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8552) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT1501",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8682), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8681) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8624), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8623) });

            migrationBuilder.UpdateData(
                table: "MonHocs",
                keyColumn: "Id",
                keyValue: "IT2305",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8649), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8648) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7210403",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7513), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7512) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7310109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7504), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7503) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7320104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7508), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7508) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340122",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7498), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7497) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340205",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7526), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7524) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7340405",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7519), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7518) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480101",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7421), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7420) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480102",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7487), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7487) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480103",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7478), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7477) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480104",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7483), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7482) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480105",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7552), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7551) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480107",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7547), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7546) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480109",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7493), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7492) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480201",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7409), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7408) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7480202",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7415), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7415) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510406",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7542), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7541) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7510605",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7530), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7530) });

            migrationBuilder.UpdateData(
                table: "Nganhs",
                keyColumn: "MaNganh",
                keyValue: "7520216",
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7535), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7535) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7837), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7836) });

            migrationBuilder.UpdateData(
                table: "NhomHocPhans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7844), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(7843) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8979), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8986) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8988), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8991) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8993), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8995) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8997), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8999) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9001), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9003) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9005), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9007) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9009), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9011) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9013), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9015) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9017), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9018) });

            migrationBuilder.UpdateData(
                table: "SlideMonHocs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9021), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(9022) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8878), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8877) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8886), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8885) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8889), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8888) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8891), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8891) });

            migrationBuilder.UpdateData(
                table: "TaiLieuMonHocs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NgayCapNhat", "NgayTao" },
                values: new object[] { new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8894), new DateTime(2026, 5, 5, 23, 3, 50, 565, DateTimeKind.Local).AddTicks(8893) });
        }
    }
}
