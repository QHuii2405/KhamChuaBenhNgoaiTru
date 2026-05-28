using System;
using System.Collections.Generic;

namespace QL_KCB.Application.DTOs
{
    public class KhamBenhDTO
    {
        public int MaPhieuKham { get; set; }
        public string? MaBacSi { get; set; }
        public string? TrieuChung { get; set; }
        public string? KetLuan { get; set; }
        
        public List<ChanDoanBenhDTO>? DanhSachBenh { get; set; }
        public DonThuocDTO? DonThuoc { get; set; }
    }

    public class ChanDoanBenhDTO
    {
        public string MaBenh { get; set; } = string.Empty;
        public string LoaiBenh { get; set; } = string.Empty;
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

    // ==========================================
    // DTOs MỚI CHO EPIC 6
    // ==========================================

    public class PhieuKhamBenhInfoDTO
    {
        public int MaPhieuKhamBenh { get; set; }
        public string MaBN { get; set; } = string.Empty;
        public int STT { get; set; }
        public string? LyDoDenKham { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public string TenBN { get; set; } = string.Empty;
        public string? GioiTinh { get; set; }
        public int Tuoi { get; set; }
    }

    public class ThongTinChiTietKhamDTO
    {
        public int MaPhieuKhamBenh { get; set; }
        public string MaBN { get; set; } = string.Empty;
        public string TenBN { get; set; } = string.Empty;
        public string? GioiTinh { get; set; }
        public string NgaySinhStr { get; set; } = string.Empty;
        public int Tuoi { get; set; }
        public string DiaChi { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string CCCD { get; set; } = string.Empty;
        public bool BHYT { get; set; }
        public string SoTheBHYT { get; set; } = string.Empty;
        public string HanSuDungBHYTStr { get; set; } = string.Empty;
        public decimal MucHuongBHYT { get; set; }
        
        public string? LyDoDenKham { get; set; }
        public string? TrieuChung { get; set; }
        public string? KetLuan { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public string TenBS { get; set; } = string.Empty;
        public bool DaThanhToanKham { get; set; }
        public decimal PhiKham { get; set; }
        
        // Sinh hiệu
        public decimal? ChieuCao { get; set; }
        public decimal? CanNang { get; set; }
        public decimal? NhietDo { get; set; }
        public int? HuyetApTamThu { get; set; }
        public int? HuyetApTamTruong { get; set; }
        public int? Mach { get; set; }
        public int? NhipTho { get; set; }
        public decimal? SpO2 { get; set; }
        
        public string? DanDo { get; set; }
        public string NgayTaiKhamStr { get; set; } = string.Empty;

        // Lịch sử
        public List<object> DanhSachBenh { get; set; } = new List<object>();
        public List<object> DanhSachThuoc { get; set; } = new List<object>();
        public List<object> DanhSachDichVu { get; set; } = new List<object>();
        public List<KetQuaCLSDTO> KetQuaCLS { get; set; } = new List<KetQuaCLSDTO>();
    }

    public class KetQuaCLSDTO
    {
        public string MaKetQua { get; set; } = string.Empty;
        public string MaDV { get; set; } = string.Empty;
        public string TenDV { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
        public string NoiDungKetQua { get; set; } = string.Empty;
        public string FileKetQua { get; set; } = string.Empty;
        public string NguoiThucHien { get; set; } = string.Empty;
        public string NgayThucHienStr { get; set; } = string.Empty;
    }

    public class KhamBenhViewModelDTO
    {
        public int MaPhieuKhamBenh { get; set; }
        
        // Sinh Hiệu
        public decimal? ChieuCao { get; set; }
        public decimal? CanNang { get; set; }
        public decimal? NhietDo { get; set; }
        public int? HuyetApTamThu { get; set; }
        public int? HuyetApTamTruong { get; set; }
        public int? Mach { get; set; }
        public int? NhipTho { get; set; }
        public decimal? SpO2 { get; set; }

        public string? TrieuChung { get; set; }
        public string? KetLuan { get; set; }
        public List<string>? DanhSachMaBenh { get; set; }
        public string? DanDo { get; set; }
        public DateTime? NgayTaiKham { get; set; }

        // Nhánh 1: Cận lâm sàng
        public bool YeuCauCanLamSang { get; set; }
        public List<ChiDinhViewModelDTO>? ChiDinhs { get; set; }

        // Nhánh 2: Kê thuốc
        public List<DonThuocViewModelDTO>? DonThuoc { get; set; }
    }

    public class ChiDinhViewModelDTO
    {
        public string MaDV { get; set; } = string.Empty;
        public int MaPhong { get; set; } // Sẽ tự động tìm nếu Frontend k gửi
    }

    public class DonThuocViewModelDTO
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
