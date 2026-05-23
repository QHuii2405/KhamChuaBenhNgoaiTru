using QL_KCB.Application.DTOs;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services.BacSi
{
    public interface IBacSiService
    {
        Task<bool> LuuKetQuaKhamAsync(KhamBenhDTO request);
    }
}
