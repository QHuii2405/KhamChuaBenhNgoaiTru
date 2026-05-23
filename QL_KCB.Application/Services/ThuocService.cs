using QL_KCB.Domain.Entities;
using QL_KCB.Domain.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public class ThuocService : IThuocService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ThuocService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Thuoc>> GetAllAsync()
        {
            return await _unitOfWork.Repository<Thuoc>().GetAllAsync();
        }

        public async Task<Thuoc?> GetByIdAsync(string id)
        {
            return await _unitOfWork.Repository<Thuoc>().GetByIdAsync(id);
        }

        public async Task CreateAsync(Thuoc thuoc)
        {
            await _unitOfWork.Repository<Thuoc>().AddAsync(thuoc);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(Thuoc thuoc)
        {
            _unitOfWork.Repository<Thuoc>().Update(thuoc);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(Thuoc thuoc)
        {
            _unitOfWork.Repository<Thuoc>().Delete(thuoc);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
