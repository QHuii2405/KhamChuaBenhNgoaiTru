using System;
using System.ComponentModel.DataAnnotations;

namespace QL_KCB.Application.DTOs
{
    public class DangKyKhamDTO
    {
        [Required(ErrorMessage = "Mã bệnh nhân là bắt buộc")]
        public string MaBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn phòng khám")]
        public int MaPhong { get; set; }

        public string? LyDoKham { get; set; }
        public string? HinhThucDangKy { get; set; }
        public int? MaKhungGio { get; set; }
    }

    public class PhieuKhamResultDTO
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public int MaPhieuKham { get; set; }
        public int SoThuTu { get; set; }
    }
}
