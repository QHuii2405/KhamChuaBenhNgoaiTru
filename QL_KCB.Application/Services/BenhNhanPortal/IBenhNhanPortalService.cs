using QL_KCB.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services.BenhNhanPortal
{
    public interface IBenhNhanPortalService
    {
        Task<DashboardBenhNhanDTO> GetDashboardAsync(string maBN);
        Task<BenhNhanProfileDTO?> GetProfileAsync(string maBN);
        Task<bool> UpdateProfileAsync(string maBN, BenhNhanProfileDTO request);
        Task<IEnumerable<KhungGioBenhNhanDTO>> GetKhungGioAsync(DateTime ngayKham);
        Task<IEnumerable<DichVuKhamDTO>> GetDichVuKhamAsync();
        Task<DatLichKhamOnlineResultDTO> DatLichKhamAsync(string maBN, DatLichKhamOnlineDTO request);
        Task<ThanhToanResultDTO> HuyLichAsync(string maBN, int maPhieuDK);
        Task<IEnumerable<LichKhamBenhNhanDTO>> GetLichKhamAsync(string maBN);
        Task<IEnumerable<LichSuKhamBenhNhanDTO>> GetLichSuKhamAsync(string maBN);
        Task<IEnumerable<DonThuocBenhNhanDTO>> GetDonThuocAsync(string maBN);
        Task<IEnumerable<ChiTietDonThuocBenhNhanDTO>> GetChiTietDonThuocAsync(string maBN, int maDonThuoc);
        Task<IEnumerable<HoaDonBenhNhanDTO>> GetHoaDonAsync(string maBN);
        Task<HoaDonChiTietBenhNhanDTO?> GetChiTietHoaDonAsync(string maBN, int maHD);
        Task<string?> GetMaBenhNhanTheoHoaDonAsync(int maHD);
        Task<HoaDonBenhNhanDTO?> GetHoaDonChoThanhToanAsync(string maBN, int maHD);
        Task<ThanhToanResultDTO> XacNhanThanhToanOnlineAsync(string maBN, int maHD, string phuongThuc);
    }
}
