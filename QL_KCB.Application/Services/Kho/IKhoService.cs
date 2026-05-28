using QL_KCB.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services.Kho
{
    public interface IKhoService
    {
        Task<IEnumerable<TonKhoDTO>> GetDanhSachTonKhoAsync();
        Task<IEnumerable<PhieuNhapDTO>> GetDanhSachPhieuNhapAsync();
        Task<bool> TaoPhieuNhapAsync(TaoPhieuNhapRequest request, string maNhanVienLap);
        
        Task<IEnumerable<PhieuChuyenDTO>> GetDanhSachPhieuChuyenAsync();
        Task<bool> TaoPhieuChuyenAsync(TaoPhieuChuyenRequest request, string maNhanVienLap);
    }
}
