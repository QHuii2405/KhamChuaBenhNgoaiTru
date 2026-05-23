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

    // Dành cho Danh sách Kiosk/Online đang chờ xử lý
    public class DanhSachChoDTO
    {
        public int MaPhieuDK { get; set; }
        public string HinhThucDangKy { get; set; } = string.Empty;
        public DateTime NgayDangKy { get; set; }
        public string MaBN { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public DateTime? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string? SDT { get; set; }
        public bool CoBHYT { get; set; }
        public string? SoTheBHYT { get; set; }
        public int? MucHuongBHYT { get; set; }
        public string TrangThai { get; set; } = string.Empty;
    }

    // Dành cho form Xác nhận chỉ định dịch vụ
    public class XacNhanDichVuDTO
    {
        [Required]
        public int MaPhieuDK { get; set; }
        [Required]
        public string MaDV { get; set; } = string.Empty;
        [Required]
        public int MaPhong { get; set; }
        public string? LyDo { get; set; }
    }

    public class XacNhanResultDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? MaPhieuKham { get; set; }
        public int? STT { get; set; }
        public string TenPhong { get; set; } = string.Empty;
        public string TenKhoa { get; set; } = string.Empty;
        public bool RequirePayment { get; set; }
    }

    public class DichVuKhamDTO
    {
        public string MaDV { get; set; } = string.Empty;
        public string TenDV { get; set; } = string.Empty;
        public decimal GiaDichVu { get; set; }
        public bool CoBHYT { get; set; }
    }

    public class PhongKhamVangDTO
    {
        public int MaPhong { get; set; }
        public string TenPhong { get; set; } = string.Empty;
        public int SoNguoiCho { get; set; }
    }
}
