namespace QL_KCB.Domain.Entities
{
    public class Phong
    {
        public int MaPhong { get; set; }
        public string TenPhong { get; set; } = string.Empty;
        public int? MaLoaiPhong { get; set; }
        public bool TrangThai { get; set; }
        public int? MaKhoa { get; set; }
    }
    
    public class DanhMucLoaiPhong
    {
        public int MaLoaiPhong { get; set; }
        public string TenLoaiPhong { get; set; } = string.Empty;
    }
}
