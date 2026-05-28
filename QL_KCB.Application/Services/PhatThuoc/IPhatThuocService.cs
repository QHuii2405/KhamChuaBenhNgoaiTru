using QL_KCB.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services.PhatThuoc
{
    public interface IPhatThuocService
    {
        Task<IEnumerable<DonThuocInfoDTO>> GetDanhSachChoPhatAsync(string trangThai);
        Task<ChiTietDonThuocInfoDTO?> GetChiTietDonThuocAsync(int maDonThuoc);
        Task<bool> XacNhanPhatThuocAsync(int maDonThuoc, string maNhanVien);
        Task<IEnumerable<dynamic>> GetLichSuPhatThuocAsync(System.DateTime tuNgay, System.DateTime denNgay);
    }
}
