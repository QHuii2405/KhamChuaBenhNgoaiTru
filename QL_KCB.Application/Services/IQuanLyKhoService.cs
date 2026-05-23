using QL_KCB.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public interface IQuanLyKhoService
    {
        // Tồn kho
        Task<IEnumerable<TonKho>> GetAllTonKhoAsync(int? maKho = null);
        
        // Phiếu nhập
        Task<IEnumerable<PhieuNhap>> GetAllPhieuNhapAsync();
        Task<PhieuNhap?> GetPhieuNhapByIdAsync(int id);
        Task<IEnumerable<CT_PhieuNhap>> GetCTPhieuNhapAsync(int maPhieuNhap);
        Task<bool> DuyetPhieuNhapAsync(int maPhieuNhap, string maNV);
        Task<bool> HuyPhieuNhapAsync(int maPhieuNhap, string maNV);

        // Phiếu chuyển
        Task<IEnumerable<PhieuChuyen>> GetAllPhieuChuyenAsync();
        Task<PhieuChuyen?> GetPhieuChuyenByIdAsync(int id);
        Task<IEnumerable<CT_PhieuChuyen>> GetCTPhieuChuyenAsync(int maPhieuChuyen);
        Task<bool> DuyetPhieuChuyenAsync(int maPhieuChuyen, string maNV);
        Task<bool> HuyPhieuChuyenAsync(int maPhieuChuyen, string maNV);
    }
}
