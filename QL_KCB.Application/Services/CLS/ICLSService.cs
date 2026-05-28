using QL_KCB.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services.CLS
{
    public interface ICLSService
    {
        Task<IEnumerable<PhieuChiDinhInfoDTO>> GetDanhSachPhieuCLSAsync(int maPhong, string trangThai);
        Task<ChiTietChiDinhInfoDTO?> GetChiTietPhieuCLSAsync(int maPhieuChiDinh);
        Task<bool> XacNhanKetQuaAsync(XacNhanKetQuaDTO dto);
    }
}
