using System;

namespace QL_KCB.Domain.Entities
{
    public class PhieuPhatThuoc
    {
        public string MaPhieuPhat { get; set; } = string.Empty;
        public string MaDonThuoc { get; set; } = string.Empty;
        public string? MaNV_Phat { get; set; }
        public string? MaHD { get; set; }
        public int? MaPhong { get; set; }
        public DateTime? NgayPhat { get; set; }
        public string? TrangThai { get; set; }
        public string? GhiChu { get; set; }
    }

    public class CT_PhieuPhat
    {
        public string MaCTPhieuPhat { get; set; } = string.Empty;
        public string MaPhieuPhat { get; set; } = string.Empty;
        public string MaThuoc { get; set; } = string.Empty;
        public string MaLo { get; set; } = string.Empty;
        public int SoLuongPhat { get; set; }
        public string? GhiChu { get; set; }
    }
}
