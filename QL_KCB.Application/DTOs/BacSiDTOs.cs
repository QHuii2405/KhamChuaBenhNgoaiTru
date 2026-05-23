using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QL_KCB.Application.DTOs
{
    public class KhamBenhDTO
    {
        [Required]
        public int MaPhieuKham { get; set; }

        [Required(ErrorMessage = "Bác sĩ khám là bắt buộc")]
        public string MaBacSi { get; set; } = string.Empty;

        public string? TrieuChung { get; set; }
        
        [Required(ErrorMessage = "Kết luận là bắt buộc")]
        public string KetLuan { get; set; } = string.Empty;

        public List<ChiTietChanDoanDTO> DanhSachBenh { get; set; } = new List<ChiTietChanDoanDTO>();
        public DonThuocDTO? DonThuoc { get; set; }
    }

    public class ChiTietChanDoanDTO
    {
        public string MaBenh { get; set; } = string.Empty;
        public string LoaiBenh { get; set; } = "Chính"; // Chính / Phụ
        public string? KetLuanChiTiet { get; set; }
    }

    public class DonThuocDTO
    {
        public string? LoiDanBS { get; set; }
        public List<ChiTietDonThuocDTO> ChiTietThuoc { get; set; } = new List<ChiTietDonThuocDTO>();
    }

    public class ChiTietDonThuocDTO
    {
        public string MaThuoc { get; set; } = string.Empty;
        public decimal SoLuongSang { get; set; }
        public decimal SoLuongTrua { get; set; }
        public decimal SoLuongChieu { get; set; }
        public decimal SoLuongToi { get; set; }
        public int SoNgayDung { get; set; }
        public int TongSoLuong { get; set; }
        public string? GhiChu { get; set; }
    }
}
