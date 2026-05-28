using Microsoft.EntityFrameworkCore;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.TiepTan;
using QL_KCB.Domain.Entities;
using QL_KCB.Domain.Interfaces;
using QL_KCB.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QL_KCB.Infrastructure.Services
{
    public class TiepTanService : ITiepTanService
    {
        private const string TrangThaiChoXuLy = "Chờ xử lý";
        private const string TrangThaiDaTiepNhan = "Đã tiếp nhận";
        private const string TrangThaiChoKham = "Chờ khám";
        private const string TrangThaiChoThanhToan = "Chờ thanh toán";
        private const string TrangThaiChuaThanhToan = "Chưa thanh toán";
        private const string HinhThucOffline = "Offline";

        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _context;

        public TiepTanService(IUnitOfWork unitOfWork, AppDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<PhieuKhamResultDTO> DangKyKhamAsync(DangKyKhamDTO request)
        {
            var benhNhanRepo = _unitOfWork.Repository<BenhNhan>();
            var phieuKhamRepo = _unitOfWork.Repository<PhieuKhamBenh>();
            var phieuDKRepo = _unitOfWork.Repository<PhieuDangKy>();

            var benhNhan = await benhNhanRepo.GetByIdAsync(request.MaBN);
            if (benhNhan == null)
            {
                return new PhieuKhamResultDTO { Success = false, Message = "Không tìm thấy thông tin bệnh nhân" };
            }

            var phieuDk = new PhieuDangKy
            {
                MaKH = request.MaBN,
                NgayDangKy = DateTime.Now,
                HinhThucDangKy = request.HinhThucDangKy ?? "Trực tiếp",
                TrangThai = TrangThaiDaTiepNhan,
                MaPhong = request.MaPhong,
                MaKhungGio = request.MaKhungGio
            };
            await phieuDKRepo.AddAsync(phieuDk);
            await _unitOfWork.SaveChangesAsync();

            var today = DateTime.Today;
            var dsPhieuHomNay = await phieuKhamRepo.GetAllAsync();
            var stt = dsPhieuHomNay
                .Where(x => x.MaPhong == request.MaPhong && x.NgayLap >= today)
                .Count() + 1;

            var phieuKham = new PhieuKhamBenh
            {
                MaPhieuDK = phieuDk.MaPhieuDK,
                MaBN = request.MaBN,
                MaPhong = request.MaPhong,
                STT = stt,
                LyDoDenKham = request.LyDoKham,
                NgayLap = DateTime.Now,
                TrangThai = TrangThaiChoKham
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

        public async Task<KioskDangKyResultDTO> DangKyKhamTuTheAsync(DangKyKhamTuTheDTO request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var benhNhan = await FindOrCreateBenhNhanAsync(request);
                var quay = await FindQuayTiepTanVangNhatAsync();
                if (quay == null)
                {
                    return new KioskDangKyResultDTO { Success = false, Message = "Không tìm thấy quầy tiếp tân đang mở." };
                }

                var today = DateTime.Today;
                var stt = await _context.Set<PhieuDangKy>()
                    .Where(x => x.MaPhong == quay.MaPhong
                        && x.NgayDangKy.HasValue
                        && x.NgayDangKy.Value.Date == today)
                    .Select(x => x.STT ?? 0)
                    .DefaultIfEmpty()
                    .MaxAsync() + 1;

                var phieuDangKy = new PhieuDangKy
                {
                    MaKH = benhNhan.MaBN,
                    NgayDangKy = DateTime.Now,
                    STT = stt,
                    HinhThucDangKy = HinhThucOffline,
                    TrangThai = TrangThaiChoXuLy,
                    MaPhong = quay.MaPhong
                };

                await _context.Set<PhieuDangKy>().AddAsync(phieuDangKy);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new KioskDangKyResultDTO
                {
                    Success = true,
                    Message = "Đăng ký khám thành công",
                    MaPhieuDK = phieuDangKy.MaPhieuDK,
                    MaBN = benhNhan.MaBN,
                    TenBN = benhNhan.HoTen,
                    STT = stt,
                    TenPhong = quay.TenPhong
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new KioskDangKyResultDTO { Success = false, Message = "Lỗi hệ thống: " + ex.Message };
            }
        }

        public Task<KioskDangKyResultDTO> TaoBenhNhanFakeAsync()
        {
            var token = DateTime.Now.ToString("yyMMddHHmmssfff");
            var request = new DangKyKhamTuTheDTO
            {
                HoTen = "TEST KIOSK " + DateTime.Now.ToString("HHmmss"),
                CCCD = token.PadLeft(12, '0'),
                SDT = "09" + token.Substring(Math.Max(0, token.Length - 8), 8),
                NgaySinh = new DateTime(1995, 1, 1),
                GioiTinh = "Nam",
                DiaChi = "Dia chi test kiosk",
                BHYT = false,
                LoaiThe = "CCCD"
            };

            return DangKyKhamTuTheAsync(request);
        }

        public async Task<IEnumerable<DanhSachChoDTO>> GetDanhSachChoXacNhanAsync(DateTime tuNgay, DateTime denNgay)
        {
            var query = from pdk in _context.Set<PhieuDangKy>()
                        join bn in _context.Set<BenhNhan>() on pdk.MaKH equals bn.MaBN
                        where pdk.NgayDangKy.HasValue
                            && pdk.NgayDangKy.Value.Date >= tuNgay.Date
                            && pdk.NgayDangKy.Value.Date <= denNgay.Date
                            && pdk.TrangThai == TrangThaiChoXuLy
                        orderby pdk.NgayDangKy, pdk.STT
                        select new DanhSachChoDTO
                        {
                            MaPhieuDK = pdk.MaPhieuDK,
                            HinhThucDangKy = pdk.HinhThucDangKy ?? HinhThucOffline,
                            NgayDangKy = pdk.NgayDangKy ?? DateTime.Now,
                            MaBN = bn.MaBN,
                            HoTen = bn.HoTen ?? "",
                            NgaySinh = bn.NgaySinh,
                            GioiTinh = bn.GioiTinh,
                            SDT = bn.SDT,
                            CoBHYT = bn.BHYT,
                            SoTheBHYT = bn.SoTheBHYT,
                            MucHuongBHYT = bn.MucHuongBHYT,
                            TrangThai = pdk.TrangThai ?? ""
                        };

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<LichSuTiepNhanDTO>> GetLichSuTiepNhanAsync(DateTime tuNgay, DateTime denNgay)
        {
            var query = from pdk in _context.Set<PhieuDangKy>()
                        join bn in _context.Set<BenhNhan>() on pdk.MaKH equals bn.MaBN
                        join pkb in _context.Set<PhieuKhamBenh>() on pdk.MaPhieuDK equals pkb.MaPhieuDK into pkbs
                        from pkb in pkbs.DefaultIfEmpty()
                        join p in _context.Set<Phong>() on (pkb != null ? pkb.MaPhong : pdk.MaPhong) equals p.MaPhong into ps
                        from p in ps.DefaultIfEmpty()
                        join k in _context.Set<Khoa>() on p.MaKhoa equals k.MaKhoa into ks
                        from k in ks.DefaultIfEmpty()
                        where pdk.NgayDangKy.HasValue
                            && pdk.NgayDangKy.Value.Date >= tuNgay.Date
                            && pdk.NgayDangKy.Value.Date <= denNgay.Date
                            && pdk.TrangThai != TrangThaiChoXuLy
                        orderby pdk.NgayDangKy descending
                        select new LichSuTiepNhanDTO
                        {
                            MaPhieuDK = pdk.MaPhieuDK,
                            MaPhieuKhamBenh = pkb != null ? pkb.MaPhieuKhamBenh : (int?)null,
                            HinhThucDangKy = pdk.HinhThucDangKy ?? HinhThucOffline,
                            NgayDangKy = pdk.NgayDangKy ?? DateTime.Now,
                            NgayKham = pkb != null ? pkb.NgayLap : null,
                            MaBN = bn.MaBN,
                            HoTen = bn.HoTen ?? "",
                            CoBHYT = bn.BHYT,
                            TrangThai = pkb != null ? (pkb.TrangThai ?? "") : (pdk.TrangThai ?? ""),
                            TenPhong = p != null ? p.TenPhong : "",
                            TenKhoa = k != null ? k.TenKhoa : "",
                            STT = pkb != null ? pkb.STT : null
                        };

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<DichVuKhamDTO>> GetDanhSachDichVuKhamAsync()
        {
            var query = from dv in _context.Set<DichVu>()
                        where dv.MaLoaiDV == "LDV01" && dv.TrangThai == true
                        select new DichVuKhamDTO
                        {
                            MaDV = dv.MaDV,
                            TenDV = dv.TenDV ?? "",
                            GiaDichVu = dv.GiaDichVu,
                            CoBHYT = dv.CoBHYT
                        };
            return await query.ToListAsync();
        }

        public async Task<IEnumerable<PhongKhamVangDTO>> GetPhongKhamVangNhatAsync(string maDV)
        {
            var today = DateTime.Today;

            var query = from p in _context.Set<Phong>()
                        where p.TrangThai == true
                        select new PhongKhamVangDTO
                        {
                            MaPhong = p.MaPhong,
                            TenPhong = p.TenPhong ?? "",
                            SoNguoiCho = _context.Set<PhieuKhamBenh>().Count(pkb =>
                                pkb.MaPhong == p.MaPhong
                                && pkb.NgayLap.HasValue
                                && pkb.NgayLap.Value.Date == today
                                && pkb.TrangThai == TrangThaiChoKham)
                        };

            var ds = await query.ToListAsync();
            return ds.OrderBy(x => x.SoNguoiCho).ThenBy(x => x.TenPhong);
        }

        public async Task<XacNhanResultDTO> XacNhanDichVuKhamAsync(XacNhanDichVuDTO request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var pdk = await _context.Set<PhieuDangKy>().FirstOrDefaultAsync(x => x.MaPhieuDK == request.MaPhieuDK);
                if (pdk == null || pdk.TrangThai != TrangThaiChoXuLy)
                {
                    return new XacNhanResultDTO { Success = false, Message = "Phiếu đăng ký không hợp lệ hoặc đã xử lý." };
                }

                var bn = await _context.Set<BenhNhan>().FirstOrDefaultAsync(x => x.MaBN == pdk.MaKH);
                var dv = await _context.Set<DichVu>().FirstOrDefaultAsync(x => x.MaDV == request.MaDV);
                var phong = await _context.Set<Phong>().FirstOrDefaultAsync(x => x.MaPhong == request.MaPhong);
                if (bn == null || dv == null || phong == null)
                {
                    return new XacNhanResultDTO { Success = false, Message = "Thông tin không hợp lệ." };
                }

                var khoa = phong.MaKhoa.HasValue
                    ? await _context.Set<Khoa>().FirstOrDefaultAsync(x => x.MaKhoa == phong.MaKhoa.Value)
                    : null;

                decimal tienBHYTChiTra = 0;
                decimal tienBenhNhanTra = dv.GiaDichVu;
                decimal tongTienGoc = dv.GiaDichVu;
                var hasBHYT = bn.BHYT;

                if (hasBHYT && dv.CoBHYT)
                {
                    tienBHYTChiTra = dv.GiaDichVu * (bn.MucHuongBHYT ?? 0) / 100;
                    tienBenhNhanTra = dv.GiaDichVu - tienBHYTChiTra;
                }

                var requirePayment = tienBenhNhanTra > 0;
                var trangThaiKham = requirePayment ? TrangThaiChoThanhToan : TrangThaiChoKham;

                int? sttPhong = null;
                var today = DateTime.Today;

                if (!requirePayment)
                {
                    sttPhong = await _context.Set<PhieuKhamBenh>()
                        .Where(x => x.MaPhong == request.MaPhong && x.NgayLap.HasValue && x.NgayLap.Value.Date == today)
                        .Select(x => x.STT ?? 0)
                        .DefaultIfEmpty()
                        .MaxAsync() + 1;
                }

                var pkb = new PhieuKhamBenh
                {
                    MaPhieuDK = pdk.MaPhieuDK,
                    MaBN = bn.MaBN,
                    MaPhong = request.MaPhong,
                    STT = sttPhong,
                    LyDoDenKham = request.LyDo,
                    NgayLap = DateTime.Now,
                    TrangThai = trangThaiKham
                };
                await _context.Set<PhieuKhamBenh>().AddAsync(pkb);
                await _context.SaveChangesAsync();

                if (requirePayment)
                {
                    var hd = await _context.Set<HoaDon>()
                        .FirstOrDefaultAsync(x => x.MaPhieuDK == pdk.MaPhieuDK && x.MaBN == bn.MaBN && x.MaPhieuKhamBenh == null);
                    if (hd == null)
                    {
                        hd = new HoaDon
                        {
                            MaBN = bn.MaBN,
                            MaPhieuDK = pdk.MaPhieuDK,
                            TrangThaiThanhToan = TrangThaiChuaThanhToan
                        };
                        await _context.Set<HoaDon>().AddAsync(hd);
                        await _context.SaveChangesAsync();
                    }

                    hd.MaPhieuKhamBenh = pkb.MaPhieuKhamBenh;
                    hd.TongTienGoc = tongTienGoc;
                    hd.TongTienBHYTChiTra = tienBHYTChiTra;
                    hd.TongTienBenhNhanTra = tienBenhNhanTra;
                    hd.TrangThaiThanhToan = TrangThaiChuaThanhToan;

                    var cthd = await _context.Set<CT_HoaDon_DV>()
                        .FirstOrDefaultAsync(x => x.MaHD == hd.MaHD && x.MaDV == dv.MaDV);
                    if (cthd == null)
                    {
                        cthd = new CT_HoaDon_DV
                        {
                            MaHD = hd.MaHD,
                            MaDV = dv.MaDV
                        };
                        await _context.Set<CT_HoaDon_DV>().AddAsync(cthd);
                    }

                    cthd.DonGia = dv.GiaDichVu;
                    cthd.TongTienGoc = tongTienGoc;
                    cthd.TienBHYTChiTra = tienBHYTChiTra;
                    cthd.TienBenhNhanTra = tienBenhNhanTra;
                    cthd.TrangThaiThanhToan = TrangThaiChuaThanhToan;
                }

                pdk.TrangThai = TrangThaiDaTiepNhan;
                _context.Set<PhieuDangKy>().Update(pdk);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new XacNhanResultDTO
                {
                    Success = true,
                    Message = requirePayment ? "Bệnh nhân cần đến quầy thu ngân để thanh toán." : "Tiếp nhận thành công.",
                    MaPhieuKham = pkb.MaPhieuKhamBenh,
                    STT = sttPhong,
                    TenPhong = phong.TenPhong ?? "",
                    TenKhoa = khoa?.TenKhoa ?? "",
                    RequirePayment = requirePayment
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new XacNhanResultDTO { Success = false, Message = "Lỗi hệ thống: " + ex.Message };
            }
        }

        private async Task<BenhNhan> FindOrCreateBenhNhanAsync(DangKyKhamTuTheDTO request)
        {
            var ngaySinh = GetSafeDate(request.NgaySinh) ?? new DateTime(1900, 1, 1);
            var hanSuDungBHYT = GetSafeDate(request.HanSuDungBHYT);

            var benhNhan = await _context.Set<BenhNhan>().FirstOrDefaultAsync(x =>
                (!string.IsNullOrEmpty(request.CCCD) && x.CCCD == request.CCCD)
                || (!string.IsNullOrEmpty(request.SoTheBHYT) && x.SoTheBHYT == request.SoTheBHYT)
                || (x.HoTen == request.HoTen && x.NgaySinh == ngaySinh));

            if (benhNhan == null)
            {
                benhNhan = new BenhNhan
                {
                    MaBN = await GenerateMaBNAsync(),
                    HoTen = request.HoTen,
                    CCCD = EmptyToNull(request.CCCD),
                    SDT = EmptyToNull(request.SDT),
                    NgaySinh = ngaySinh,
                    GioiTinh = EmptyToNull(request.GioiTinh),
                    DiaChi = EmptyToNull(request.DiaChi),
                    BHYT = request.LoaiThe.Equals("BHYT", StringComparison.OrdinalIgnoreCase) || request.BHYT,
                    SoTheBHYT = EmptyToNull(request.SoTheBHYT),
                    HanSuDungBHYT = hanSuDungBHYT,
                    MucHuongBHYT = request.MucHuongBHYT,
                    TuyenKham = EmptyToNull(request.TuyenKham)
                };
                await _context.Set<BenhNhan>().AddAsync(benhNhan);
            }
            else
            {
                benhNhan.HoTen = string.IsNullOrWhiteSpace(request.HoTen) ? benhNhan.HoTen : request.HoTen;
                benhNhan.CCCD = EmptyToNull(request.CCCD) ?? benhNhan.CCCD;
                benhNhan.SDT = EmptyToNull(request.SDT) ?? benhNhan.SDT;
                benhNhan.NgaySinh = ngaySinh;
                benhNhan.GioiTinh = EmptyToNull(request.GioiTinh) ?? benhNhan.GioiTinh;
                benhNhan.DiaChi = EmptyToNull(request.DiaChi) ?? benhNhan.DiaChi;

                if (request.LoaiThe.Equals("BHYT", StringComparison.OrdinalIgnoreCase) || request.BHYT)
                {
                    benhNhan.BHYT = true;
                    benhNhan.SoTheBHYT = EmptyToNull(request.SoTheBHYT) ?? benhNhan.SoTheBHYT;
                    benhNhan.HanSuDungBHYT = hanSuDungBHYT ?? benhNhan.HanSuDungBHYT;
                    benhNhan.MucHuongBHYT = request.MucHuongBHYT ?? benhNhan.MucHuongBHYT;
                    benhNhan.TuyenKham = EmptyToNull(request.TuyenKham) ?? benhNhan.TuyenKham;
                }
            }

            await _context.SaveChangesAsync();
            return benhNhan;
        }

        private async Task<Phong?> FindQuayTiepTanVangNhatAsync()
        {
            var today = DateTime.Today;

            var dsQuay = await _context.Set<Phong>()
                .Where(x => x.TrangThai == true && x.MaLoaiPhong == 1)
                .Select(x => new
                {
                    Phong = x,
                    SoNguoiCho = _context.Set<PhieuDangKy>().Count(pdk =>
                        pdk.MaPhong == x.MaPhong
                        && pdk.NgayDangKy.HasValue
                        && pdk.NgayDangKy.Value.Date == today
                        && pdk.TrangThai == TrangThaiChoXuLy
                        && pdk.HinhThucDangKy == HinhThucOffline)
                })
                .OrderBy(x => x.SoNguoiCho)
                .ThenBy(x => x.Phong.TenPhong)
                .ToListAsync();

            return dsQuay.FirstOrDefault()?.Phong;
        }

        private async Task<string> GenerateMaBNAsync()
        {
            var existing = await _context.Set<BenhNhan>()
                .Where(x => x.MaBN.StartsWith("KH"))
                .Select(x => x.MaBN)
                .ToListAsync();

            var maxNumber = existing
                .Select(x => int.TryParse(x.Substring(2), out var number) ? number : 0)
                .DefaultIfEmpty()
                .Max();

            return "KH" + (maxNumber + 1).ToString("D4");
        }

        private static DateTime? GetSafeDate(DateTime? value)
        {
            return value.HasValue && value.Value.Year > 1753 ? value.Value.Date : null;
        }

        private static string? EmptyToNull(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
