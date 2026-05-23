using QL_KCB.Application.DTOs;
using QL_KCB.Domain.Entities;
using QL_KCB.Domain.Interfaces;
using System;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services.BacSi
{
    public class BacSiService : IBacSiService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BacSiService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> LuuKetQuaKhamAsync(KhamBenhDTO request)
        {
            var phieuKhamRepo = _unitOfWork.Repository<PhieuKhamBenh>();
            var chanDoanRepo = _unitOfWork.Repository<ChiTietChanDoan>();
            var donThuocRepo = _unitOfWork.Repository<DonThuoc>();
            var ctDonThuocRepo = _unitOfWork.Repository<ChiTietDonThuoc>();
            var thuocRepo = _unitOfWork.Repository<Thuoc>();

            var phieuKham = await phieuKhamRepo.GetByIdAsync(request.MaPhieuKham);
            if (phieuKham == null) return false;

            // 1. Cập nhật Phiếu khám
            phieuKham.MaBacSiKham = request.MaBacSi;
            phieuKham.TrieuChung = request.TrieuChung;
            phieuKham.KetLuan = request.KetLuan;
            phieuKham.TrangThai = "Đã khám";
            phieuKhamRepo.Update(phieuKham);

            // 2. Lưu chi tiết chẩn đoán bệnh (ICD)
            if (request.DanhSachBenh != null)
            {
                foreach (var b in request.DanhSachBenh)
                {
                    await chanDoanRepo.AddAsync(new ChiTietChanDoan
                    {
                        MaPhieuKhamBenh = request.MaPhieuKham,
                        MaBenh = b.MaBenh,
                        LoaiBenh = b.LoaiBenh,
                        KetLuanChiTiet = b.KetLuanChiTiet
                    });
                }
            }

            // 3. Kê đơn thuốc (nếu có)
            if (request.DonThuoc != null && request.DonThuoc.ChiTietThuoc.Count > 0)
            {
                var donThuoc = new DonThuoc
                {
                    MaPhieuKhamBenh = request.MaPhieuKham,
                    NgayKe = DateTime.Now,
                    LoiDanBS = request.DonThuoc.LoiDanBS,
                    TrangThai = "Chưa thanh toán"
                };
                await donThuocRepo.AddAsync(donThuoc);
                await _unitOfWork.SaveChangesAsync(); // Save to get MaDonThuoc

                foreach (var ct in request.DonThuoc.ChiTietThuoc)
                {
                    // Lấy giá thuốc hiện tại
                    var thuoc = await thuocRepo.GetByIdAsync(ct.MaThuoc);
                    decimal donGia = thuoc?.GiaBan ?? 0;

                    await ctDonThuocRepo.AddAsync(new ChiTietDonThuoc
                    {
                        MaDonThuoc = donThuoc.MaDonThuoc,
                        MaThuoc = ct.MaThuoc,
                        SoLuongSang = ct.SoLuongSang,
                        SoLuongTrua = ct.SoLuongTrua,
                        SoLuongChieu = ct.SoLuongChieu,
                        SoLuongToi = ct.SoLuongToi,
                        SoNgayDung = ct.SoNgayDung,
                        SoLuong = ct.TongSoLuong,
                        DonViTinh = thuoc?.DonViCoBan,
                        DonGia = donGia,
                        GhiChu = ct.GhiChu
                    });
                }
            }

            // 4. Lưu toàn bộ thay đổi
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
