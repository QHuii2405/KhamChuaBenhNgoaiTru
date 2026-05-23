using QL_KCB.Application.DTOs;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services.TiepTan
{
    public interface ITiepTanService
    {
        Task<PhieuKhamResultDTO> DangKyKhamAsync(DangKyKhamDTO request);
    }
}
