using System;

namespace QL_KCB.Domain.Entities
{
    public class DanhMucKhungGio
    {
        public int MaKhungGio { get; set; }
        public string TenKhungGio { get; set; } = string.Empty;
        public int GioiHanSoNguoi { get; set; }
        public bool? TrangThai { get; set; }
    }

    public class PhieuDangKy
    {
        public int MaPhieuDK { get; set; }
        public string MaKH { get; set; } = string.Empty;
        public DateTime? NgayDangKy { get; set; }
        public int? STT { get; set; }
        public string? HinhThucDangKy { get; set; }
        public string? TrangThai { get; set; }
        public int? MaPhong { get; set; }
        public int? MaKhungGio { get; set; }
    }
}
