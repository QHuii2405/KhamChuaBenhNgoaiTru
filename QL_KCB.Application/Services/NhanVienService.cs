using QL_KCB.Domain.Entities;
using QL_KCB.Domain.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public class NhanVienService : INhanVienService
    {
        private readonly IUnitOfWork _unitOfWork;

        public NhanVienService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<NhanVien>> GetAllAsync()
        {
            return await _unitOfWork.Repository<NhanVien>().GetAllAsync();
        }

        public async Task<NhanVien?> GetByIdAsync(string id)
        {
            return await _unitOfWork.Repository<NhanVien>().GetByIdAsync(id);
        }

        public async Task CreateAsync(NhanVien nhanVien)
        {
            await _unitOfWork.Repository<NhanVien>().AddAsync(nhanVien);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(NhanVien nhanVien)
        {
            _unitOfWork.Repository<NhanVien>().Update(nhanVien);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(NhanVien nhanVien)
        {
            _unitOfWork.Repository<NhanVien>().Delete(nhanVien);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
