using QL_KCB.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public interface IPhongService
    {
        Task<IEnumerable<Phong>> GetAllAsync();
        Task<Phong?> GetByIdAsync(int id);
        Task CreateAsync(Phong phong);
        Task UpdateAsync(Phong phong);
        Task DeleteAsync(Phong phong);
    }
}
