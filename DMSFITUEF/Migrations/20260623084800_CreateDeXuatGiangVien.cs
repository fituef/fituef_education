using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMSFITUEF.Migrations
{
    /// <inheritdoc />
    public partial class CreateDeXuatGiangVien : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PhuTrachMoiGiangs",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    DotMoiGiangId = table.Column<int>(nullable: false),

                    MaNganh = table.Column<string>(maxLength: 450, nullable: false),

                    MaGVPhuTrach = table.Column<string>(maxLength: 20, nullable: false),

                    IsActive = table.Column<bool>(nullable: false),

                    NgayTao = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhuTrachMoiGiangs", x => x.Id);

                    table.ForeignKey(
                        name: "FK_PhuTrachMoiGiangs_DotMoiGiangs_DotMoiGiangId",
                        column: x => x.DotMoiGiangId,
                        principalTable: "DotMoiGiangs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);

                    table.ForeignKey(
                        name: "FK_PhuTrachMoiGiangs_Nganhs_MaNganh",
                        column: x => x.MaNganh,
                        principalTable: "Nganhs",
                        principalColumn: "MaNganh",
                        onDelete: ReferentialAction.Restrict);

                    table.ForeignKey(
                        name: "FK_PhuTrachMoiGiangs_GiangViens_MaGVPhuTrach",
                        column: x => x.MaGVPhuTrach,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DeXuatGiangViens",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    MaGV = table.Column<string>(maxLength: 20, nullable: false),

                    HocKyId = table.Column<int>(nullable: false),

                    DanhMucDeXuatId = table.Column<int>(nullable: false),

                    TieuDe = table.Column<string>(maxLength: 250, nullable: false),

                    NoiDung = table.Column<string>(nullable: false),

                    PhanHoi = table.Column<string>(nullable: true),

                    NgayGui = table.Column<DateTime>(nullable: false),

                    NgayPhanHoi = table.Column<DateTime>(nullable: true),

                    NguoiPhanHoi = table.Column<string>(maxLength: 100, nullable: true),

                    TrangThai = table.Column<int>(nullable: false),

                    DotMoiGiangId = table.Column<int>(nullable: true),

                    MaNganh = table.Column<string>(maxLength: 450, nullable: true),

                    CapXuLy = table.Column<int>(nullable: false),

                    MaGVPhuTrachXuLy = table.Column<string>(maxLength: 20, nullable: true),

                    NgayChuyenAdmin = table.Column<DateTime>(nullable: true),

                    LyDoChuyenAdmin = table.Column<string>(maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeXuatGiangViens", x => x.Id);

                    table.ForeignKey(
                        name: "FK_DeXuatGiangViens_GiangViens_MaGV",
                        column: x => x.MaGV,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.Restrict);

                    table.ForeignKey(
                        name: "FK_DeXuatGiangViens_HocKys_HocKyId",
                        column: x => x.HocKyId,
                        principalTable: "HocKys",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);

                    table.ForeignKey(
                        name: "FK_DeXuatGiangViens_DanhMucDeXuats_DanhMucDeXuatId",
                        column: x => x.DanhMucDeXuatId,
                        principalTable: "DanhMucDeXuat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);

                    table.ForeignKey(
                        name: "FK_DeXuatGiangViens_DotMoiGiangs_DotMoiGiangId",
                        column: x => x.DotMoiGiangId,
                        principalTable: "DotMoiGiangs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);

                    table.ForeignKey(
                        name: "FK_DeXuatGiangViens_Nganhs_MaNganh",
                        column: x => x.MaNganh,
                        principalTable: "Nganhs",
                        principalColumn: "MaNganh",
                        onDelete: ReferentialAction.Restrict);

                    table.ForeignKey(
                        name: "FK_DeXuatGiangViens_GiangViens_MaGVPhuTrachXuLy",
                        column: x => x.MaGVPhuTrachXuLy,
                        principalTable: "GiangViens",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PhuTrachMoiGiangs_DotMoiGiangId",
                table: "PhuTrachMoiGiangs",
                column: "DotMoiGiangId");

            migrationBuilder.CreateIndex(
                name: "IX_PhuTrachMoiGiangs_MaGVPhuTrach",
                table: "PhuTrachMoiGiangs",
                column: "MaGVPhuTrach");

            migrationBuilder.CreateIndex(
                name: "IX_PhuTrachMoiGiangs_MaNganh",
                table: "PhuTrachMoiGiangs",
                column: "MaNganh");

            migrationBuilder.CreateIndex(
                name: "IX_DeXuatGiangViens_DanhMucDeXuatId",
                table: "DeXuatGiangViens",
                column: "DanhMucDeXuatId");

            migrationBuilder.CreateIndex(
                name: "IX_DeXuatGiangViens_DotMoiGiangId",
                table: "DeXuatGiangViens",
                column: "DotMoiGiangId");

            migrationBuilder.CreateIndex(
                name: "IX_DeXuatGiangViens_HocKyId",
                table: "DeXuatGiangViens",
                column: "HocKyId");

            migrationBuilder.CreateIndex(
                name: "IX_DeXuatGiangViens_MaGV",
                table: "DeXuatGiangViens",
                column: "MaGV");

            migrationBuilder.CreateIndex(
                name: "IX_DeXuatGiangViens_MaGVPhuTrachXuLy",
                table: "DeXuatGiangViens",
                column: "MaGVPhuTrachXuLy");

            migrationBuilder.CreateIndex(
                name: "IX_DeXuatGiangViens_MaNganh",
                table: "DeXuatGiangViens",
                column: "MaNganh");
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeXuatGiangViens");

            migrationBuilder.DropTable(
                name: "PhuTrachMoiGiangs");
        }
    }
}
