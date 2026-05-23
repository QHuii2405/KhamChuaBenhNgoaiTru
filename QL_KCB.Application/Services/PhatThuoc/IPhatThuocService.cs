using System.Threading.Tasks;

namespace QL_KCB.Application.Services.PhatThuoc
{
    public interface IPhatThuocService
    {
        Task<bool> PhatThuocAsync(int maDonThuoc, string maNhanVien);
    }
}
