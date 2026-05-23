using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QL_KCB.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Phase2_FullSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TuyenKham",
                table: "BenhNhan",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SoTheBHYT",
                table: "BenhNhan",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SDT",
                table: "BenhNhan",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HoTen",
                table: "BenhNhan",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "GioiTinh",
                table: "BenhNhan",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "BenhNhan",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DiaChi",
                table: "BenhNhan",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CCCD",
                table: "BenhNhan",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MaBN",
                table: "BenhNhan",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.CreateTable(
                name: "BienLaiThuTien",
                columns: table => new
                {
                    MaBienLai = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaPhieuKhamBenh = table.Column<int>(type: "int", nullable: false),
                    LoaiBienLai = table.Column<int>(type: "int", nullable: false),
                    TongTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NgayThu = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaNV_ThuNgan = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BienLaiThuTien", x => x.MaBienLai);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietChanDoan",
                columns: table => new
                {
                    MaCTChanDoan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaPhieuKhamBenh = table.Column<int>(type: "int", nullable: false),
                    MaBenh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LoaiBenh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KetLuanChiTiet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GiaiDoan = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietChanDoan", x => x.MaCTChanDoan);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietChiDinh",
                columns: table => new
                {
                    MaCTChiDinh = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaPhieuChiDinh = table.Column<int>(type: "int", nullable: false),
                    MaDV = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaBacSiThucHien = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KetQua = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileKetQua = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThoiGianCoKetQua = table.Column<TimeSpan>(type: "time", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietChiDinh", x => x.MaCTChiDinh);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietDonThuoc",
                columns: table => new
                {
                    MaCTDonThuoc = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaDonThuoc = table.Column<int>(type: "int", nullable: false),
                    MaThuoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoLuongSang = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SoLuongTrua = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SoLuongChieu = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SoLuongToi = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SoNgayDung = table.Column<int>(type: "int", nullable: true),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    DonViTinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietDonThuoc", x => x.MaCTDonThuoc);
                });

            migrationBuilder.CreateTable(
                name: "ChucVu",
                columns: table => new
                {
                    MaChucVu = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenChucVu = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChucVu", x => x.MaChucVu);
                });

            migrationBuilder.CreateTable(
                name: "CT_HoaDon_DV",
                columns: table => new
                {
                    MaCTHD = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHD = table.Column<int>(type: "int", nullable: false),
                    MaDV = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TongTienGoc = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TienBHYTChiTra = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TienBenhNhanTra = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaNV_ThuNgan = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CT_HoaDon_DV", x => x.MaCTHD);
                });

            migrationBuilder.CreateTable(
                name: "CT_HoaDon_Thuoc",
                columns: table => new
                {
                    MaCTHD = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHD = table.Column<int>(type: "int", nullable: false),
                    MaDonThuoc = table.Column<int>(type: "int", nullable: true),
                    TongTienGoc = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TienBHYTChiTra = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TienBenhNhanTra = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaNV_ThuNgan = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CT_HoaDon_Thuoc", x => x.MaCTHD);
                });

            migrationBuilder.CreateTable(
                name: "CT_PhieuNhap",
                columns: table => new
                {
                    MaCTPN = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaPhieuNhap = table.Column<int>(type: "int", nullable: false),
                    MaThuoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaLo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgaySanXuat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HanSuDung = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SoLuongNhap = table.Column<int>(type: "int", nullable: false),
                    DonGiaNhap = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ThanhTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CT_PhieuNhap", x => x.MaCTPN);
                });

            migrationBuilder.CreateTable(
                name: "CT_PhieuPhat",
                columns: table => new
                {
                    MaCTPhieuPhat = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaPhieuPhat = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaThuoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaLo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoLuongPhat = table.Column<int>(type: "int", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CT_PhieuPhat", x => x.MaCTPhieuPhat);
                });

            migrationBuilder.CreateTable(
                name: "DanhMucBenh",
                columns: table => new
                {
                    MaBenh = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenBenh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrieuChung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoGiaiDoan = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhMucBenh", x => x.MaBenh);
                });

            migrationBuilder.CreateTable(
                name: "DanhMucHoatChat",
                columns: table => new
                {
                    MaHoatChat = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenHoatChat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhMucHoatChat", x => x.MaHoatChat);
                });

            migrationBuilder.CreateTable(
                name: "DanhMucKhungGio",
                columns: table => new
                {
                    MaKhungGio = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKhungGio = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GioiHanSoNguoi = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhMucKhungGio", x => x.MaKhungGio);
                });

            migrationBuilder.CreateTable(
                name: "DanhMucLoaiPhong",
                columns: table => new
                {
                    MaLoaiPhong = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiPhong = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhMucLoaiPhong", x => x.MaLoaiPhong);
                });

            migrationBuilder.CreateTable(
                name: "DanhMucThuoc",
                columns: table => new
                {
                    MaDanhMuc = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenDanhMuc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhMucThuoc", x => x.MaDanhMuc);
                });

            migrationBuilder.CreateTable(
                name: "DichVu",
                columns: table => new
                {
                    MaDV = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenDV = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaLoaiDV = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GiaDichVu = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DonViTinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CoBHYT = table.Column<bool>(type: "bit", nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: true),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DichVu", x => x.MaDV);
                });

            migrationBuilder.CreateTable(
                name: "DonThuoc",
                columns: table => new
                {
                    MaDonThuoc = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaPhieuKhamBenh = table.Column<int>(type: "int", nullable: false),
                    NgayKe = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LoiDanBS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DonThuoc", x => x.MaDonThuoc);
                });

            migrationBuilder.CreateTable(
                name: "HoaDon",
                columns: table => new
                {
                    MaHD = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaBN = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaPhieuKhamBenh = table.Column<int>(type: "int", nullable: true),
                    MaPhieuDK = table.Column<int>(type: "int", nullable: true),
                    NgayThanhToan = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TongTienGoc = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TongTienBHYTChiTra = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TongTienBenhNhanTra = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TrangThaiThanhToan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HinhThucThanhToan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoaDon", x => x.MaHD);
                });

            migrationBuilder.CreateTable(
                name: "KetQuaCLS",
                columns: table => new
                {
                    MaKetQua = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaPhieuChiDinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaPhieuKhamBenh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaDV = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiDungKetQua = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileKetQua = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaBacSiThucHien = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayThucHien = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MauXetNghiem = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChatLuongMau = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KetQuaCLS", x => x.MaKetQua);
                });

            migrationBuilder.CreateTable(
                name: "Khoa",
                columns: table => new
                {
                    MaKhoa = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKhoa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Khoa", x => x.MaKhoa);
                });

            migrationBuilder.CreateTable(
                name: "LoaiDichVu",
                columns: table => new
                {
                    MaLoaiDV = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenLoaiDV = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiDichVu", x => x.MaLoaiDV);
                });

            migrationBuilder.CreateTable(
                name: "NhanVien",
                columns: table => new
                {
                    MaNV = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GioiTinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SDT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiaChi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaChucVu = table.Column<int>(type: "int", nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false),
                    MaTK = table.Column<int>(type: "int", nullable: true),
                    MaPhong = table.Column<int>(type: "int", nullable: true),
                    MaKhoa = table.Column<int>(type: "int", nullable: true),
                    HinhAnh = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhanVien", x => x.MaNV);
                });

            migrationBuilder.CreateTable(
                name: "NhaSanXuat",
                columns: table => new
                {
                    MaNSX = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNSX = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiaChi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SDT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuocGia = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhaSanXuat", x => x.MaNSX);
                });

            migrationBuilder.CreateTable(
                name: "PhieuChiDinh",
                columns: table => new
                {
                    MaPhieuChiDinh = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaPhieuKhamBenh = table.Column<int>(type: "int", nullable: false),
                    MaBacSiChiDinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayChiDinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TongTien = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaPhong = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuChiDinh", x => x.MaPhieuChiDinh);
                });

            migrationBuilder.CreateTable(
                name: "PhieuDangKy",
                columns: table => new
                {
                    MaPhieuDK = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaKH = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayDangKy = table.Column<DateTime>(type: "datetime2", nullable: true),
                    STT = table.Column<int>(type: "int", nullable: true),
                    HinhThucDangKy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaPhong = table.Column<int>(type: "int", nullable: true),
                    MaKhungGio = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuDangKy", x => x.MaPhieuDK);
                });

            migrationBuilder.CreateTable(
                name: "PhieuKhamBenh",
                columns: table => new
                {
                    MaPhieuKhamBenh = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaPhieuDK = table.Column<int>(type: "int", nullable: true),
                    MaBN = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    STT = table.Column<int>(type: "int", nullable: true),
                    LyDoDenKham = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayLap = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrieuChung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KetLuan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaBacSiKham = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaPhong = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuKhamBenh", x => x.MaPhieuKhamBenh);
                });

            migrationBuilder.CreateTable(
                name: "PhieuKhamSangLoc",
                columns: table => new
                {
                    MaPhieuKhamSL = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChieuCao = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CanNang = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Mach = table.Column<int>(type: "int", nullable: true),
                    HuyetAp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NhipTho = table.Column<int>(type: "int", nullable: true),
                    KetLuan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaBacSiKham = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaPhong = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuKhamSangLoc", x => x.MaPhieuKhamSL);
                });

            migrationBuilder.CreateTable(
                name: "PhieuNhap",
                columns: table => new
                {
                    MaPhieuNhap = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNV_LapPhieu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaNSX = table.Column<int>(type: "int", nullable: false),
                    NgayLap = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TongTienNhap = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaNV_Duyet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayDuyet = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuNhap", x => x.MaPhieuNhap);
                });

            migrationBuilder.CreateTable(
                name: "PhieuPhatThuoc",
                columns: table => new
                {
                    MaPhieuPhat = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaDonThuoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaNV_Phat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaHD = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaPhong = table.Column<int>(type: "int", nullable: true),
                    NgayPhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuPhatThuoc", x => x.MaPhieuPhat);
                });

            migrationBuilder.CreateTable(
                name: "Phong",
                columns: table => new
                {
                    MaPhong = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenPhong = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaLoaiPhong = table.Column<int>(type: "int", nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false),
                    MaKhoa = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Phong", x => x.MaPhong);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoan",
                columns: table => new
                {
                    MaTK = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoan", x => x.MaTK);
                });

            migrationBuilder.CreateTable(
                name: "ThanhPhanThuoc",
                columns: table => new
                {
                    MaThanhPhan = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaThuoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaHoatChat = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HamLuong = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThanhPhanThuoc", x => x.MaThanhPhan);
                });

            migrationBuilder.CreateTable(
                name: "Thuoc",
                columns: table => new
                {
                    MaThuoc = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenThuoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuyCach = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DonViCoBan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaLoaiThuoc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DuongDung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GiaBan = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CoBHYT = table.Column<bool>(type: "bit", nullable: false),
                    MaNSX = table.Column<int>(type: "int", nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Thuoc", x => x.MaThuoc);
                });

            migrationBuilder.CreateTable(
                name: "TonKho",
                columns: table => new
                {
                    MaTonKho = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaKho = table.Column<int>(type: "int", nullable: false),
                    MaThuoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaLo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HanSuDung = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgaySanXuat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GiaNhap = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SoLuongTon = table.Column<int>(type: "int", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TonKho", x => x.MaTonKho);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BienLaiThuTien");

            migrationBuilder.DropTable(
                name: "ChiTietChanDoan");

            migrationBuilder.DropTable(
                name: "ChiTietChiDinh");

            migrationBuilder.DropTable(
                name: "ChiTietDonThuoc");

            migrationBuilder.DropTable(
                name: "ChucVu");

            migrationBuilder.DropTable(
                name: "CT_HoaDon_DV");

            migrationBuilder.DropTable(
                name: "CT_HoaDon_Thuoc");

            migrationBuilder.DropTable(
                name: "CT_PhieuNhap");

            migrationBuilder.DropTable(
                name: "CT_PhieuPhat");

            migrationBuilder.DropTable(
                name: "DanhMucBenh");

            migrationBuilder.DropTable(
                name: "DanhMucHoatChat");

            migrationBuilder.DropTable(
                name: "DanhMucKhungGio");

            migrationBuilder.DropTable(
                name: "DanhMucLoaiPhong");

            migrationBuilder.DropTable(
                name: "DanhMucThuoc");

            migrationBuilder.DropTable(
                name: "DichVu");

            migrationBuilder.DropTable(
                name: "DonThuoc");

            migrationBuilder.DropTable(
                name: "HoaDon");

            migrationBuilder.DropTable(
                name: "KetQuaCLS");

            migrationBuilder.DropTable(
                name: "Khoa");

            migrationBuilder.DropTable(
                name: "LoaiDichVu");

            migrationBuilder.DropTable(
                name: "NhanVien");

            migrationBuilder.DropTable(
                name: "NhaSanXuat");

            migrationBuilder.DropTable(
                name: "PhieuChiDinh");

            migrationBuilder.DropTable(
                name: "PhieuDangKy");

            migrationBuilder.DropTable(
                name: "PhieuKhamBenh");

            migrationBuilder.DropTable(
                name: "PhieuKhamSangLoc");

            migrationBuilder.DropTable(
                name: "PhieuNhap");

            migrationBuilder.DropTable(
                name: "PhieuPhatThuoc");

            migrationBuilder.DropTable(
                name: "Phong");

            migrationBuilder.DropTable(
                name: "TaiKhoan");

            migrationBuilder.DropTable(
                name: "ThanhPhanThuoc");

            migrationBuilder.DropTable(
                name: "Thuoc");

            migrationBuilder.DropTable(
                name: "TonKho");

            migrationBuilder.AlterColumn<string>(
                name: "TuyenKham",
                table: "BenhNhan",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SoTheBHYT",
                table: "BenhNhan",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SDT",
                table: "BenhNhan",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HoTen",
                table: "BenhNhan",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "GioiTinh",
                table: "BenhNhan",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "BenhNhan",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DiaChi",
                table: "BenhNhan",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CCCD",
                table: "BenhNhan",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MaBN",
                table: "BenhNhan",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
