using QL_KCB.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services.BacSi
{
    public interface IBacSiService
    {
        Task<IEnumerable<PhieuKhamBenhInfoDTO>> GetDanhSachPhieuKhamAsync(string maBS, string trangThai);
        Task<ThongTinChiTietKhamDTO?> GetThongTinChiTietAsync(int maPhieu);
        Task<PhieuKhamBenhInfoDTO?> TiepNhanAsync(int maPhieu, string maBS);
        Task<bool> LuuKhamBenhAsync(KhamBenhViewModelDTO model, string maBS);
        Task<IEnumerable<dynamic>> GetDanhSachBenhNhanAsync();
        Task<IEnumerable<dynamic>> GetLichSuKhamToanDienAsync(string maBN);
        Task<IEnumerable<dynamic>> GetKetQuaCLSAsync(string maPhieu);
    }
}
