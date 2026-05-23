using System;

namespace QL_KCB.Domain.Entities
{
    public class BienLaiThuTien
    {
        public int MaBienLai { get; set; }
        public int MaPhieuKhamBenh { get; set; }
        public int LoaiBienLai { get; set; }
        public decimal TongTien { get; set; }
        public DateTime? NgayThu { get; set; }
        public string? TrangThai { get; set; }
        public string? MaNV_ThuNgan { get; set; }
    }
}
