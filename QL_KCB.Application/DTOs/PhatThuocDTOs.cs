using System;
using System.Collections.Generic;

namespace QL_KCB.Application.DTOs
{
    public class DonThuocInfoDTO
    {
        public int MaDonThuoc { get; set; }
        public string TenBN { get; set; } = string.Empty;
        public string GioiTinh { get; set; } = string.Empty;
        public int Tuoi { get; set; }
        public string MaBacSi { get; set; } = string.Empty;
        public string TenBacSi { get; set; } = string.Empty;
        public string NgayKeStr { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
        public string TrangThaiThanhToan { get; set; } = string.Empty;
    }

    public class ChiTietDonThuocInfoDTO
    {
        public int MaDonThuoc { get; set; }
        public string TenBN { get; set; } = string.Empty;
        public string GioiTinh { get; set; } = string.Empty;
        public int Tuoi { get; set; }
        public string BHYT { get; set; } = string.Empty;
        public string BacSiKeDon { get; set; } = string.Empty;
        public string LoiDan { get; set; } = string.Empty;
        
        public List<ThuocPhatDTO> DanhSachThuoc { get; set; } = new List<ThuocPhatDTO>();
    }

    public class ThuocPhatDTO
    {
        public int MaCTDonThuoc { get; set; }
        public string MaThuoc { get; set; } = string.Empty;
        public string TenThuoc { get; set; } = string.Empty;
        public string CachDung { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public int SoLuongTonKho { get; set; }
        public string DonViTinh { get; set; } = string.Empty;
    }
}
