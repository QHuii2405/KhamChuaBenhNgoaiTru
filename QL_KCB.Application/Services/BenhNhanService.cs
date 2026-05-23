using QL_KCB.Domain.Entities;
using QL_KCB.Domain.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public class BenhNhanService : IBenhNhanService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BenhNhanService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<BenhNhan>> GetAllBenhNhanAsync()
        {
            return await _unitOfWork.BenhNhanRepository.GetAllAsync();
        }

        public async Task<BenhNhan?> GetBenhNhanByIdAsync(string id)
        {
            return await _unitOfWork.BenhNhanRepository.GetByIdAsync(id);
        }

        public async Task CreateBenhNhanAsync(BenhNhan benhNhan)
        {
            await _unitOfWork.BenhNhanRepository.AddAsync(benhNhan);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateBenhNhanAsync(BenhNhan benhNhan)
        {
            _unitOfWork.BenhNhanRepository.Update(benhNhan);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteBenhNhanAsync(BenhNhan benhNhan)
        {
            _unitOfWork.BenhNhanRepository.Delete(benhNhan);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
