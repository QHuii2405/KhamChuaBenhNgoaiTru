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

    public class DangKyKhamTuTheDTO
    {
        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        public string HoTen { get; set; } = string.Empty;
        public string? CCCD { get; set; }
        public string? SDT { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string? DiaChi { get; set; }
        public bool BHYT { get; set; }
        public string? SoTheBHYT { get; set; }
        public DateTime? HanSuDungBHYT { get; set; }
        public int? MucHuongBHYT { get; set; }
        public string? TuyenKham { get; set; }
        public string LoaiThe { get; set; } = "CCCD";
    }

    public class PhieuKhamResultDTO
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public int MaPhieuKham { get; set; }
        public int SoThuTu { get; set; }
    }

    public class KioskDangKyResultDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int MaPhieuDK { get; set; }
        public string MaBN { get; set; } = string.Empty;
        public string TenBN { get; set; } = string.Empty;
        public int STT { get; set; }
        public string TenPhong { get; set; } = string.Empty;
    }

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

    public class LichSuTiepNhanDTO
    {
        public int MaPhieuDK { get; set; }
        public int? MaPhieuKhamBenh { get; set; }
        public string HinhThucDangKy { get; set; } = string.Empty;
        public DateTime NgayDangKy { get; set; }
        public DateTime? NgayKham { get; set; }
        public string MaBN { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public bool CoBHYT { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public string TenPhong { get; set; } = string.Empty;
        public string TenKhoa { get; set; } = string.Empty;
        public int? STT { get; set; }
    }
}
