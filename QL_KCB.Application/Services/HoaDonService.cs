using QL_KCB.Domain.Entities;
using QL_KCB.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public class HoaDonService : IHoaDonService
    {
        private readonly IUnitOfWork _unitOfWork;

        public HoaDonService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<HoaDon>> GetAllHoaDonAsync()
        {
            var data = await _unitOfWork.Repository<HoaDon>().GetAllAsync();
            return data.OrderByDescending(x => x.NgayThanhToan ?? System.DateTime.MaxValue);
        }

        public async Task<HoaDon?> GetHoaDonByIdAsync(int maHD)
        {
            return await _unitOfWork.Repository<HoaDon>().GetByIdAsync(maHD);
        }

        public async Task<IEnumerable<CT_HoaDon_DV>> GetChiTietDichVuAsync(int maHD)
        {
            return (await _unitOfWork.Repository<CT_HoaDon_DV>().GetAllAsync())
                .Where(x => x.MaHD == maHD);
        }

        public async Task<IEnumerable<CT_HoaDon_Thuoc>> GetChiTietThuocAsync(int maHD)
        {
            return (await _unitOfWork.Repository<CT_HoaDon_Thuoc>().GetAllAsync())
                .Where(x => x.MaHD == maHD);
        }

        public async Task<bool> HuyHoaDonAsync(int maHD, string ghiChu)
        {
            var hd = await GetHoaDonByIdAsync(maHD);
            if (hd == null || hd.TrangThaiThanhToan == "DaHuy") return false;

            hd.TrangThaiThanhToan = "DaHuy";
            hd.GhiChu = string.IsNullOrEmpty(hd.GhiChu) ? ghiChu : hd.GhiChu + " | " + ghiChu;
            
            _unitOfWork.Repository<HoaDon>().Update(hd);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
