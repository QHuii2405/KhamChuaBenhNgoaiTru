using Microsoft.EntityFrameworkCore;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.ThuNgan;
using QL_KCB.Domain.Entities;
using QL_KCB.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using QL_KCB.Application.Services;

namespace QL_KCB.Infrastructure.Services
{
    public class ThuNganService : IThuNganService
    {
        private const string ChuaThanhToan = "Chưa thanh toán";
        private const string DaThanhToan = "Đã thanh toán";
        private const string DaHuy = "Đã hủy";
        private const string ChoThanhToan = "Chờ thanh toán";
        private const string ChoKham = "Chờ khám";
        private const string ChoCanLamSang = "Chờ cận lâm sàng";
        private const string ChoLayThuoc = "Chờ lấy thuốc";
        private const string ChoPhat = "Chờ phát";

        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IInvoicePdfService _pdfService;

        public ThuNganService(AppDbContext context, IEmailService emailService, IInvoicePdfService pdfService)
        {
            _context = context;
            _emailService = emailService;
            _pdfService = pdfService;
        }

        public Task<int> ThanhToanToanBoAsync(ThanhToanDTO request)
        {
            return Task.FromResult(0);
        }

        public async Task<IEnumerable<HoaDonNoDTO>> GetDanhSachChoThuTienAsync()
        {
            var invoices = await (from hd in _context.Set<HoaDon>()
                                  join bn in _context.Set<BenhNhan>() on hd.MaBN equals bn.MaBN
                                  join pkb in _context.Set<PhieuKhamBenh>() on hd.MaPhieuKhamBenh equals pkb.MaPhieuKhamBenh into pkbs
                                  from pkb in pkbs.DefaultIfEmpty()
                                  join pdk in _context.Set<PhieuDangKy>() on hd.MaPhieuDK equals pdk.MaPhieuDK into pdks
                                  from pdk in pdks.DefaultIfEmpty()
                                  where hd.TrangThaiThanhToan == ChuaThanhToan
                                  select new
                                  {
                                      hd,
                                      bn,
                                      NgayHienThi = hd.NgayThanhToan ?? (pkb != null ? pkb.NgayLap : pdk.NgayDangKy) ?? DateTime.Now
                                  }).ToListAsync();

            var result = new List<HoaDonNoDTO>();
            foreach (var item in invoices)
            {
                var tienConNo = await GetTongTienChuaThanhToanAsync(item.hd.MaHD);
                if (tienConNo <= 0)
                {
                    continue;
                }

                result.Add(new HoaDonNoDTO
                {
                    MaHD = item.hd.MaHD,
                    MaBN = item.bn.MaBN,
                    HoTen = item.bn.HoTen ?? "",
                    MaPhieuKhamBenh = item.hd.MaPhieuKhamBenh,
                    NgayHienThi = item.NgayHienThi,
                    TrangThai = item.hd.TrangThaiThanhToan ?? "",
                    TongTienBenhNhanTra = tienConNo,
                    GhiChu = item.hd.GhiChu
                });
            }

            return result.OrderBy(x => x.NgayHienThi).ThenBy(x => x.MaHD);
        }

        public async Task<IEnumerable<ChiTietHoaDonDTO>> GetChiTietHoaDonAsync(int maHD)
        {
            var dichVus = await (from ct in _context.Set<CT_HoaDon_DV>()
                                 join dv in _context.Set<DichVu>() on ct.MaDV equals dv.MaDV
                                 where ct.MaHD == maHD
                                 select new ChiTietHoaDonDTO
                                 {
                                     MaCTHD = ct.MaCTHD,
                                     LoaiItem = "DV",
                                     MaItem = ct.MaDV ?? "",
                                     TenDV = dv.TenDV ?? "",
                                     DonGia = ct.DonGia,
                                     TongTienGoc = ct.TongTienGoc,
                                     TienBHYTChiTra = ct.TienBHYTChiTra ?? 0,
                                     TienBenhNhanTra = ct.TienBenhNhanTra,
                                     TrangThaiThanhToan = ct.TrangThaiThanhToan ?? ChuaThanhToan,
                                     SoLuong = 1
                                 }).ToListAsync();

            var thuocs = await (from ct in _context.Set<CT_HoaDon_Thuoc>()
                                join dt in _context.Set<DonThuoc>() on ct.MaDonThuoc equals dt.MaDonThuoc
                                join ctdt in _context.Set<ChiTietDonThuoc>() on dt.MaDonThuoc equals ctdt.MaDonThuoc
                                join t in _context.Set<Thuoc>() on ctdt.MaThuoc equals t.MaThuoc
                                where ct.MaHD == maHD
                                select new ChiTietHoaDonDTO
                                {
                                    MaCTHD = ct.MaCTHD,
                                    LoaiItem = "THUOC",
                                    MaItem = t.MaThuoc,
                                    TenDV = t.TenThuoc ?? "",
                                    DonGia = t.GiaBan ?? 0,
                                    TongTienGoc = ct.TongTienGoc,
                                    TienBHYTChiTra = ct.TienBHYTChiTra ?? 0,
                                    TienBenhNhanTra = ct.TienBenhNhanTra,
                                    TrangThaiThanhToan = ct.TrangThaiThanhToan ?? ChuaThanhToan,
                                    SoLuong = (int)ct.SoLuong
                                }).ToListAsync();

            return dichVus.Concat(thuocs).OrderBy(x => x.LoaiItem).ThenBy(x => x.MaCTHD);
        }

        public async Task<ThanhToanResultDTO> XacNhanThuTienAsync(XacNhanThanhToanDTO request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var hd = await _context.Set<HoaDon>().FirstOrDefaultAsync(x => x.MaHD == request.MaHD);
                if (hd == null || hd.TrangThaiThanhToan == DaThanhToan)
                {
                    return new ThanhToanResultDTO { Success = false, Message = "Hóa đơn không hợp lệ hoặc đã thanh toán." };
                }

                var chiTietDichVu = await _context.Set<CT_HoaDon_DV>()
                    .Where(x => x.MaHD == hd.MaHD && x.TrangThaiThanhToan != DaHuy)
                    .ToListAsync();
                var chiTietThuoc = await _context.Set<CT_HoaDon_Thuoc>()
                    .Where(x => x.MaHD == hd.MaHD && x.TrangThaiThanhToan != DaHuy)
                    .ToListAsync();

                foreach (var ct in chiTietDichVu.Where(x => x.TrangThaiThanhToan == ChuaThanhToan || string.IsNullOrEmpty(x.TrangThaiThanhToan)))
                {
                    ct.TrangThaiThanhToan = DaThanhToan;
                }

                foreach (var ct in chiTietThuoc.Where(x => x.TrangThaiThanhToan == ChuaThanhToan || string.IsNullOrEmpty(x.TrangThaiThanhToan)))
                {
                    ct.TrangThaiThanhToan = DaThanhToan;
                }

                hd.TongTienGoc = chiTietDichVu.Sum(x => x.TongTienGoc) + chiTietThuoc.Sum(x => x.TongTienGoc);
                hd.TongTienBHYTChiTra = chiTietDichVu.Sum(x => x.TienBHYTChiTra ?? 0) + chiTietThuoc.Sum(x => x.TienBHYTChiTra ?? 0);
                hd.TongTienBenhNhanTra = chiTietDichVu.Sum(x => x.TienBenhNhanTra) + chiTietThuoc.Sum(x => x.TienBenhNhanTra);
                hd.TrangThaiThanhToan = hd.TongTienGoc == 0 ? DaHuy : DaThanhToan;
                hd.HinhThucThanhToan = request.PhuongThucTT;
                hd.NgayThanhToan = DateTime.Now;

                await UpdateTrangThaiSauThanhToanAsync(hd, chiTietThuoc.Any());

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Generate PDF and Send Email
                var bn = await _context.Set<BenhNhan>().FirstOrDefaultAsync(x => x.MaBN == hd.MaBN);
                if (bn != null && !string.IsNullOrWhiteSpace(bn.Email))
                {
                    try
                    {
                        var pdfData = new InvoicePdfDataDTO
                        {
                            MaHD = hd.MaHD.ToString(),
                            MaBN = bn.MaBN,
                            HoTen = bn.HoTen ?? "",
                            Email = bn.Email,
                            HinhThucThanhToan = hd.HinhThucThanhToan ?? "Tiền mặt",
                            NgayThanhToan = hd.NgayThanhToan ?? DateTime.Now,
                            Items = new List<InvoicePdfItemDTO>()
                        };

                        var dichVuList = await GetChiTietHoaDonAsync(hd.MaHD);
                        foreach (var item in dichVuList)
                        {
                            pdfData.Items.Add(new InvoicePdfItemDTO
                            {
                                Ten = item.TenDV,
                                SoLuong = item.SoLuong,
                                DonGia = item.DonGia,
                                TongTienGoc = item.TongTienGoc,
                                TienBHYTChiTra = item.TienBHYTChiTra,
                                TienBenhNhanTra = item.TienBenhNhanTra
                            });
                        }

                        string pdfPath = await _pdfService.CreateInvoicePdfAsync(pdfData);
                        await _emailService.SendInvoiceEmailAsync(bn.Email, bn.HoTen ?? "", hd.MaHD.ToString(), hd.TongTienBenhNhanTra ?? 0, pdfPath);
                    }
                    catch (Exception ex)
                    {
                        // Log error but don't fail the payment
                        Console.WriteLine("Lỗi gửi email hóa đơn: " + ex.Message);
                    }
                }

                return new ThanhToanResultDTO { Success = true, Message = "Thanh toán thành công." };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ThanhToanResultDTO { Success = false, Message = "Lỗi hệ thống: " + ex.Message };
            }
        }

        public async Task<IEnumerable<LichSuThuTienDTO>> GetLichSuThuTienAsync(DateTime tuNgay, DateTime denNgay)
        {
            var query = from hd in _context.Set<HoaDon>()
                        join bn in _context.Set<BenhNhan>() on hd.MaBN equals bn.MaBN
                        where hd.NgayThanhToan.HasValue
                            && hd.NgayThanhToan.Value.Date >= tuNgay.Date
                            && hd.NgayThanhToan.Value.Date <= denNgay.Date
                            && (hd.TrangThaiThanhToan == DaThanhToan || hd.TrangThaiThanhToan == DaHuy)
                        orderby hd.NgayThanhToan descending
                        select new LichSuThuTienDTO
                        {
                            MaHD = hd.MaHD,
                            MaBN = bn.MaBN,
                            HoTen = bn.HoTen ?? "",
                            SDT = bn.SDT,
                            MaPhieuKhamBenh = hd.MaPhieuKhamBenh,
                            NgayThanhToan = hd.NgayThanhToan,
                            TongTienGoc = hd.TongTienGoc ?? 0,
                            TongTienBHYTChiTra = hd.TongTienBHYTChiTra ?? 0,
                            TongTienBenhNhanTra = hd.TongTienBenhNhanTra ?? 0,
                            TrangThaiThanhToan = hd.TrangThaiThanhToan ?? "",
                            HinhThucThanhToan = hd.HinhThucThanhToan,
                            GhiChu = hd.GhiChu
                        };

            return await query.ToListAsync();
        }

        private async Task UpdateTrangThaiSauThanhToanAsync(HoaDon hd, bool hasThuoc)
        {
            if (!hd.MaPhieuKhamBenh.HasValue)
            {
                return;
            }

            var pkb = await _context.Set<PhieuKhamBenh>().FirstOrDefaultAsync(x => x.MaPhieuKhamBenh == hd.MaPhieuKhamBenh.Value);
            if (pkb == null)
            {
                return;
            }

            if (hasThuoc)
            {
                pkb.TrangThai = ChoLayThuoc;
                await TaoPhieuPhatThuocAsync(hd);
                return;
            }

            var phieuChiDinh = await _context.Set<PhieuChiDinh>()
                .Where(x => x.MaPhieuKhamBenh == pkb.MaPhieuKhamBenh && x.TrangThai == ChoThanhToan)
                .ToListAsync();

            if (phieuChiDinh.Count > 0)
            {
                foreach (var pcd in phieuChiDinh)
                {
                    pcd.TrangThai = DaThanhToan;
                }

                pkb.TrangThai = ChoCanLamSang;
                return;
            }

            if (pkb.TrangThai == ChoThanhToan || string.IsNullOrWhiteSpace(pkb.TrangThai))
            {
                pkb.STT ??= await GetNextSttPhongAsync(pkb.MaPhong);
                pkb.TrangThai = ChoKham;
            }
        }

        private async Task TaoPhieuPhatThuocAsync(HoaDon hd)
        {
            var maDonThuocList = await _context.Set<CT_HoaDon_Thuoc>()
                .Where(x => x.MaHD == hd.MaHD && x.TrangThaiThanhToan == DaThanhToan && x.MaDonThuoc.HasValue)
                .Select(x => x.MaDonThuoc!.Value)
                .Distinct()
                .ToListAsync();

            foreach (var maDonThuoc in maDonThuocList)
            {
                var existed = await _context.Set<PhieuPhatThuoc>()
                    .AnyAsync(x => x.MaHD == hd.MaHD && x.MaDonThuoc == maDonThuoc);
                if (existed)
                {
                    continue;
                }

                var donThuoc = await _context.Set<DonThuoc>().FirstOrDefaultAsync(x => x.MaDonThuoc == maDonThuoc);
                if (donThuoc != null)
                {
                    donThuoc.TrangThai = ChoPhat;
                }

                await _context.Set<PhieuPhatThuoc>().AddAsync(new PhieuPhatThuoc
                {
                    MaDonThuoc = maDonThuoc,
                    MaHD = hd.MaHD,
                    MaPhong = 22,
                    NgayPhat = DateTime.Now,
                    TrangThai = ChoPhat
                });
            }
        }

        private async Task<int> GetNextSttPhongAsync(int? maPhong)
        {
            if (!maPhong.HasValue)
            {
                return 0;
            }

            var today = DateTime.Today;
            return await _context.Set<PhieuKhamBenh>()
                .Where(x => x.MaPhong == maPhong.Value && x.NgayLap.HasValue && x.NgayLap.Value.Date == today)
                .Select(x => x.STT ?? 0)
                .DefaultIfEmpty()
                .MaxAsync() + 1;
        }

        private async Task<decimal> GetTongTienChuaThanhToanAsync(int maHD)
        {
            var tienDichVu = await _context.Set<CT_HoaDon_DV>()
                .Where(x => x.MaHD == maHD && (x.TrangThaiThanhToan == ChuaThanhToan || string.IsNullOrEmpty(x.TrangThaiThanhToan)))
                .SumAsync(x => x.TienBenhNhanTra);

            var tienThuoc = await _context.Set<CT_HoaDon_Thuoc>()
                .Where(x => x.MaHD == maHD && (x.TrangThaiThanhToan == ChuaThanhToan || string.IsNullOrEmpty(x.TrangThaiThanhToan)))
                .SumAsync(x => x.TienBenhNhanTra);

            return tienDichVu + tienThuoc;
        }

        public async Task<string> GenerateInvoicePdfAsync(int maHD)
        {
            var hd = await _context.Set<HoaDon>().FirstOrDefaultAsync(x => x.MaHD == maHD);
            if (hd == null) throw new Exception("Không tìm thấy hóa đơn");

            var bn = await _context.Set<BenhNhan>().FirstOrDefaultAsync(x => x.MaBN == hd.MaBN);
            if (bn == null) throw new Exception("Không tìm thấy bệnh nhân");

            var pdfData = new InvoicePdfDataDTO
            {
                MaHD = hd.MaHD.ToString(),
                MaBN = bn.MaBN,
                HoTen = bn.HoTen ?? "",
                Email = bn.Email ?? "",
                HinhThucThanhToan = hd.HinhThucThanhToan ?? "Tiền mặt",
                NgayThanhToan = hd.NgayThanhToan ?? DateTime.Now,
                Items = new List<InvoicePdfItemDTO>()
            };

            var dichVuList = await GetChiTietHoaDonAsync(hd.MaHD);
            foreach (var item in dichVuList)
            {
                pdfData.Items.Add(new InvoicePdfItemDTO
                {
                    Ten = item.TenDV,
                    SoLuong = item.SoLuong,
                    DonGia = item.DonGia,
                    TongTienGoc = item.TongTienGoc,
                    TienBHYTChiTra = item.TienBHYTChiTra,
                    TienBenhNhanTra = item.TienBenhNhanTra
                });
            }

            return await _pdfService.CreateInvoicePdfAsync(pdfData);
        }
    }
}
