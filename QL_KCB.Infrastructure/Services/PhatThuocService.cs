using Microsoft.EntityFrameworkCore;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.PhatThuoc;
using QL_KCB.Domain.Entities;
using QL_KCB.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QL_KCB.Infrastructure.Services
{
    public class PhatThuocService : IPhatThuocService
    {
        private const string ChoPhat = "Chờ phát";
        private const string ChuaPhat = "Chưa phát";
        private const string DaPhatThuoc = "Đã phát thuốc";
        private const string DaThanhToan = "Đã thanh toán";
        private const string HoanThanh = "Hoàn thành";
        private const string ChoLayThuoc = "Chờ lấy thuốc";

        private readonly AppDbContext _context;

        public PhatThuocService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DonThuocInfoDTO>> GetDanhSachChoPhatAsync(string trangThai)
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var query = from dt in _context.Set<DonThuoc>()
                        join pkb in _context.Set<PhieuKhamBenh>() on dt.MaPhieuKhamBenh equals pkb.MaPhieuKhamBenh
                        join bn in _context.Set<BenhNhan>() on pkb.MaBN equals bn.MaBN
                        join bs in _context.Set<NhanVien>() on pkb.MaBacSiKham equals bs.MaNV into bsJoin
                        from bs in bsJoin.DefaultIfEmpty()
                        where dt.NgayKe >= today && dt.NgayKe < tomorrow
                        select new { dt, pkb, bn, bs };

            if (trangThai == ChoPhat || trangThai == ChuaPhat)
            {
                query = query.Where(x => x.dt.TrangThai == ChoPhat || x.dt.TrangThai == ChuaPhat);
            }
            else if (trangThai == DaPhatThuoc)
            {
                query = query.Where(x => x.dt.TrangThai == DaPhatThuoc);
            }

            var rows = await query.ToListAsync();
            var result = new List<DonThuocInfoDTO>();

            foreach (var row in rows)
            {
                var trangThaiThanhToan = await GetTrangThaiThanhToanThuocAsync(row.dt.MaDonThuoc);
                if ((trangThai == ChoPhat || trangThai == ChuaPhat) && trangThaiThanhToan != DaThanhToan)
                {
                    continue;
                }

                result.Add(new DonThuocInfoDTO
                {
                    MaDonThuoc = row.dt.MaDonThuoc,
                    TenBN = row.bn.HoTen ?? "",
                    GioiTinh = row.bn.GioiTinh ?? "",
                    Tuoi = DateTime.Now.Year - row.bn.NgaySinh.Year,
                    MaBacSi = row.pkb.MaBacSiKham ?? "",
                    TenBacSi = row.bs?.HoTen ?? "N/A",
                    NgayKeStr = row.dt.NgayKe?.ToString("HH:mm dd/MM/yyyy") ?? "",
                    TrangThai = row.dt.TrangThai ?? "",
                    TrangThaiThanhToan = trangThaiThanhToan
                });
            }

            return result.OrderBy(x => x.NgayKeStr).ThenBy(x => x.MaDonThuoc);
        }

        public async Task<ChiTietDonThuocInfoDTO?> GetChiTietDonThuocAsync(int maDonThuoc)
        {
            var dtInfo = await (from dt in _context.Set<DonThuoc>()
                                join pkb in _context.Set<PhieuKhamBenh>() on dt.MaPhieuKhamBenh equals pkb.MaPhieuKhamBenh
                                join bn in _context.Set<BenhNhan>() on pkb.MaBN equals bn.MaBN
                                join bs in _context.Set<NhanVien>() on pkb.MaBacSiKham equals bs.MaNV into bsJoin
                                from bs in bsJoin.DefaultIfEmpty()
                                where dt.MaDonThuoc == maDonThuoc
                                select new { dt, pkb, bn, bs }).FirstOrDefaultAsync();

            if (dtInfo == null)
            {
                return null;
            }

            var thuocs = await (from ct in _context.Set<ChiTietDonThuoc>()
                                join t in _context.Set<Thuoc>() on ct.MaThuoc equals t.MaThuoc
                                where ct.MaDonThuoc == maDonThuoc
                                select new ThuocPhatDTO
                                {
                                    MaCTDonThuoc = ct.MaCTDonThuoc,
                                    MaThuoc = ct.MaThuoc,
                                    TenThuoc = t.TenThuoc ?? "",
                                    CachDung = $"Sáng: {ct.SoLuongSang ?? 0}, Trưa: {ct.SoLuongTrua ?? 0}, Chiều: {ct.SoLuongChieu ?? 0}, Tối: {ct.SoLuongToi ?? 0} - {ct.GhiChu ?? ""}",
                                    SoLuong = ct.SoLuong,
                                    SoLuongTonKho = _context.Set<TonKho>().Where(x => x.MaThuoc == t.MaThuoc).Sum(x => (int?)x.SoLuongTon) ?? 0,
                                    DonViTinh = ct.DonViTinh ?? t.DonViCoBan ?? ""
                                }).ToListAsync();

            var benhNhan = dtInfo.bn;
            return new ChiTietDonThuocInfoDTO
            {
                MaDonThuoc = dtInfo.dt.MaDonThuoc,
                TenBN = benhNhan.HoTen ?? "",
                GioiTinh = benhNhan.GioiTinh ?? "",
                Tuoi = DateTime.Now.Year - benhNhan.NgaySinh.Year,
                BHYT = benhNhan.BHYT ? $"Có ({benhNhan.MucHuongBHYT}%)" : "Không",
                BacSiKeDon = dtInfo.bs?.HoTen ?? "N/A",
                LoiDan = dtInfo.dt.LoiDanBS ?? "",
                DanhSachThuoc = thuocs
            };
        }

        public async Task<bool> XacNhanPhatThuocAsync(int maDonThuoc, string maNhanVien)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var donThuoc = await _context.Set<DonThuoc>().FirstOrDefaultAsync(x => x.MaDonThuoc == maDonThuoc);
                if (donThuoc == null || donThuoc.TrangThai == DaPhatThuoc)
                {
                    return false;
                }

                var trangThaiThanhToan = await GetTrangThaiThanhToanThuocAsync(maDonThuoc);
                if (trangThaiThanhToan != DaThanhToan)
                {
                    return false;
                }

                var chiTietDons = await _context.Set<ChiTietDonThuoc>().Where(x => x.MaDonThuoc == maDonThuoc).ToListAsync();
                
                var hoaDon = await (from ct in _context.Set<CT_HoaDon_Thuoc>()
                                    join hd in _context.Set<HoaDon>() on ct.MaHD equals hd.MaHD
                                    where ct.MaDonThuoc == maDonThuoc && hd.TrangThaiThanhToan == DaThanhToan
                                    orderby hd.NgayThanhToan descending
                                    select hd).FirstOrDefaultAsync();

                var phieuPhat = await _context.Set<PhieuPhatThuoc>()
                    .FirstOrDefaultAsync(x => x.MaDonThuoc == maDonThuoc && x.MaHD == hoaDon!.MaHD);

                if (phieuPhat == null)
                {
                    phieuPhat = new PhieuPhatThuoc
                    {
                        MaDonThuoc = maDonThuoc,
                        MaHD = hoaDon?.MaHD,
                        MaPhong = 22,
                        NgayPhat = DateTime.Now
                    };
                    await _context.Set<PhieuPhatThuoc>().AddAsync(phieuPhat);
                    await _context.SaveChangesAsync(); // Cần lưu để lấy MaPhieuPhat
                }

                // Cập nhật tồn kho và tạo CT_PhieuPhat
                foreach (var ct in chiTietDons)
                {
                    int required = ct.SoLuong;
                    var tonKhos = await _context.Set<TonKho>()
                        .Where(x => x.MaThuoc == ct.MaThuoc && x.SoLuongTon > 0)
                        .OrderBy(x => x.HanSuDung)
                        .ToListAsync();

                    int totalTonKho = tonKhos.Sum(x => x.SoLuongTon);
                    if (totalTonKho < required)
                    {
                        throw new Exception($"Thuốc {ct.MaThuoc} không đủ tồn kho (Cần {required}, Có {totalTonKho})");
                    }

                    foreach (var tk in tonKhos)
                    {
                        if (required <= 0) break;

                        int deduct = Math.Min(tk.SoLuongTon, required);
                        tk.SoLuongTon -= deduct;
                        required -= deduct;

                        var ctPhat = new CT_PhieuPhat
                        {
                            MaPhieuPhat = phieuPhat.MaPhieuPhat,
                            MaThuoc = ct.MaThuoc,
                            MaLo = tk.MaLo,
                            SoLuongPhat = deduct
                        };
                        await _context.Set<CT_PhieuPhat>().AddAsync(ctPhat);
                    }
                }

                donThuoc.TrangThai = DaPhatThuoc;
                phieuPhat.MaNV_Phat = maNhanVien;
                phieuPhat.NgayPhat = DateTime.Now;
                phieuPhat.TrangThai = HoanThanh;

                var pkb = await _context.Set<PhieuKhamBenh>().FirstOrDefaultAsync(x => x.MaPhieuKhamBenh == donThuoc.MaPhieuKhamBenh);
                if (pkb != null && pkb.TrangThai == ChoLayThuoc)
                {
                    pkb.TrangThai = HoanThanh;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception("Lỗi xuất kho: " + ex.Message);
            }
        }

        private async Task<string> GetTrangThaiThanhToanThuocAsync(int maDonThuoc)
        {
            var hasUnpaid = await (from ct in _context.Set<CT_HoaDon_Thuoc>()
                                   join hd in _context.Set<HoaDon>() on ct.MaHD equals hd.MaHD
                                   where ct.MaDonThuoc == maDonThuoc && hd.TrangThaiThanhToan != DaThanhToan
                                   select ct).AnyAsync();
            if (hasUnpaid)
            {
                return "Chưa thanh toán";
            }

            var hasPaid = await (from ct in _context.Set<CT_HoaDon_Thuoc>()
                                 join hd in _context.Set<HoaDon>() on ct.MaHD equals hd.MaHD
                                 where ct.MaDonThuoc == maDonThuoc && hd.TrangThaiThanhToan == DaThanhToan
                                 select ct).AnyAsync();

            return hasPaid ? DaThanhToan : "Không có hóa đơn";
        }

        public async Task<IEnumerable<dynamic>> GetLichSuPhatThuocAsync(DateTime tuNgay, DateTime denNgay)
        {
            var nextDay = denNgay.Date.AddDays(1);
            var query = from dt in _context.Set<DonThuoc>()
                        join pp in _context.Set<PhieuPhatThuoc>() on dt.MaDonThuoc equals pp.MaDonThuoc
                        join pkb in _context.Set<PhieuKhamBenh>() on dt.MaPhieuKhamBenh equals pkb.MaPhieuKhamBenh
                        join bn in _context.Set<BenhNhan>() on pkb.MaBN equals bn.MaBN
                        join nv in _context.Set<NhanVien>() on pp.MaNV_Phat equals nv.MaNV into nvJoin
                        from nv in nvJoin.DefaultIfEmpty()
                        where pp.NgayPhat >= tuNgay.Date && pp.NgayPhat < nextDay
                        orderby pp.NgayPhat descending
                        select new
                        {
                            dt.MaDonThuoc,
                            TenBN = bn.HoTen,
                            bn.GioiTinh,
                            Tuoi = DateTime.Now.Year - bn.NgaySinh.Year,
                            NgayPhatStr = pp.NgayPhat.HasValue ? pp.NgayPhat.Value.ToString("dd/MM/yyyy HH:mm") : "",
                            NguoiPhat = nv != null ? nv.HoTen : "N/A",
                            Thuoc = (from ctdt in _context.Set<ChiTietDonThuoc>()
                                     join t in _context.Set<Thuoc>() on ctdt.MaThuoc equals t.MaThuoc
                                     where ctdt.MaDonThuoc == dt.MaDonThuoc
                                     select new { t.TenThuoc, ctdt.SoLuong }).ToList()
                        };
            return await query.ToListAsync();
        }
    }
}
