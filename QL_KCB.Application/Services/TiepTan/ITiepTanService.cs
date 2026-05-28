using QL_KCB.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services.TiepTan
{
    public interface ITiepTanService
    {
        Task<PhieuKhamResultDTO> DangKyKhamAsync(DangKyKhamDTO request);
        Task<KioskDangKyResultDTO> DangKyKhamTuTheAsync(DangKyKhamTuTheDTO request);
        Task<KioskDangKyResultDTO> TaoBenhNhanFakeAsync();
        Task<IEnumerable<DanhSachChoDTO>> GetDanhSachChoXacNhanAsync(DateTime tuNgay, DateTime denNgay);
        Task<IEnumerable<DichVuKhamDTO>> GetDanhSachDichVuKhamAsync();
        Task<IEnumerable<PhongKhamVangDTO>> GetPhongKhamVangNhatAsync(string maDV);
        Task<XacNhanResultDTO> XacNhanDichVuKhamAsync(XacNhanDichVuDTO request);
        Task<IEnumerable<LichSuTiepNhanDTO>> GetLichSuTiepNhanAsync(DateTime tuNgay, DateTime denNgay);
    }
}
