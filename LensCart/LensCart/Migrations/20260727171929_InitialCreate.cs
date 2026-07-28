using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LensCart.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DanhMucs",
                columns: table => new
                {
                    maDanhMuc = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    tenDanhMuc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    moTa = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhMucs", x => x.maDanhMuc);
                });

            migrationBuilder.CreateTable(
                name: "ThuongHieus",
                columns: table => new
                {
                    maThuongHieu = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    tenThuongHieu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    quocGia = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThuongHieus", x => x.maThuongHieu);
                });

            migrationBuilder.CreateTable(
                name: "VaiTros",
                columns: table => new
                {
                    maVaiTro = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    tenVaiTro = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VaiTros", x => x.maVaiTro);
                });

            migrationBuilder.CreateTable(
                name: "SanPhams",
                columns: table => new
                {
                    maSanPham = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    maThuongHieu = table.Column<int>(type: "int", nullable: false),
                    maDanhMuc = table.Column<int>(type: "int", nullable: false),
                    tenSanPham = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    soLuong = table.Column<int>(type: "int", nullable: false),
                    gia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    moTa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    hinhAnh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    trangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SanPhams", x => x.maSanPham);
                    table.ForeignKey(
                        name: "FK_SanPhams_DanhMucs_maDanhMuc",
                        column: x => x.maDanhMuc,
                        principalTable: "DanhMucs",
                        principalColumn: "maDanhMuc",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SanPhams_ThuongHieus_maThuongHieu",
                        column: x => x.maThuongHieu,
                        principalTable: "ThuongHieus",
                        principalColumn: "maThuongHieu",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NguoiDungs",
                columns: table => new
                {
                    maNguoiDung = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    maVaiTro = table.Column<int>(type: "int", nullable: false),
                    hoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    matKhau = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    soDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    diaChi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiDungs", x => x.maNguoiDung);
                    table.ForeignKey(
                        name: "FK_NguoiDungs_VaiTros_maVaiTro",
                        column: x => x.maVaiTro,
                        principalTable: "VaiTros",
                        principalColumn: "maVaiTro",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DanhGias",
                columns: table => new
                {
                    maDanhGia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    maSanPham = table.Column<int>(type: "int", nullable: false),
                    maNguoiDung = table.Column<int>(type: "int", nullable: false),
                    soSao = table.Column<int>(type: "int", nullable: false),
                    noiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ngayDanhGia = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhGias", x => x.maDanhGia);
                    table.ForeignKey(
                        name: "FK_DanhGias_NguoiDungs_maNguoiDung",
                        column: x => x.maNguoiDung,
                        principalTable: "NguoiDungs",
                        principalColumn: "maNguoiDung",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGias_SanPhams_maSanPham",
                        column: x => x.maSanPham,
                        principalTable: "SanPhams",
                        principalColumn: "maSanPham",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DonHangs",
                columns: table => new
                {
                    maDonHang = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    maNguoiDung = table.Column<int>(type: "int", nullable: false),
                    tongTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    diaChi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    soDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    trangThai = table.Column<int>(type: "int", nullable: false),
                    ngayDat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DonHangs", x => x.maDonHang);
                    table.ForeignKey(
                        name: "FK_DonHangs_NguoiDungs_maNguoiDung",
                        column: x => x.maNguoiDung,
                        principalTable: "NguoiDungs",
                        principalColumn: "maNguoiDung",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GioHangs",
                columns: table => new
                {
                    maGioHang = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    maNguoiDung = table.Column<int>(type: "int", nullable: false),
                    ngayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiDungmaNguoiDung = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GioHangs", x => x.maGioHang);
                    table.ForeignKey(
                        name: "FK_GioHangs_NguoiDungs_NguoiDungmaNguoiDung",
                        column: x => x.NguoiDungmaNguoiDung,
                        principalTable: "NguoiDungs",
                        principalColumn: "maNguoiDung");
                    table.ForeignKey(
                        name: "FK_GioHangs_NguoiDungs_maNguoiDung",
                        column: x => x.maNguoiDung,
                        principalTable: "NguoiDungs",
                        principalColumn: "maNguoiDung",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "YeuThiches",
                columns: table => new
                {
                    maYeuThich = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    maSanPham = table.Column<int>(type: "int", nullable: false),
                    maNguoiDung = table.Column<int>(type: "int", nullable: false),
                    ngayThem = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YeuThiches", x => x.maYeuThich);
                    table.ForeignKey(
                        name: "FK_YeuThiches_NguoiDungs_maNguoiDung",
                        column: x => x.maNguoiDung,
                        principalTable: "NguoiDungs",
                        principalColumn: "maNguoiDung",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_YeuThiches_SanPhams_maSanPham",
                        column: x => x.maSanPham,
                        principalTable: "SanPhams",
                        principalColumn: "maSanPham",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietDonHangs",
                columns: table => new
                {
                    maChiTietDonHang = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    maDonHang = table.Column<int>(type: "int", nullable: false),
                    maSanPham = table.Column<int>(type: "int", nullable: false),
                    soLuong = table.Column<int>(type: "int", nullable: false),
                    thanhTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    donGia = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietDonHangs", x => x.maChiTietDonHang);
                    table.ForeignKey(
                        name: "FK_ChiTietDonHangs_DonHangs_maDonHang",
                        column: x => x.maDonHang,
                        principalTable: "DonHangs",
                        principalColumn: "maDonHang",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChiTietDonHangs_SanPhams_maSanPham",
                        column: x => x.maSanPham,
                        principalTable: "SanPhams",
                        principalColumn: "maSanPham",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ThanhToans",
                columns: table => new
                {
                    maThanhToan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    maDonHang = table.Column<int>(type: "int", nullable: false),
                    phuongThuc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ngayThanhToan = table.Column<DateTime>(type: "datetime2", nullable: false),
                    soTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    trangThai = table.Column<int>(type: "int", nullable: false),
                    DonHangmaDonHang = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThanhToans", x => x.maThanhToan);
                    table.ForeignKey(
                        name: "FK_ThanhToans_DonHangs_DonHangmaDonHang",
                        column: x => x.DonHangmaDonHang,
                        principalTable: "DonHangs",
                        principalColumn: "maDonHang");
                    table.ForeignKey(
                        name: "FK_ThanhToans_DonHangs_maDonHang",
                        column: x => x.maDonHang,
                        principalTable: "DonHangs",
                        principalColumn: "maDonHang",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietGioHangs",
                columns: table => new
                {
                    maChiTietGioHang = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    maGioHang = table.Column<int>(type: "int", nullable: false),
                    maSanPham = table.Column<int>(type: "int", nullable: false),
                    soLuong = table.Column<int>(type: "int", nullable: false),
                    donGia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    thanhTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietGioHangs", x => x.maChiTietGioHang);
                    table.ForeignKey(
                        name: "FK_ChiTietGioHangs_GioHangs_maGioHang",
                        column: x => x.maGioHang,
                        principalTable: "GioHangs",
                        principalColumn: "maGioHang",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChiTietGioHangs_SanPhams_maSanPham",
                        column: x => x.maSanPham,
                        principalTable: "SanPhams",
                        principalColumn: "maSanPham",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDonHangs_maDonHang",
                table: "ChiTietDonHangs",
                column: "maDonHang");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDonHangs_maSanPham",
                table: "ChiTietDonHangs",
                column: "maSanPham");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietGioHangs_maGioHang",
                table: "ChiTietGioHangs",
                column: "maGioHang");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietGioHangs_maSanPham",
                table: "ChiTietGioHangs",
                column: "maSanPham");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGias_maNguoiDung",
                table: "DanhGias",
                column: "maNguoiDung");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGias_maSanPham",
                table: "DanhGias",
                column: "maSanPham");

            migrationBuilder.CreateIndex(
                name: "IX_DonHangs_maNguoiDung",
                table: "DonHangs",
                column: "maNguoiDung");

            migrationBuilder.CreateIndex(
                name: "IX_GioHangs_maNguoiDung",
                table: "GioHangs",
                column: "maNguoiDung",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GioHangs_NguoiDungmaNguoiDung",
                table: "GioHangs",
                column: "NguoiDungmaNguoiDung");

            migrationBuilder.CreateIndex(
                name: "IX_NguoiDungs_maVaiTro",
                table: "NguoiDungs",
                column: "maVaiTro");

            migrationBuilder.CreateIndex(
                name: "IX_SanPhams_maDanhMuc",
                table: "SanPhams",
                column: "maDanhMuc");

            migrationBuilder.CreateIndex(
                name: "IX_SanPhams_maThuongHieu",
                table: "SanPhams",
                column: "maThuongHieu");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhToans_DonHangmaDonHang",
                table: "ThanhToans",
                column: "DonHangmaDonHang");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhToans_maDonHang",
                table: "ThanhToans",
                column: "maDonHang",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_YeuThiches_maNguoiDung",
                table: "YeuThiches",
                column: "maNguoiDung");

            migrationBuilder.CreateIndex(
                name: "IX_YeuThiches_maSanPham",
                table: "YeuThiches",
                column: "maSanPham");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChiTietDonHangs");

            migrationBuilder.DropTable(
                name: "ChiTietGioHangs");

            migrationBuilder.DropTable(
                name: "DanhGias");

            migrationBuilder.DropTable(
                name: "ThanhToans");

            migrationBuilder.DropTable(
                name: "YeuThiches");

            migrationBuilder.DropTable(
                name: "GioHangs");

            migrationBuilder.DropTable(
                name: "DonHangs");

            migrationBuilder.DropTable(
                name: "SanPhams");

            migrationBuilder.DropTable(
                name: "NguoiDungs");

            migrationBuilder.DropTable(
                name: "DanhMucs");

            migrationBuilder.DropTable(
                name: "ThuongHieus");

            migrationBuilder.DropTable(
                name: "VaiTros");
        }
    }
}
