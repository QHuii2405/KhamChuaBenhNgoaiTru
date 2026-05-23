using QL_KCB.Domain.Entities;
using QL_KCB.Domain.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public class PhongService : IPhongService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PhongService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Phong>> GetAllAsync()
        {
            return await _unitOfWork.Repository<Phong>().GetAllAsync();
        }

        public async Task<Phong?> GetByIdAsync(int id)
        {
            return await _unitOfWork.Repository<Phong>().GetByIdAsync(id);
        }

        public async Task CreateAsync(Phong phong)
        {
            await _unitOfWork.Repository<Phong>().AddAsync(phong);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(Phong phong)
        {
            _unitOfWork.Repository<Phong>().Update(phong);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(Phong phong)
        {
            _unitOfWork.Repository<Phong>().Delete(phong);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
