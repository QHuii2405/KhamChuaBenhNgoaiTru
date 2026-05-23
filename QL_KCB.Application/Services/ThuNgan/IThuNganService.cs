using QL_KCB.Application.DTOs;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services.ThuNgan
{
    public interface IThuNganService
    {
        Task<int> ThanhToanToanBoAsync(ThanhToanDTO request);
    }
}
