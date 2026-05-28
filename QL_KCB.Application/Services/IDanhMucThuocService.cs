using QL_KCB.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public interface IDanhMucThuocService
    {
        Task<IEnumerable<DanhMucThuoc>> GetAllAsync();
        Task<DanhMucThuoc?> GetByIdAsync(string id);
        Task CreateAsync(DanhMucThuoc danhMucThuoc);
        Task UpdateAsync(DanhMucThuoc danhMucThuoc);
        Task DeleteAsync(DanhMucThuoc danhMucThuoc);
    }
}
