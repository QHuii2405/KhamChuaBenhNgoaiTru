using QL_KCB.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public interface IKhoaService
    {
        Task<IEnumerable<Khoa>> GetAllAsync();
        Task<Khoa?> GetByIdAsync(int id);
        Task CreateAsync(Khoa khoa);
        Task UpdateAsync(Khoa khoa);
        Task DeleteAsync(Khoa khoa);
    }
}
