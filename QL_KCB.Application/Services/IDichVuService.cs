using QL_KCB.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public interface IDichVuService
    {
        Task<IEnumerable<DichVu>> GetAllAsync();
        Task<DichVu?> GetByIdAsync(string id);
        Task CreateAsync(DichVu dichVu);
        Task UpdateAsync(DichVu dichVu);
        Task DeleteAsync(DichVu dichVu);
    }
}
