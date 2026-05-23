using QL_KCB.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public interface IHoaDonService
    {
        Task<IEnumerable<HoaDon>> GetAllHoaDonAsync();
        Task<HoaDon?> GetHoaDonByIdAsync(int maHD);
        Task<IEnumerable<CT_HoaDon_DV>> GetChiTietDichVuAsync(int maHD);
        Task<IEnumerable<CT_HoaDon_Thuoc>> GetChiTietThuocAsync(int maHD);
        Task<bool> HuyHoaDonAsync(int maHD, string ghiChu);
    }
}
