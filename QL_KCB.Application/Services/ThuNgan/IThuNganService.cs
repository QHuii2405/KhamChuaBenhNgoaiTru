using QL_KCB.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services.ThuNgan
{
    public interface IThuNganService
    {
        Task<int> ThanhToanToanBoAsync(ThanhToanDTO request);
        Task<IEnumerable<HoaDonNoDTO>> GetDanhSachChoThuTienAsync();
        Task<IEnumerable<ChiTietHoaDonDTO>> GetChiTietHoaDonAsync(int maHD);
        Task<ThanhToanResultDTO> XacNhanThuTienAsync(XacNhanThanhToanDTO request);
        Task<IEnumerable<LichSuThuTienDTO>> GetLichSuThuTienAsync(DateTime tuNgay, DateTime denNgay);
        Task<string> GenerateInvoicePdfAsync(int maHD);
    }
}
