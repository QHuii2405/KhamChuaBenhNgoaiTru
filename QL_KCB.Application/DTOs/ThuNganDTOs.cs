using System;
using System.ComponentModel.DataAnnotations;

namespace QL_KCB.Application.DTOs
{
    public class ThanhToanDTO
    {
        [Required]
        public int MaPhieuKham { get; set; }

        public string? GhiChu { get; set; }
        public string HinhThucThanhToan { get; set; } = "Tiền mặt";
        public string? MaThuNgan { get; set; }
    }
}
