using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class KhoiTaoBang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KhachHangs",
                columns: table => new
                {
                    maKH = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    hoTenKH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sdtKH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    diaChiKH = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhachHangs", x => x.maKH);
                });

            migrationBuilder.CreateTable(
                name: "NguoiDungs",
                columns: table => new
                {
                    maND = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    hoTen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sdt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VaiTro = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiDungs", x => x.maND);
                });

            migrationBuilder.CreateTable(
                name: "NhaCungCaps",
                columns: table => new
                {
                    maNCC = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    tenNCC = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sdtNCC = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    emailNCC = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhaCungCaps", x => x.maNCC);
                });

            migrationBuilder.CreateTable(
                name: "HoaDons",
                columns: table => new
                {
                    maHD = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ngayLap = table.Column<DateTime>(type: "datetime2", nullable: false),
                    tongTien = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    maKH = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    maND = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoaDons", x => x.maHD);
                    table.ForeignKey(
                        name: "FK_HoaDons_KhachHangs_maKH",
                        column: x => x.maKH,
                        principalTable: "KhachHangs",
                        principalColumn: "maKH");
                    table.ForeignKey(
                        name: "FK_HoaDons_NguoiDungs_maND",
                        column: x => x.maND,
                        principalTable: "NguoiDungs",
                        principalColumn: "maND");
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoans",
                columns: table => new
                {
                    maTaiKhoan = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    tenDangNhap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    matKhau = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    trangThai = table.Column<int>(type: "int", nullable: false),
                    maND = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoans", x => x.maTaiKhoan);
                    table.ForeignKey(
                        name: "FK_TaiKhoans_NguoiDungs_maND",
                        column: x => x.maND,
                        principalTable: "NguoiDungs",
                        principalColumn: "maND");
                });

            migrationBuilder.CreateTable(
                name: "SanPhams",
                columns: table => new
                {
                    maSP = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    tenSP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    danhMuc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    thuongHieu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    giaBan = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    tonKho = table.Column<int>(type: "int", nullable: false),
                    trangThai = table.Column<int>(type: "int", nullable: false),
                    maNCC = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SanPhams", x => x.maSP);
                    table.ForeignKey(
                        name: "FK_SanPhams_NhaCungCaps_maNCC",
                        column: x => x.maNCC,
                        principalTable: "NhaCungCaps",
                        principalColumn: "maNCC");
                });

            migrationBuilder.CreateTable(
                name: "PhieuNhapKhos",
                columns: table => new
                {
                    maPN = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ngayNhap = table.Column<DateTime>(type: "datetime2", nullable: false),
                    tongTien = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    trangThai = table.Column<int>(type: "int", nullable: false),
                    soLuongDuKien = table.Column<int>(type: "int", nullable: false),
                    maNCC = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    maND = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    maSP = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuNhapKhos", x => x.maPN);
                    table.ForeignKey(
                        name: "FK_PhieuNhapKhos_NguoiDungs_maND",
                        column: x => x.maND,
                        principalTable: "NguoiDungs",
                        principalColumn: "maND");
                    table.ForeignKey(
                        name: "FK_PhieuNhapKhos_NhaCungCaps_maNCC",
                        column: x => x.maNCC,
                        principalTable: "NhaCungCaps",
                        principalColumn: "maNCC");
                    table.ForeignKey(
                        name: "FK_PhieuNhapKhos_SanPhams_maSP",
                        column: x => x.maSP,
                        principalTable: "SanPhams",
                        principalColumn: "maSP");
                });

            migrationBuilder.CreateTable(
                name: "ThietBis",
                columns: table => new
                {
                    maIMEI = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    giaNhap = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    trangThai = table.Column<int>(type: "int", nullable: false),
                    maSP = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    maHD = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    maPN = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThietBis", x => x.maIMEI);
                    table.ForeignKey(
                        name: "FK_ThietBis_HoaDons_maHD",
                        column: x => x.maHD,
                        principalTable: "HoaDons",
                        principalColumn: "maHD");
                    table.ForeignKey(
                        name: "FK_ThietBis_PhieuNhapKhos_maPN",
                        column: x => x.maPN,
                        principalTable: "PhieuNhapKhos",
                        principalColumn: "maPN");
                    table.ForeignKey(
                        name: "FK_ThietBis_SanPhams_maSP",
                        column: x => x.maSP,
                        principalTable: "SanPhams",
                        principalColumn: "maSP");
                });

            migrationBuilder.CreateTable(
                name: "PhieuBaoHanhs",
                columns: table => new
                {
                    maPBH = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ngayTiepNhan = table.Column<DateTime>(type: "datetime2", nullable: false),
                    tinhTrangLoi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ghiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    trangThai = table.Column<int>(type: "int", nullable: false),
                    maIMEI = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    maND = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuBaoHanhs", x => x.maPBH);
                    table.ForeignKey(
                        name: "FK_PhieuBaoHanhs_NguoiDungs_maND",
                        column: x => x.maND,
                        principalTable: "NguoiDungs",
                        principalColumn: "maND");
                    table.ForeignKey(
                        name: "FK_PhieuBaoHanhs_ThietBis_maIMEI",
                        column: x => x.maIMEI,
                        principalTable: "ThietBis",
                        principalColumn: "maIMEI");
                });

            migrationBuilder.CreateIndex(
                name: "IX_HoaDons_maKH",
                table: "HoaDons",
                column: "maKH");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDons_maND",
                table: "HoaDons",
                column: "maND");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuBaoHanhs_maIMEI",
                table: "PhieuBaoHanhs",
                column: "maIMEI");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuBaoHanhs_maND",
                table: "PhieuBaoHanhs",
                column: "maND");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhapKhos_maNCC",
                table: "PhieuNhapKhos",
                column: "maNCC");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhapKhos_maND",
                table: "PhieuNhapKhos",
                column: "maND");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhapKhos_maSP",
                table: "PhieuNhapKhos",
                column: "maSP");

            migrationBuilder.CreateIndex(
                name: "IX_SanPhams_maNCC",
                table: "SanPhams",
                column: "maNCC");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoans_maND",
                table: "TaiKhoans",
                column: "maND",
                unique: true,
                filter: "[maND] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ThietBis_maHD",
                table: "ThietBis",
                column: "maHD");

            migrationBuilder.CreateIndex(
                name: "IX_ThietBis_maPN",
                table: "ThietBis",
                column: "maPN");

            migrationBuilder.CreateIndex(
                name: "IX_ThietBis_maSP",
                table: "ThietBis",
                column: "maSP");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PhieuBaoHanhs");

            migrationBuilder.DropTable(
                name: "TaiKhoans");

            migrationBuilder.DropTable(
                name: "ThietBis");

            migrationBuilder.DropTable(
                name: "HoaDons");

            migrationBuilder.DropTable(
                name: "PhieuNhapKhos");

            migrationBuilder.DropTable(
                name: "KhachHangs");

            migrationBuilder.DropTable(
                name: "NguoiDungs");

            migrationBuilder.DropTable(
                name: "SanPhams");

            migrationBuilder.DropTable(
                name: "NhaCungCaps");
        }
    }
}
