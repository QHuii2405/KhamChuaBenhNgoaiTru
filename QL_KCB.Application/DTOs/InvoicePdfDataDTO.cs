using System;
using System.Collections.Generic;

namespace QL_KCB.Application.DTOs
{
    public class InvoicePdfDataDTO
    {
        public string MaHD { get; set; }
        public string MaBN { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public string HinhThucThanhToan { get; set; }
        public DateTime NgayThanhToan { get; set; }
        public List<InvoicePdfItemDTO> Items { get; set; } = new List<InvoicePdfItemDTO>();
    }

    public class InvoicePdfItemDTO
    {
        public string Ten { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal TongTienGoc { get; set; }
        public decimal TienBHYTChiTra { get; set; }
        public decimal TienBenhNhanTra { get; set; }
    }
}
