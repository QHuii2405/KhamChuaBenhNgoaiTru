using System;
using System.Collections.Generic;

namespace QL_KCB.Application.DTOs
{
    public class TonKhoDTO
    {
        public int MaTonKho { get; set; }
        public int MaKho { get; set; }
        public string TenKho { get; set; } = string.Empty;
        public string MaThuoc { get; set; } = string.Empty;
        public string TenThuoc { get; set; } = string.Empty;
        public string DonViTinh { get; set; } = string.Empty;
        public string MaLo { get; set; } = string.Empty;
        public string HanSuDungStr { get; set; } = string.Empty;
        public int SoLuongTon { get; set; }
        public decimal GiaNhap { get; set; }
    }

    public class PhieuNhapDTO
    {
        public int MaPhieuNhap { get; set; }
        public string NguoiLap { get; set; } = string.Empty;
        public string NhaCungCap { get; set; } = string.Empty;
        public string NgayLapStr { get; set; } = string.Empty;
        public decimal TongTienNhap { get; set; }
        public string TrangThai { get; set; } = string.Empty;
    }

    public class ChiTietPhieuNhapDTO
    {
        public string MaThuoc { get; set; } = string.Empty;
        public string TenThuoc { get; set; } = string.Empty;
        public string MaLo { get; set; } = string.Empty;
        public DateTime HanSuDung { get; set; }
        public int SoLuongNhap { get; set; }
        public decimal DonGiaNhap { get; set; }
    }

    public class TaoPhieuNhapRequest
    {
        public int MaNSX { get; set; }
        public string GhiChu { get; set; } = string.Empty;
        public List<ChiTietPhieuNhapDTO> ChiTiet { get; set; } = new List<ChiTietPhieuNhapDTO>();
    }

    public class PhieuChuyenDTO
    {
        public int MaPhieuChuyen { get; set; }
        public string KhoNguon { get; set; } = string.Empty;
        public string KhoDich { get; set; } = string.Empty;
        public string NguoiLap { get; set; } = string.Empty;
        public string NgayLapStr { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
    }

    public class ChiTietPhieuChuyenDTO
    {
        public string MaThuoc { get; set; } = string.Empty;
        public string MaLo { get; set; } = string.Empty;
        public int SoLuongChuyen { get; set; }
    }

    public class TaoPhieuChuyenRequest
    {
        public int MaKhoNguon { get; set; }
        public int MaKhoDich { get; set; }
        public string GhiChu { get; set; } = string.Empty;
        public List<ChiTietPhieuChuyenDTO> ChiTiet { get; set; } = new List<ChiTietPhieuChuyenDTO>();
    }
}
