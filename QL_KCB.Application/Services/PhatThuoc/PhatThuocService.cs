using QL_KCB.Domain.Entities;
using QL_KCB.Domain.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services.PhatThuoc
{
    public class PhatThuocService : IPhatThuocService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PhatThuocService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> PhatThuocAsync(int maDonThuoc, string maNhanVien)
        {
            var donThuocRepo = _unitOfWork.Repository<DonThuoc>();
            var ctDonThuocRepo = _unitOfWork.Repository<ChiTietDonThuoc>();
            var phieuPhatRepo = _unitOfWork.Repository<PhieuPhatThuoc>();
            var ctPhieuPhatRepo = _unitOfWork.Repository<CT_PhieuPhat>();

            var donThuoc = await donThuocRepo.GetByIdAsync(maDonThuoc);
            if (donThuoc == null || donThuoc.TrangThai != "Đã thanh toán") return false;

            // Tạo phiếu phát thuốc
            var phieuPhat = new PhieuPhatThuoc
            {
                MaPhieuPhat = "PT" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                MaDonThuoc = maDonThuoc.ToString(),
                MaNV_Phat = maNhanVien,
                NgayPhat = DateTime.Now,
                TrangThai = "Hoàn thành"
            };
            await phieuPhatRepo.AddAsync(phieuPhat);

            var tatCaCT = await ctDonThuocRepo.GetAllAsync();
            var cts = tatCaCT.Where(x => x.MaDonThuoc == maDonThuoc).ToList();

            foreach (var ct in cts)
            {
                await ctPhieuPhatRepo.AddAsync(new CT_PhieuPhat
                {
                    MaCTPhieuPhat = "CT" + Guid.NewGuid().ToString("N").Substring(0, 10),
                    MaPhieuPhat = phieuPhat.MaPhieuPhat,
                    MaThuoc = ct.MaThuoc,
                    MaLo = "L001", // Giả lập trừ kho lô mặc định
                    SoLuongPhat = ct.SoLuong
                });
            }

            donThuoc.TrangThai = "Đã phát thuốc";
            donThuocRepo.Update(donThuoc);

            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
