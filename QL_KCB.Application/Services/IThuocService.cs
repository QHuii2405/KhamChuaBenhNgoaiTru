using QL_KCB.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public interface IThuocService
    {
        Task<IEnumerable<Thuoc>> GetAllAsync();
        Task<Thuoc?> GetByIdAsync(string id);
        Task CreateAsync(Thuoc thuoc);
        Task UpdateAsync(Thuoc thuoc);
        Task DeleteAsync(Thuoc thuoc);
    }
}
