using QL_KCB.Domain.Entities;
using QL_KCB.Domain.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public class DanhMucThuocService : IDanhMucThuocService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DanhMucThuocService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<DanhMucThuoc>> GetAllAsync()
        {
            return await _unitOfWork.Repository<DanhMucThuoc>().GetAllAsync();
        }

        public async Task<DanhMucThuoc?> GetByIdAsync(string id)
        {
            return await _unitOfWork.Repository<DanhMucThuoc>().GetByIdAsync(id);
        }

        public async Task CreateAsync(DanhMucThuoc danhMucThuoc)
        {
            await _unitOfWork.Repository<DanhMucThuoc>().AddAsync(danhMucThuoc);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(DanhMucThuoc danhMucThuoc)
        {
            _unitOfWork.Repository<DanhMucThuoc>().Update(danhMucThuoc);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(DanhMucThuoc danhMucThuoc)
        {
            _unitOfWork.Repository<DanhMucThuoc>().Delete(danhMucThuoc);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
