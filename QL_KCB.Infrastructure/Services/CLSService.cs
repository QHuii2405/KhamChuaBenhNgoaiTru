using Microsoft.EntityFrameworkCore;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.CLS;
using QL_KCB.Domain.Entities;
using QL_KCB.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QL_KCB.Infrastructure.Services
{
    public class CLSService : ICLSService
    {
        private const string ChoThucHien = "Chờ thực hiện";
        private const string ChuaThucHien = "Chưa thực hiện";
        private const string DangThucHien = "Đang thực hiện";
        private const string DaThucHien = "Đã thực hiện";
        private const string DaThanhToan = "Đã thanh toán";
        private const string HoanThanh = "Hoàn thành";
        private const string ChoCanLamSang = "Chờ cận lâm sàng";
        private const string DaCoKetQuaCls = "Đã có kết quả CLS";

        private readonly AppDbContext _context;

        public CLSService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PhieuChiDinhInfoDTO>> GetDanhSachPhieuCLSAsync(int maPhong, string trangThai)
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var query = from pcd in _context.Set<PhieuChiDinh>()
                        join pkb in _context.Set<PhieuKhamBenh>() on pcd.MaPhieuKhamBenh equals pkb.MaPhieuKhamBenh
                        join bn in _context.Set<BenhNhan>() on pkb.MaBN equals bn.MaBN
                        join bs in _context.Set<NhanVien>() on pcd.MaBacSiChiDinh equals bs.MaNV into bsJoin
                        from bs in bsJoin.DefaultIfEmpty()
                        where pcd.NgayChiDinh >= today && pcd.NgayChiDinh < tomorrow
                        select new { pcd, bn, bs };

            if (maPhong > 0)
            {
                query = query.Where(x => x.pcd.MaPhong == maPhong);
            }

            if (trangThai == ChoThucHien)
            {
                query = query.Where(x => x.pcd.TrangThai == DaThanhToan || x.pcd.TrangThai == DangThucHien);
            }
            else if (trangThai == HoanThanh)
            {
                query = query.Where(x => x.pcd.TrangThai == HoanThanh);
            }

            var result = await query.ToListAsync();
            return result
                .OrderBy(x => x.pcd.NgayChiDinh)
                .ThenBy(x => x.pcd.MaPhieuChiDinh)
                .Select(x => new PhieuChiDinhInfoDTO
                {
                    MaPhieuChiDinh = x.pcd.MaPhieuChiDinh,
                    TenBN = x.bn.HoTen ?? "",
                    GioiTinh = x.bn.GioiTinh ?? "",
                    Tuoi = DateTime.Now.Year - x.bn.NgaySinh.Year,
                    MaBacSiChiDinh = x.pcd.MaBacSiChiDinh ?? "",
                    TenBacSiChiDinh = x.bs?.HoTen ?? "N/A",
                    NgayChiDinhStr = x.pcd.NgayChiDinh?.ToString("HH:mm dd/MM/yyyy") ?? "",
                    TrangThai = x.pcd.TrangThai ?? "",
                    MaPhong = x.pcd.MaPhong ?? 0
                });
        }

        public async Task<ChiTietChiDinhInfoDTO?> GetChiTietPhieuCLSAsync(int maPhieuChiDinh)
        {
            var pcdInfo = await (from pcd in _context.Set<PhieuChiDinh>()
                                 join pkb in _context.Set<PhieuKhamBenh>() on pcd.MaPhieuKhamBenh equals pkb.MaPhieuKhamBenh
                                 join bn in _context.Set<BenhNhan>() on pkb.MaBN equals bn.MaBN
                                 join bs in _context.Set<NhanVien>() on pcd.MaBacSiChiDinh equals bs.MaNV into bsJoin
                                 from bs in bsJoin.DefaultIfEmpty()
                                 where pcd.MaPhieuChiDinh == maPhieuChiDinh
                                 select new { pcd, bn, bs }).FirstOrDefaultAsync();

            if (pcdInfo == null)
            {
                return null;
            }

            var dichVus = await (from ct in _context.Set<ChiTietChiDinh>()
                                 join dv in _context.Set<DichVu>() on ct.MaDV equals dv.MaDV
                                 where ct.MaPhieuChiDinh == maPhieuChiDinh
                                 select new DichVuCLSDTO
                                 {
                                     MaCTChiDinh = ct.MaCTChiDinh,
                                     MaDV = ct.MaDV,
                                     TenDV = dv.TenDV,
                                     KetQua = ct.KetQua ?? "",
                                     TrangThai = ct.TrangThai ?? ChuaThucHien,
                                     FileKetQua = ct.FileKetQua ?? ""
                                 }).ToListAsync();

            var benhNhan = pcdInfo.bn;
            return new ChiTietChiDinhInfoDTO
            {
                MaPhieuChiDinh = pcdInfo.pcd.MaPhieuChiDinh,
                TenBN = benhNhan.HoTen ?? "",
                GioiTinh = benhNhan.GioiTinh ?? "",
                Tuoi = DateTime.Now.Year - benhNhan.NgaySinh.Year,
                BHYT = benhNhan.BHYT ? $"Có ({benhNhan.MucHuongBHYT}%)" : "Không",
                BacSiChiDinh = pcdInfo.bs?.HoTen ?? "N/A",
                DanhSachDichVu = dichVus
            };
        }

        public async Task<bool> XacNhanKetQuaAsync(XacNhanKetQuaDTO dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var ct = await _context.Set<ChiTietChiDinh>().FirstOrDefaultAsync(x => x.MaCTChiDinh == dto.MaCTChiDinh);
                if (ct == null)
                {
                    return false;
                }

                ct.KetQua = dto.NoiDungKetQua;
                ct.FileKetQua = dto.FileKetQua;
                ct.MaBacSiThucHien = dto.MaBacSiThucHien;
                ct.ThoiGianCoKetQua = DateTime.Now.TimeOfDay;
                ct.TrangThai = DaThucHien;

                var phieuChiDinh = await _context.Set<PhieuChiDinh>().FirstOrDefaultAsync(x => x.MaPhieuChiDinh == ct.MaPhieuChiDinh);
                if (phieuChiDinh == null)
                {
                    return false;
                }

                // Lưu vào bảng KetQuaCLS
                var ketQuaCls = new KetQuaCLS
                {
                    MaKetQua = "KQ" + Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper(),
                    MaPhieuChiDinh = phieuChiDinh.MaPhieuChiDinh.ToString(),
                    MaPhieuKhamBenh = phieuChiDinh.MaPhieuKhamBenh.ToString(),
                    MaDV = ct.MaDV,
                    TrangThai = DaThucHien,
                    NoiDungKetQua = dto.NoiDungKetQua,
                    FileKetQua = dto.FileKetQua,
                    MaBacSiThucHien = dto.MaBacSiThucHien,
                    NgayThucHien = DateTime.Now
                };
                await _context.Set<KetQuaCLS>().AddAsync(ketQuaCls);

                var allDetails = await _context.Set<ChiTietChiDinh>()
                    .Where(x => x.MaPhieuChiDinh == phieuChiDinh.MaPhieuChiDinh)
                    .ToListAsync();

                phieuChiDinh.TrangThai = allDetails.All(x => x.MaCTChiDinh == ct.MaCTChiDinh || x.TrangThai == DaThucHien)
                    ? HoanThanh
                    : DangThucHien;

                if (phieuChiDinh.TrangThai == HoanThanh)
                {
                    var allOrders = await _context.Set<PhieuChiDinh>()
                        .Where(x => x.MaPhieuKhamBenh == phieuChiDinh.MaPhieuKhamBenh)
                        .ToListAsync();

                    if (allOrders.All(x => x.MaPhieuChiDinh == phieuChiDinh.MaPhieuChiDinh || x.TrangThai == HoanThanh))
                    {
                        var pkb = await _context.Set<PhieuKhamBenh>()
                            .FirstOrDefaultAsync(x => x.MaPhieuKhamBenh == phieuChiDinh.MaPhieuKhamBenh);
                        if (pkb != null && (pkb.TrangThai == ChoCanLamSang || pkb.TrangThai == DangThucHien || pkb.TrangThai == "Chờ thanh toán"))
                        {
                            pkb.TrangThai = DaCoKetQuaCls;
                        }
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }
    }
}
