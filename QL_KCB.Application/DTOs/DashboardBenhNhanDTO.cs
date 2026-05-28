using System.Collections.Generic;

namespace QL_KCB.Application.DTOs
{
    public class DashboardBenhNhanDTO
    {
        public int TongLichKham { get; set; }
        public int LichChoXuLy { get; set; }
        public int HoaDonChuaThanhToan { get; set; }
        public decimal TongTienNo { get; set; }
        public decimal TongTienDaChi { get; set; }
        public IEnumerable<LichKhamBenhNhanDTO> LichKhamSapToi { get; set; } = new List<LichKhamBenhNhanDTO>();
    }
}
