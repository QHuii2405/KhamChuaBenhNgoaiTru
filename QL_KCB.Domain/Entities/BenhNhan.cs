using System;

namespace QL_KCB.Domain.Entities
{
    public class BenhNhan
    {
        public string MaBN { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string? CCCD { get; set; }
        public string? SDT { get; set; }
        public string? Email { get; set; }
        public DateTime NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string? DiaChi { get; set; }
        public bool BHYT { get; set; }
        public string? SoTheBHYT { get; set; }
        public DateTime? HanSuDungBHYT { get; set; }
        public string? TuyenKham { get; set; }
        public int? MucHuongBHYT { get; set; }
        public int? MaTK { get; set; }
    }
}
