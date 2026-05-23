using QL_KCB.Domain.Entities;
using QL_KCB.Domain.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public class KhoaService : IKhoaService
    {
        private readonly IUnitOfWork _unitOfWork;

        public KhoaService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Khoa>> GetAllAsync()
        {
            return await _unitOfWork.Repository<Khoa>().GetAllAsync();
        }

        public async Task<Khoa?> GetByIdAsync(int id)
        {
            return await _unitOfWork.Repository<Khoa>().GetByIdAsync(id);
        }

        public async Task CreateAsync(Khoa khoa)
        {
            await _unitOfWork.Repository<Khoa>().AddAsync(khoa);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(Khoa khoa)
        {
            _unitOfWork.Repository<Khoa>().Update(khoa);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(Khoa khoa)
        {
            _unitOfWork.Repository<Khoa>().Delete(khoa);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
