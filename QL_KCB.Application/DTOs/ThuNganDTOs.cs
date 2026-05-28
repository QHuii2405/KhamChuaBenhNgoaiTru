using System;

namespace QL_KCB.Application.DTOs
{
    public class ThanhToanDTO
    {
        public int MaPhieuKham { get; set; }
        public string? HinhThucThanhToan { get; set; }
        public string? GhiChu { get; set; }
        public string? MaThuNgan { get; set; }
    }

    public class HoaDonNoDTO
    {
        public int MaHD { get; set; }
        public string MaBN { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public int? MaPhieuKhamBenh { get; set; }
        public DateTime NgayHienThi { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public decimal TongTienBenhNhanTra { get; set; }
        public string? GhiChu { get; set; }
    }

    public class ChiTietHoaDonDTO
    {
        public int MaCTHD { get; set; }
        public string LoaiItem { get; set; } = string.Empty;
        public string MaItem { get; set; } = string.Empty;
        public string TenDV { get; set; } = string.Empty;
        public decimal DonGia { get; set; }
        public decimal TongTienGoc { get; set; }
        public decimal TienBHYTChiTra { get; set; }
        public decimal TienBenhNhanTra { get; set; }
        public string TrangThaiThanhToan { get; set; } = string.Empty;
        public int SoLuong { get; set; }
    }

    public class XacNhanThanhToanDTO
    {
        public int MaHD { get; set; }
        public string PhuongThucTT { get; set; } = string.Empty;
    }

    public class ThanhToanResultDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class LichSuThuTienDTO
    {
        public int MaHD { get; set; }
        public string MaBN { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string? SDT { get; set; }
        public int? MaPhieuKhamBenh { get; set; }
        public DateTime? NgayThanhToan { get; set; }
        public decimal TongTienGoc { get; set; }
        public decimal TongTienBHYTChiTra { get; set; }
        public decimal TongTienBenhNhanTra { get; set; }
        public string TrangThaiThanhToan { get; set; } = string.Empty;
        public string? HinhThucThanhToan { get; set; }
        public string? GhiChu { get; set; }
    }
}
