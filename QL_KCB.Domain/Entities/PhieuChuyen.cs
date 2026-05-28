using System;

namespace QL_KCB.Domain.Entities
{
    public class PhieuChuyen
    {
        public int MaPhieuChuyen { get; set; }
        public int MaKhoXuat { get; set; }
        public int MaKhoNhap { get; set; }
        public string? MaNV { get; set; }
        public DateTime NgayLap { get; set; }
        public string TrangThai { get; set; } = "ChoDuyet"; // ChoDuyet, DaDuyet, DaHuy
        public string? GhiChu { get; set; }
    }

    public class CT_PhieuChuyen
    {
        public int MaCTPC { get; set; }
        public int MaPhieuChuyen { get; set; }
        public string MaThuoc { get; set; } = string.Empty;
        public string MaLo { get; set; } = string.Empty;
        public int SoLuong { get; set; }
    }
}
