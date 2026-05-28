using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QL_KCB.Application.DTOs
{
    public class BenhNhanProfileDTO
    {
        public string MaBN { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public DateTime? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string? SDT { get; set; }
        public string? Email { get; set; }
        public string? DiaChi { get; set; }
        public string? CCCD { get; set; }
        public bool BHYT { get; set; }
        public string? SoTheBHYT { get; set; }
        public DateTime? HanSuDungBHYT { get; set; }
        public string? TuyenKham { get; set; }
        public int? MucHuongBHYT { get; set; }
    }

    public class KhungGioBenhNhanDTO
    {
        public int MaKhungGio { get; set; }
        public string TenKhungGio { get; set; } = string.Empty;
        public int GioiHanSoNguoi { get; set; }
        public int DaDangKy { get; set; }
        public int ConTrong { get; set; }
        public bool IsFull { get; set; }
        public bool IsPast { get; set; }
    }

    public class DatLichKhamOnlineDTO
    {
        [Required]
        public DateTime NgayKham { get; set; }

        [Required]
        public int MaKhungGio { get; set; }

        [Required]
        public string MaDV { get; set; } = string.Empty;

        public string? LyDo { get; set; }
    }

    public class DatLichKhamOnlineResultDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? MaPhieuDK { get; set; }
        public int? MaHD { get; set; }
        public string? TenQuay { get; set; }
    }

    public class LichKhamBenhNhanDTO
    {
        public int MaPhieuDK { get; set; }
        public DateTime? NgayDangKy { get; set; }
        public string HinhThucDangKy { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
        public int? MaKhungGio { get; set; }
        public string? TenKhungGio { get; set; }
        public int? MaPhieuKhamBenh { get; set; }
        public int? STT { get; set; }
        public string? TrangThaiKham { get; set; }
        public DateTime? NgayKham { get; set; }
        public string? LyDoDenKham { get; set; }
        public string? TenPhong { get; set; }
        public string? TenKhoa { get; set; }
        public string? TenBacSi { get; set; }
    }

    public class LichSuKhamBenhNhanDTO
    {
        public int MaPhieuKhamBenh { get; set; }
        public DateTime? NgayKham { get; set; }
        public string? LyDoDenKham { get; set; }
        public string? TrieuChung { get; set; }
        public string? KetLuan { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public string? TenPhong { get; set; }
        public string? TenKhoa { get; set; }
        public string? TenBacSi { get; set; }
    }

    public class DonThuocBenhNhanDTO
    {
        public int MaDonThuoc { get; set; }
        public int MaPhieuKhamBenh { get; set; }
        public DateTime? NgayKe { get; set; }
        public string? LoiDanBS { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public DateTime? NgayKham { get; set; }
        public string? TenBacSi { get; set; }
    }

    public class ChiTietDonThuocBenhNhanDTO
    {
        public int MaCTDonThuoc { get; set; }
        public string MaThuoc { get; set; } = string.Empty;
        public string TenThuoc { get; set; } = string.Empty;
        public decimal? SoLuongSang { get; set; }
        public decimal? SoLuongTrua { get; set; }
        public decimal? SoLuongChieu { get; set; }
        public decimal? SoLuongToi { get; set; }
        public int? SoNgayDung { get; set; }
        public int SoLuong { get; set; }
        public string? DonViTinh { get; set; }
        public decimal DonGia { get; set; }
        public string? GhiChu { get; set; }
    }

    public class HoaDonBenhNhanDTO
    {
        public int MaHD { get; set; }
        public int? MaPhieuKhamBenh { get; set; }
        public int? MaPhieuDK { get; set; }
        public DateTime? NgayThanhToan { get; set; }
        public DateTime? NgayKham { get; set; }
        public decimal TongTienGoc { get; set; }
        public decimal TongTienBHYTChiTra { get; set; }
        public decimal TongTienBenhNhanTra { get; set; }
        public string TrangThaiThanhToan { get; set; } = string.Empty;
        public string? HinhThucThanhToan { get; set; }
        public string? GhiChu { get; set; }
    }

    public class HoaDonChiTietBenhNhanDTO
    {
        public HoaDonBenhNhanDTO HoaDon { get; set; } = new();
        public List<ChiTietHoaDonDTO> ChiTiet { get; set; } = new();
    }

    public class TaoThanhToanOnlineDTO
    {
        [Required]
        public int MaHD { get; set; }
        public string? ReturnUrl { get; set; }
    }

    public class TaoThanhToanOnlineResultDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? PaymentUrl { get; set; }
        public string? Provider { get; set; }
        public string? OrderCode { get; set; }
    }
}
