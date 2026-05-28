using System;

namespace QL_KCB.Domain.Entities
{
    public class Kho
    {
        public int MaKho { get; set; }
        public string TenKho { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
    }

    public class TonKho
    {
        public int MaTonKho { get; set; }
        public int MaKho { get; set; }
        public string MaThuoc { get; set; } = string.Empty;
        public string MaLo { get; set; } = string.Empty;
        public DateTime HanSuDung { get; set; }
        public DateTime? NgaySanXuat { get; set; }
        public decimal? GiaNhap { get; set; }
        public int SoLuongTon { get; set; }
        public DateTime? NgayCapNhat { get; set; }
    }

    public class PhieuNhap
    {
        public int MaPhieuNhap { get; set; }
        public string MaNV_LapPhieu { get; set; } = string.Empty;
        public int MaNSX { get; set; }
        public DateTime? NgayLap { get; set; }
        public decimal? TongTienNhap { get; set; }
        public string? TrangThai { get; set; }
        public string? GhiChu { get; set; }
        public string? MaNV_Duyet { get; set; }
        public DateTime? NgayDuyet { get; set; }
    }

    public class CT_PhieuNhap
    {
        public int MaCTPN { get; set; }
        public int MaPhieuNhap { get; set; }
        public string MaThuoc { get; set; } = string.Empty;
        public string MaLo { get; set; } = string.Empty;
        public DateTime? NgaySanXuat { get; set; }
        public DateTime HanSuDung { get; set; }
        public int SoLuongNhap { get; set; }
        public decimal DonGiaNhap { get; set; }
        public decimal ThanhTien { get; set; }
    }
}
