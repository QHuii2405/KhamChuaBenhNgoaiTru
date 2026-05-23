using QL_KCB.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services.TiepTan
{
    public interface ITiepTanService
    {
        Task<PhieuKhamResultDTO> DangKyKhamAsync(DangKyKhamDTO request);
        
        // CÁC HÀM MỚI CHO EPIC 4
        Task<IEnumerable<DanhSachChoDTO>> GetDanhSachChoXacNhanAsync(DateTime tuNgay, DateTime denNgay);
        Task<IEnumerable<DichVuKhamDTO>> GetDanhSachDichVuKhamAsync();
        Task<IEnumerable<PhongKhamVangDTO>> GetPhongKhamVangNhatAsync(string maDV);
        Task<XacNhanResultDTO> XacNhanDichVuKhamAsync(XacNhanDichVuDTO request);
    }
}
