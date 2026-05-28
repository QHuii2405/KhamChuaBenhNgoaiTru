using Microsoft.EntityFrameworkCore;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.Kho;
using QL_KCB.Domain.Entities;
using QL_KCB.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QL_KCB.Infrastructure.Services
{
    public class KhoService : IKhoService
    {
        private readonly AppDbContext _context;

        public KhoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TonKhoDTO>> GetDanhSachTonKhoAsync()
        {
            var query = from tk in _context.Set<TonKho>()
                        join k in _context.Set<Kho>() on tk.MaKho equals k.MaKho into kJoin
                        from k in kJoin.DefaultIfEmpty()
                        join t in _context.Set<Thuoc>() on tk.MaThuoc equals t.MaThuoc
                        select new TonKhoDTO
                        {
                            MaTonKho = tk.MaTonKho,
                            MaKho = tk.MaKho,
                            TenKho = k.TenKho ?? $"Kho {tk.MaKho}",
                            MaThuoc = tk.MaThuoc,
                            TenThuoc = t.TenThuoc ?? "",
                            DonViTinh = t.DonViCoBan ?? "",
                            MaLo = tk.MaLo ?? "",
                            HanSuDungStr = tk.HanSuDung.ToString("dd/MM/yyyy"),
                            SoLuongTon = tk.SoLuongTon,
                            GiaNhap = tk.GiaNhap ?? 0
                        };

            return await query.OrderBy(x => x.MaKho).ThenBy(x => x.TenThuoc).ToListAsync();
        }

        public async Task<IEnumerable<PhieuNhapDTO>> GetDanhSachPhieuNhapAsync()
        {
            var query = from pn in _context.Set<PhieuNhap>()
                        join nv in _context.Set<NhanVien>() on pn.MaNV_LapPhieu equals nv.MaNV into nvJoin
                        from nv in nvJoin.DefaultIfEmpty()
                        join nsx in _context.Set<NhaSanXuat>() on pn.MaNSX equals nsx.MaNSX into nsxJoin
                        from nsx in nsxJoin.DefaultIfEmpty()
                        select new PhieuNhapDTO
                        {
                            MaPhieuNhap = pn.MaPhieuNhap,
                            NguoiLap = nv.HoTen ?? pn.MaNV_LapPhieu,
                            NhaCungCap = nsx.TenNSX ?? $"NSX {pn.MaNSX}",
                            NgayLapStr = pn.NgayLap.HasValue ? pn.NgayLap.Value.ToString("HH:mm dd/MM/yyyy") : "",
                            TongTienNhap = pn.TongTienNhap ?? 0,
                            TrangThai = pn.TrangThai ?? ""
                        };

            return await query.OrderByDescending(x => x.MaPhieuNhap).ToListAsync();
        }

        public async Task<bool> TaoPhieuNhapAsync(TaoPhieuNhapRequest request, string maNhanVienLap)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var phieuNhap = new PhieuNhap
                {
                    MaNV_LapPhieu = maNhanVienLap,
                    MaNSX = request.MaNSX,
                    NgayLap = DateTime.Now,
                    TrangThai = "Hoàn thành", // Auto-approve
                    GhiChu = request.GhiChu,
                    TongTienNhap = request.ChiTiet.Sum(x => x.DonGiaNhap * x.SoLuongNhap),
                    NgayDuyet = DateTime.Now,
                    MaNV_Duyet = maNhanVienLap
                };

                _context.Set<PhieuNhap>().Add(phieuNhap);
                await _context.SaveChangesAsync(); // get MaPhieuNhap

                // Tạm định nghĩa Kho Nhập là Kho Tổng (MaKho = 1)
                int maKhoNhap = 1;

                foreach (var ct in request.ChiTiet)
                {
                    var ctNhap = new CT_PhieuNhap
                    {
                        MaPhieuNhap = phieuNhap.MaPhieuNhap,
                        MaThuoc = ct.MaThuoc,
                        MaLo = ct.MaLo,
                        HanSuDung = ct.HanSuDung,
                        SoLuongNhap = ct.SoLuongNhap,
                        DonGiaNhap = ct.DonGiaNhap,
                        ThanhTien = ct.DonGiaNhap * ct.SoLuongNhap
                    };
                    _context.Set<CT_PhieuNhap>().Add(ctNhap);

                    // Cập nhật tồn kho
                    var tonKho = await _context.Set<TonKho>().FirstOrDefaultAsync(x => x.MaKho == maKhoNhap && x.MaThuoc == ct.MaThuoc && x.MaLo == ct.MaLo);
                    if (tonKho != null)
                    {
                        tonKho.SoLuongTon += ct.SoLuongNhap;
                        tonKho.GiaNhap = ct.DonGiaNhap;
                        tonKho.HanSuDung = ct.HanSuDung; // Cập nhật lại HSD
                        tonKho.NgayCapNhat = DateTime.Now;
                        _context.Set<TonKho>().Update(tonKho);
                    }
                    else
                    {
                        var newTonKho = new TonKho
                        {
                            MaKho = maKhoNhap,
                            MaThuoc = ct.MaThuoc,
                            MaLo = ct.MaLo,
                            HanSuDung = ct.HanSuDung,
                            SoLuongTon = ct.SoLuongNhap,
                            GiaNhap = ct.DonGiaNhap,
                            NgayCapNhat = DateTime.Now
                        };
                        _context.Set<TonKho>().Add(newTonKho);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<IEnumerable<PhieuChuyenDTO>> GetDanhSachPhieuChuyenAsync()
        {
            var query = from pc in _context.Set<PhieuChuyen>()
                        join kn in _context.Set<Kho>() on pc.MaKhoNhap equals kn.MaKho into knJoin
                        from kn in knJoin.DefaultIfEmpty()
                        join kx in _context.Set<Kho>() on pc.MaKhoXuat equals kx.MaKho into kxJoin
                        from kx in kxJoin.DefaultIfEmpty()
                        join nv in _context.Set<NhanVien>() on pc.MaNV equals nv.MaNV into nvJoin
                        from nv in nvJoin.DefaultIfEmpty()
                        select new PhieuChuyenDTO
                        {
                            MaPhieuChuyen = pc.MaPhieuChuyen,
                            KhoNguon = kx.TenKho ?? $"Kho {pc.MaKhoXuat}",
                            KhoDich = kn.TenKho ?? $"Kho {pc.MaKhoNhap}",
                            NguoiLap = nv.HoTen ?? pc.MaNV ?? "",
                            NgayLapStr = pc.NgayLap.ToString("HH:mm dd/MM/yyyy"),
                            TrangThai = pc.TrangThai ?? ""
                        };

            return await query.OrderByDescending(x => x.MaPhieuChuyen).ToListAsync();
        }

        public async Task<bool> TaoPhieuChuyenAsync(TaoPhieuChuyenRequest request, string maNhanVienLap)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var phieuChuyen = new PhieuChuyen
                {
                    MaKhoXuat = request.MaKhoNguon,
                    MaKhoNhap = request.MaKhoDich,
                    MaNV = maNhanVienLap,
                    NgayLap = DateTime.Now,
                    TrangThai = "Hoàn thành", // Auto-approve
                    GhiChu = request.GhiChu
                };

                _context.Set<PhieuChuyen>().Add(phieuChuyen);
                await _context.SaveChangesAsync();

                foreach (var ct in request.ChiTiet)
                {
                    var ctChuyen = new CT_PhieuChuyen
                    {
                        MaPhieuChuyen = phieuChuyen.MaPhieuChuyen,
                        MaThuoc = ct.MaThuoc,
                        MaLo = ct.MaLo,
                        SoLuong = ct.SoLuongChuyen
                    };
                    _context.Set<CT_PhieuChuyen>().Add(ctChuyen);

                    // Trừ kho xuất
                    var tonXuat = await _context.Set<TonKho>().FirstOrDefaultAsync(x => x.MaKho == request.MaKhoNguon && x.MaThuoc == ct.MaThuoc && x.MaLo == ct.MaLo);
                    if (tonXuat == null || tonXuat.SoLuongTon < ct.SoLuongChuyen)
                    {
                        throw new Exception($"Không đủ tồn kho để chuyển thuốc {ct.MaThuoc} lô {ct.MaLo}");
                    }
                    tonXuat.SoLuongTon -= ct.SoLuongChuyen;
                    _context.Set<TonKho>().Update(tonXuat);

                    // Cộng kho nhập
                    var tonNhap = await _context.Set<TonKho>().FirstOrDefaultAsync(x => x.MaKho == request.MaKhoDich && x.MaThuoc == ct.MaThuoc && x.MaLo == ct.MaLo);
                    if (tonNhap != null)
                    {
                        tonNhap.SoLuongTon += ct.SoLuongChuyen;
                        _context.Set<TonKho>().Update(tonNhap);
                    }
                    else
                    {
                        // Tạo mới
                        _context.Set<TonKho>().Add(new TonKho
                        {
                            MaKho = request.MaKhoDich,
                            MaThuoc = ct.MaThuoc,
                            MaLo = ct.MaLo,
                            HanSuDung = tonXuat.HanSuDung,
                            GiaNhap = tonXuat.GiaNhap,
                            SoLuongTon = ct.SoLuongChuyen,
                            NgayCapNhat = DateTime.Now
                        });
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return false;
            }
        }
    }
}
