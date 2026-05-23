using System;

namespace QL_KCB.Domain.Entities
{
    public class DonThuoc
    {
        public int MaDonThuoc { get; set; }
        public int MaPhieuKhamBenh { get; set; }
        public DateTime? NgayKe { get; set; }
        public string? LoiDanBS { get; set; }
        public string? TrangThai { get; set; }
    }

    public class ChiTietDonThuoc
    {
        public int MaCTDonThuoc { get; set; }
        public int MaDonThuoc { get; set; }
        public string MaThuoc { get; set; } = string.Empty;
        public decimal? SoLuongSang { get; set; }
        public decimal? SoLuongTrua { get; set; }
        public decimal? SoLuongChieu { get; set; }
        public decimal? SoLuongToi { get; set; }
        public int? SoNgayDung { get; set; }
        public int SoLuong { get; set; }
        public string? DonViTinh { get; set; }
        public decimal? DonGia { get; set; }
        public string? GhiChu { get; set; }
    }
}
