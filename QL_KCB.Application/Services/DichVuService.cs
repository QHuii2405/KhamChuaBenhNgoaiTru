using QL_KCB.Domain.Entities;
using QL_KCB.Domain.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public class DichVuService : IDichVuService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DichVuService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<DichVu>> GetAllAsync()
        {
            return await _unitOfWork.Repository<DichVu>().GetAllAsync();
        }

        public async Task<DichVu?> GetByIdAsync(string id)
        {
            return await _unitOfWork.Repository<DichVu>().GetByIdAsync(id);
        }

        public async Task CreateAsync(DichVu dichVu)
        {
            await _unitOfWork.Repository<DichVu>().AddAsync(dichVu);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(DichVu dichVu)
        {
            _unitOfWork.Repository<DichVu>().Update(dichVu);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(DichVu dichVu)
        {
            _unitOfWork.Repository<DichVu>().Delete(dichVu);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
