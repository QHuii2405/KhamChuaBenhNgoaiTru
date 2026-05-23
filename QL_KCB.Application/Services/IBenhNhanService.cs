using QL_KCB.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public interface IBenhNhanService
    {
        Task<IEnumerable<BenhNhan>> GetAllBenhNhanAsync();
        Task<BenhNhan?> GetBenhNhanByIdAsync(string id);
        Task CreateBenhNhanAsync(BenhNhan benhNhan);
        Task UpdateBenhNhanAsync(BenhNhan benhNhan);
        Task DeleteBenhNhanAsync(BenhNhan benhNhan);
    }
}
