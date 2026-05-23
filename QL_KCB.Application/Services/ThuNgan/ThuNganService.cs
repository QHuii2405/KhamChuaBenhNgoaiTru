using QL_KCB.Application.DTOs;
using QL_KCB.Domain.Entities;
using QL_KCB.Domain.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services.ThuNgan
{
    public class ThuNganService : IThuNganService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ThuNganService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> ThanhToanToanBoAsync(ThanhToanDTO request)
        {
            var phieuKhamRepo = _unitOfWork.Repository<PhieuKhamBenh>();
            var donThuocRepo = _unitOfWork.Repository<DonThuoc>();
            var ctDonThuocRepo = _unitOfWork.Repository<ChiTietDonThuoc>();
            var hoaDonRepo = _unitOfWork.Repository<HoaDon>();
            var ctHoaDonThuocRepo = _unitOfWork.Repository<CT_HoaDon_Thuoc>();

            var phieuKham = await phieuKhamRepo.GetByIdAsync(request.MaPhieuKham);
            if (phieuKham == null) return 0;

            // Tính tiền đơn thuốc
            var tatCaDonThuoc = (await donThuocRepo.GetAllAsync())
                .Where(x => x.MaPhieuKhamBenh == request.MaPhieuKham && x.TrangThai == "Chưa thanh toán").ToList();

            decimal tongTienGocThuoc = 0;
            var chiTietTatCaDonThuoc = await ctDonThuocRepo.GetAllAsync();

            var hoaDon = new HoaDon
            {
                MaBN = phieuKham.MaBN,
                MaPhieuKhamBenh = request.MaPhieuKham,
                MaPhieuDK = phieuKham.MaPhieuDK,
                NgayThanhToan = DateTime.Now,
                TrangThaiThanhToan = "Đã thanh toán",
                HinhThucThanhToan = request.HinhThucThanhToan,
                GhiChu = request.GhiChu
            };
            
            await hoaDonRepo.AddAsync(hoaDon);
            await _unitOfWork.SaveChangesAsync();

            foreach (var dt in tatCaDonThuoc)
            {
                var cts = chiTietTatCaDonThuoc.Where(x => x.MaDonThuoc == dt.MaDonThuoc).ToList();
                decimal tienDonThuoc = cts.Sum(x => x.SoLuong * (x.DonGia ?? 0));
                tongTienGocThuoc += tienDonThuoc;

                await ctHoaDonThuocRepo.AddAsync(new CT_HoaDon_Thuoc
                {
                    MaHD = hoaDon.MaHD,
                    MaDonThuoc = dt.MaDonThuoc,
                    TongTienGoc = tienDonThuoc,
                    TienBHYTChiTra = 0, // Giả lập chưa tính BHYT
                    TienBenhNhanTra = tienDonThuoc,
                    MaNV_ThuNgan = request.MaThuNgan
                });

                dt.TrangThai = "Đã thanh toán";
                donThuocRepo.Update(dt);
            }

            // Cập nhật tổng tiền vào hóa đơn
            hoaDon.TongTienGoc = tongTienGocThuoc; // Giả sử chỉ tính tiền thuốc
            hoaDon.TongTienBenhNhanTra = tongTienGocThuoc;
            hoaDonRepo.Update(hoaDon);

            // Đổi trạng thái phiếu khám nếu cần
            phieuKham.TrangThai = "Chờ lấy thuốc";
            phieuKhamRepo.Update(phieuKham);

            await _unitOfWork.SaveChangesAsync();

            return hoaDon.MaHD;
        }
    }
}
