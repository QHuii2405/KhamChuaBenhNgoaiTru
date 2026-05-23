using QL_KCB.Domain.Entities;
using QL_KCB.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public class QuanLyKhoService : IQuanLyKhoService
    {
        private readonly IUnitOfWork _unitOfWork;

        public QuanLyKhoService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<TonKho>> GetAllTonKhoAsync(int? maKho = null)
        {
            var tonKho = await _unitOfWork.Repository<TonKho>().GetAllAsync();
            if (maKho.HasValue)
            {
                tonKho = tonKho.Where(x => x.MaKho == maKho.Value);
            }
            return tonKho;
        }

        // Phiếu Nhập
        public async Task<IEnumerable<PhieuNhap>> GetAllPhieuNhapAsync()
        {
            return (await _unitOfWork.Repository<PhieuNhap>().GetAllAsync()).OrderByDescending(x => x.NgayLap);
        }

        public async Task<PhieuNhap?> GetPhieuNhapByIdAsync(int id)
        {
            return await _unitOfWork.Repository<PhieuNhap>().GetByIdAsync(id);
        }

        public async Task<IEnumerable<CT_PhieuNhap>> GetCTPhieuNhapAsync(int maPhieuNhap)
        {
            return (await _unitOfWork.Repository<CT_PhieuNhap>().GetAllAsync())
                .Where(x => x.MaPhieuNhap == maPhieuNhap);
        }

        public async Task<bool> DuyetPhieuNhapAsync(int maPhieuNhap, string maNV)
        {
            var phieu = await GetPhieuNhapByIdAsync(maPhieuNhap);
            if (phieu == null || phieu.TrangThai != "ChoDuyet") return false;

            var chiTietList = await GetCTPhieuNhapAsync(maPhieuNhap);
            var repoTonKho = _unitOfWork.Repository<TonKho>();

            foreach (var ct in chiTietList)
            {
                // Tìm tồn kho hiện tại
                var tonKhotiList = await repoTonKho.GetAllAsync();
                var tonKho = tonKhotiList.FirstOrDefault(x => x.MaKho == 1 && x.MaThuoc == ct.MaThuoc);
                
                if (tonKho != null)
                {
                    tonKho.SoLuongTon += ct.SoLuongNhap;
                    tonKho.GiaNhap = ct.DonGiaNhap;
                    repoTonKho.Update(tonKho);
                }
                else
                {
                    var newTonKho = new TonKho
                    {
                        MaKho = 1, // Default or find way to link
                        MaThuoc = ct.MaThuoc,
                        SoLuongTon = ct.SoLuongNhap,
                        GiaNhap = ct.DonGiaNhap,
                        HanSuDung = DateTime.Now.AddYears(2), // Giả định
                        MaLo = ct.MaLo ?? "LO1"
                    };
                    await repoTonKho.AddAsync(newTonKho);
                }
            }

            phieu.TrangThai = "DaDuyet";
            phieu.MaNV_Duyet = maNV;
            _unitOfWork.Repository<PhieuNhap>().Update(phieu);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> HuyPhieuNhapAsync(int maPhieuNhap, string maNV)
        {
            var phieu = await GetPhieuNhapByIdAsync(maPhieuNhap);
            if (phieu == null || phieu.TrangThai != "ChoDuyet") return false;

            phieu.TrangThai = "DaHuy";
            phieu.MaNV_Duyet = maNV;
            _unitOfWork.Repository<PhieuNhap>().Update(phieu);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // Phiếu Chuyển
        public async Task<IEnumerable<PhieuChuyen>> GetAllPhieuChuyenAsync()
        {
            return (await _unitOfWork.Repository<PhieuChuyen>().GetAllAsync()).OrderByDescending(x => x.NgayLap);
        }

        public async Task<PhieuChuyen?> GetPhieuChuyenByIdAsync(int id)
        {
            return await _unitOfWork.Repository<PhieuChuyen>().GetByIdAsync(id);
        }

        public async Task<IEnumerable<CT_PhieuChuyen>> GetCTPhieuChuyenAsync(int maPhieuChuyen)
        {
            return (await _unitOfWork.Repository<CT_PhieuChuyen>().GetAllAsync())
                .Where(x => x.MaPhieuChuyen == maPhieuChuyen);
        }

        public async Task<bool> DuyetPhieuChuyenAsync(int maPhieuChuyen, string maNV)
        {
            var phieu = await GetPhieuChuyenByIdAsync(maPhieuChuyen);
            if (phieu == null || phieu.TrangThai != "ChoDuyet") return false;

            var chiTietList = await GetCTPhieuChuyenAsync(maPhieuChuyen);
            var repoTonKho = _unitOfWork.Repository<TonKho>();
            var allTonKho = await repoTonKho.GetAllAsync();

            // Check if source warehouse has enough stock
            foreach (var ct in chiTietList)
            {
                var tonKhoXuat = allTonKho.FirstOrDefault(x => x.MaKho == phieu.MaKhoXuat && x.MaThuoc == ct.MaThuoc);
                if (tonKhoXuat == null || tonKhoXuat.SoLuongTon < ct.SoLuong)
                {
                    return false; // Not enough stock
                }
            }

            // Perform transfer
            foreach (var ct in chiTietList)
            {
                var tonKhoXuat = allTonKho.FirstOrDefault(x => x.MaKho == phieu.MaKhoXuat && x.MaThuoc == ct.MaThuoc);
                tonKhoXuat!.SoLuongTon -= ct.SoLuong;
                repoTonKho.Update(tonKhoXuat);

                var tonKhoNhap = allTonKho.FirstOrDefault(x => x.MaKho == phieu.MaKhoNhap && x.MaThuoc == ct.MaThuoc);
                if (tonKhoNhap != null)
                {
                    tonKhoNhap.SoLuongTon += ct.SoLuong;
                    repoTonKho.Update(tonKhoNhap);
                }
                else
                {
                    await repoTonKho.AddAsync(new TonKho
                    {
                        MaKho = phieu.MaKhoNhap,
                        MaThuoc = ct.MaThuoc,
                        SoLuongTon = ct.SoLuong,
                        GiaNhap = tonKhoXuat.GiaNhap,
                        HanSuDung = tonKhoXuat.HanSuDung,
                        MaLo = tonKhoXuat.MaLo
                    });
                }
            }

            phieu.TrangThai = "DaDuyet";
            phieu.MaNV = maNV;
            _unitOfWork.Repository<PhieuChuyen>().Update(phieu);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> HuyPhieuChuyenAsync(int maPhieuChuyen, string maNV)
        {
            var phieu = await GetPhieuChuyenByIdAsync(maPhieuChuyen);
            if (phieu == null || phieu.TrangThai != "ChoDuyet") return false;

            phieu.TrangThai = "DaHuy";
            phieu.MaNV = maNV;
            _unitOfWork.Repository<PhieuChuyen>().Update(phieu);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
