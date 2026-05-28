using System;

namespace QL_KCB.Domain.Entities
{
    public class HoaDon
    {
        public int MaHD { get; set; }
        public string MaBN { get; set; } = string.Empty;
        public int? MaPhieuKhamBenh { get; set; }
        public int? MaPhieuDK { get; set; }
        public DateTime? NgayThanhToan { get; set; }
        public decimal? TongTienGoc { get; set; }
        public decimal? TongTienBHYTChiTra { get; set; }
        public decimal? TongTienBenhNhanTra { get; set; }
        public string? TrangThaiThanhToan { get; set; }
        public string? HinhThucThanhToan { get; set; }
        public string? GhiChu { get; set; }
    }

    public class CT_HoaDon_DV
    {
        public int MaCTHD { get; set; }
        public int MaHD { get; set; }
        public string? MaDV { get; set; }
        public decimal DonGia { get; set; }
        public decimal TongTienGoc { get; set; }
        public decimal? TienBHYTChiTra { get; set; }
        public decimal TienBenhNhanTra { get; set; }
        public string? MaNV_ThuNgan { get; set; }
        public string? TrangThaiThanhToan { get; set; }
    }

    public class CT_HoaDon_Thuoc
    {
        public int MaCTHD { get; set; }
        public int MaHD { get; set; }
        public int? MaDonThuoc { get; set; }
        public decimal SoLuong { get; set; }
        public decimal TongTienGoc { get; set; }
        public decimal? TienBHYTChiTra { get; set; }
        public decimal TienBenhNhanTra { get; set; }
        public string? MaNV_ThuNgan { get; set; }
        public string? TrangThaiThanhToan { get; set; }
    }
}
