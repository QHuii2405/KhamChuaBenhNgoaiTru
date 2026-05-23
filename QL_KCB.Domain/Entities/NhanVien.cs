using System;

namespace QL_KCB.Domain.Entities
{
    public class NhanVien
    {
        public string MaNV { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public DateTime? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string? SDT { get; set; }
        public string? Email { get; set; }
        public string? DiaChi { get; set; }
        public int? MaChucVu { get; set; }
        public bool TrangThai { get; set; }
        public int? MaTK { get; set; }
        public int? MaPhong { get; set; }
        public int? MaKhoa { get; set; }
        public string? HinhAnh { get; set; }
    }
}
