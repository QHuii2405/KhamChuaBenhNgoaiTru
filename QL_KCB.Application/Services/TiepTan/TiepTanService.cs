using QL_KCB.Application.DTOs;
using QL_KCB.Domain.Entities;
using QL_KCB.Domain.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services.TiepTan
{
    public class TiepTanService : ITiepTanService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TiepTanService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PhieuKhamResultDTO> DangKyKhamAsync(DangKyKhamDTO request)
        {
            var benhNhanRepo = _unitOfWork.Repository<BenhNhan>();
            var phieuKhamRepo = _unitOfWork.Repository<PhieuKhamBenh>();
            var phieuDKRepo = _unitOfWork.Repository<PhieuDangKy>();

            // 1. Kiểm tra bệnh nhân tồn tại
            var benhNhan = await benhNhanRepo.GetByIdAsync(request.MaBN);
            if (benhNhan == null)
            {
                return new PhieuKhamResultDTO { Success = false, Message = "Không tìm thấy thông tin Bệnh nhân" };
            }

            // 2. Tạo Phiếu Đăng Ký
            var phieuDk = new PhieuDangKy
            {
                MaKH = request.MaBN,
                NgayDangKy = DateTime.Now,
                HinhThucDangKy = request.HinhThucDangKy ?? "Trực tiếp",
                TrangThai = "Đã tiếp nhận",
                MaPhong = request.MaPhong,
                MaKhungGio = request.MaKhungGio
            };
            await phieuDKRepo.AddAsync(phieuDk);
            await _unitOfWork.SaveChangesAsync(); // Save to get ID

            // 3. Tính số thứ tự (STT) trong ngày cho phòng này
            var today = DateTime.Today;
            var dsPhieuHomNay = await phieuKhamRepo.GetAllAsync();
            var stt = dsPhieuHomNay
                .Where(x => x.MaPhong == request.MaPhong && x.NgayLap >= today)
                .Count() + 1;

            // 4. Tạo Phiếu Khám Bệnh
            var phieuKham = new PhieuKhamBenh
            {
                MaPhieuDK = phieuDk.MaPhieuDK,
                MaBN = request.MaBN,
                MaPhong = request.MaPhong,
                STT = stt,
                LyDoDenKham = request.LyDoKham,
                NgayLap = DateTime.Now,
                TrangThai = "Chờ khám"
            };

            await phieuKhamRepo.AddAsync(phieuKham);
            await _unitOfWork.SaveChangesAsync();

            return new PhieuKhamResultDTO
            {
                Success = true,
                Message = "Đăng ký khám thành công",
                MaPhieuKham = phieuKham.MaPhieuKhamBenh,
                SoThuTu = stt
            };
        }
    }
}
