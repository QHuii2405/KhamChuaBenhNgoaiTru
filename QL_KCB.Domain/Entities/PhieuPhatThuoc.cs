using System;

namespace QL_KCB.Domain.Entities
{
    public class PhieuPhatThuoc
    {
        public int MaPhieuPhat { get; set; }
        public int MaDonThuoc { get; set; }
        public string? MaNV_Phat { get; set; }
        public int? MaHD { get; set; }
        public int? MaPhong { get; set; }
        public DateTime? NgayPhat { get; set; }
        public string? TrangThai { get; set; }
        public string? GhiChu { get; set; }
    }

    public class CT_PhieuPhat
    {
        public int MaCTPhieuPhat { get; set; }
        public int MaPhieuPhat { get; set; }
        public string MaThuoc { get; set; } = string.Empty;
        public string MaLo { get; set; } = string.Empty;
        public int SoLuongPhat { get; set; }
        public string? GhiChu { get; set; }
    }
}
