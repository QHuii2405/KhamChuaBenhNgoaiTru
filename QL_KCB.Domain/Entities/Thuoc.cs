namespace QL_KCB.Domain.Entities
{
    public class DanhMucThuoc
    {
        public string MaDanhMuc { get; set; } = string.Empty;
        public string? TenDanhMuc { get; set; }
        public string? MoTa { get; set; }
    }

    public class DanhMucHoatChat
    {
        public string MaHoatChat { get; set; } = string.Empty;
        public string? TenHoatChat { get; set; }
        public string? MoTa { get; set; }
    }

    public class NhaSanXuat
    {
        public int MaNSX { get; set; }
        public string? TenNSX { get; set; }
        public string? DiaChi { get; set; }
        public string? SDT { get; set; }
        public string? Email { get; set; }
        public string? QuocGia { get; set; }
    }

    public class Thuoc
    {
        public string MaThuoc { get; set; } = string.Empty;
        public string TenThuoc { get; set; } = string.Empty;
        public string? QuyCach { get; set; }
        public string DonViCoBan { get; set; } = string.Empty;
        public string? MaLoaiThuoc { get; set; }
        public string? DuongDung { get; set; }
        public decimal? GiaBan { get; set; }
        public bool CoBHYT { get; set; }
        public int? MaNSX { get; set; }
        public bool? TrangThai { get; set; }
    }

    public class ThanhPhanThuoc
    {
        public string MaThanhPhan { get; set; } = string.Empty;
        public string MaThuoc { get; set; } = string.Empty;
        public string MaHoatChat { get; set; } = string.Empty;
        public string? HamLuong { get; set; }
    }
}
