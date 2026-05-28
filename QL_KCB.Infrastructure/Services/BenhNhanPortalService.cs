using Microsoft.EntityFrameworkCore;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.BenhNhanPortal;
using QL_KCB.Domain.Entities;
using QL_KCB.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QL_KCB.Infrastructure.Services
{
    public class BenhNhanPortalService : IBenhNhanPortalService
    {
        private const string Online = "Online";
        private const string ChoXuLy = "Chờ xử lý";
        private const string DaHuy = "Đã hủy";
        private const string Huy = "Hủy";
        private const string ChuaThanhToan = "Chưa thanh toán";
        private const string DaThanhToan = "Đã thanh toán";

        private readonly AppDbContext _context;

        public BenhNhanPortalService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardBenhNhanDTO> GetDashboardAsync(string maBN)
        {
            var lichKhams = await GetLichKhamAsync(maBN);
            var hoaDons = await GetHoaDonAsync(maBN);

            return new DashboardBenhNhanDTO
            {
                TongLichKham = lichKhams.Count(),
                LichChoXuLy = lichKhams.Count(x => x.TrangThai == ChoXuLy),
                HoaDonChuaThanhToan = hoaDons.Count(x => x.TrangThaiThanhToan == ChuaThanhToan && x.TongTienBenhNhanTra > 0),
                TongTienNo = hoaDons.Where(x => x.TrangThaiThanhToan == ChuaThanhToan).Sum(x => x.TongTienBenhNhanTra),
                TongTienDaChi = hoaDons.Where(x => x.TrangThaiThanhToan == DaThanhToan).Sum(x => x.TongTienBenhNhanTra),
                LichKhamSapToi = lichKhams.Where(x => x.TrangThai == ChoXuLy || x.TrangThai == "Đã xác nhận").Take(3).ToList()
            };
        }

        public async Task<BenhNhanProfileDTO?> GetProfileAsync(string maBN)
        {
            return await _context.Set<BenhNhan>()
                .Where(x => x.MaBN == maBN)
                .Select(x => new BenhNhanProfileDTO
                {
                    MaBN = x.MaBN,
                    HoTen = x.HoTen,
                    NgaySinh = x.NgaySinh,
                    GioiTinh = x.GioiTinh,
                    SDT = x.SDT,
                    Email = x.Email,
                    DiaChi = x.DiaChi,
                    CCCD = x.CCCD,
                    BHYT = x.BHYT,
                    SoTheBHYT = x.SoTheBHYT,
                    HanSuDungBHYT = x.HanSuDungBHYT,
                    TuyenKham = x.TuyenKham,
                    MucHuongBHYT = x.MucHuongBHYT
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateProfileAsync(string maBN, BenhNhanProfileDTO request)
        {
            var bn = await _context.Set<BenhNhan>().FirstOrDefaultAsync(x => x.MaBN == maBN);
            if (bn == null)
            {
                return false;
            }

            bn.HoTen = string.IsNullOrWhiteSpace(request.HoTen) ? bn.HoTen : request.HoTen.Trim();
            bn.NgaySinh = request.NgaySinh ?? bn.NgaySinh;
            bn.GioiTinh = EmptyToNull(request.GioiTinh);
            bn.SDT = EmptyToNull(request.SDT);
            bn.Email = EmptyToNull(request.Email);
            bn.DiaChi = EmptyToNull(request.DiaChi);
            bn.CCCD = EmptyToNull(request.CCCD);
            bn.BHYT = request.BHYT;
            bn.SoTheBHYT = EmptyToNull(request.SoTheBHYT);
            bn.HanSuDungBHYT = request.HanSuDungBHYT;
            bn.TuyenKham = EmptyToNull(request.TuyenKham);
            bn.MucHuongBHYT = request.MucHuongBHYT;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<KhungGioBenhNhanDTO>> GetKhungGioAsync(DateTime ngayKham)
        {
            var date = ngayKham.Date;
            var rows = await _context.Set<DanhMucKhungGio>()
                .Where(x => x.TrangThai == true)
                .Select(x => new KhungGioBenhNhanDTO
                {
                    MaKhungGio = x.MaKhungGio,
                    TenKhungGio = x.TenKhungGio,
                    GioiHanSoNguoi = x.GioiHanSoNguoi,
                    DaDangKy = _context.Set<PhieuDangKy>().Count(pdk =>
                        pdk.MaKhungGio == x.MaKhungGio
                        && pdk.NgayDangKy.HasValue
                        && pdk.NgayDangKy.Value.Date == date
                        && pdk.HinhThucDangKy == Online
                        && pdk.TrangThai != Huy
                        && pdk.TrangThai != DaHuy)
                })
                .OrderBy(x => x.TenKhungGio)
                .ToListAsync();

            var isToday = date.Date == DateTime.Today;
            var currentTime = DateTime.Now.TimeOfDay;

            foreach (var row in rows)
            {
                row.ConTrong = Math.Max(0, row.GioiHanSoNguoi - row.DaDangKy);
                row.IsFull = row.DaDangKy >= row.GioiHanSoNguoi;
                row.IsPast = false;

                if (isToday)
                {
                    var parts = row.TenKhungGio.Split('-');
                    if (parts.Length > 0 && TimeSpan.TryParse(parts[0].Trim(), out var startTime))
                    {
                        if (currentTime > startTime)
                        {
                            row.IsPast = true;
                            row.IsFull = true; // prevent booking
                            row.ConTrong = 0;
                        }
                    }
                }
            }

            return rows;
        }

        public async Task<IEnumerable<DichVuKhamDTO>> GetDichVuKhamAsync()
        {
            return await _context.Set<DichVu>()
                .Where(x => x.MaLoaiDV == "LDV01" && x.TrangThai == true)
                .OrderBy(x => x.TenDV)
                .Select(x => new DichVuKhamDTO
                {
                    MaDV = x.MaDV,
                    TenDV = x.TenDV,
                    GiaDichVu = x.GiaDichVu,
                    CoBHYT = x.CoBHYT
                })
                .ToListAsync();
        }

        public async Task<DatLichKhamOnlineResultDTO> DatLichKhamAsync(string maBN, DatLichKhamOnlineDTO request)
        {
            if (request.NgayKham.Date < DateTime.Today)
            {
                return new DatLichKhamOnlineResultDTO { Success = false, Message = "Ngày khám không được nhỏ hơn ngày hiện tại." };
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var bn = await _context.Set<BenhNhan>().FirstOrDefaultAsync(x => x.MaBN == maBN);
                var dv = await _context.Set<DichVu>().FirstOrDefaultAsync(x => x.MaDV == request.MaDV && x.TrangThai == true);
                var khungGio = await _context.Set<DanhMucKhungGio>().FirstOrDefaultAsync(x => x.MaKhungGio == request.MaKhungGio && x.TrangThai == true);
                if (bn == null || dv == null || khungGio == null)
                {
                    return new DatLichKhamOnlineResultDTO { Success = false, Message = "Thông tin đặt lịch không hợp lệ." };
                }

                var currentCount = await _context.Set<PhieuDangKy>().CountAsync(x =>
                    x.MaKhungGio == request.MaKhungGio
                    && x.NgayDangKy.HasValue
                    && x.NgayDangKy.Value.Date == request.NgayKham.Date
                    && x.HinhThucDangKy == Online
                    && x.TrangThai != Huy
                    && x.TrangThai != DaHuy);
                if (currentCount >= khungGio.GioiHanSoNguoi)
                {
                    return new DatLichKhamOnlineResultDTO { Success = false, Message = "Khung giờ đã hết chỗ đăng ký online." };
                }

                var quay = await FindQuayTiepTanVangNhatAsync(request.NgayKham.Date, request.MaKhungGio);
                if (quay == null)
                {
                    return new DatLichKhamOnlineResultDTO { Success = false, Message = "Không tìm thấy quầy tiếp tân đang mở." };
                }

                var pdk = new PhieuDangKy
                {
                    MaKH = maBN,
                    NgayDangKy = request.NgayKham.Date,
                    MaKhungGio = request.MaKhungGio,
                    HinhThucDangKy = Online,
                    TrangThai = ChoXuLy,
                    MaPhong = quay.MaPhong
                };
                await _context.Set<PhieuDangKy>().AddAsync(pdk);
                await _context.SaveChangesAsync();

                var tienBHYT = bn.BHYT && dv.CoBHYT ? dv.GiaDichVu * (bn.MucHuongBHYT ?? 0) / 100 : 0;
                var tienBenhNhan = dv.GiaDichVu - tienBHYT;
                var hd = new HoaDon
                {
                    MaBN = maBN,
                    MaPhieuDK = pdk.MaPhieuDK,
                    TongTienGoc = dv.GiaDichVu,
                    TongTienBHYTChiTra = tienBHYT,
                    TongTienBenhNhanTra = tienBenhNhan,
                    TrangThaiThanhToan = ChuaThanhToan,
                    GhiChu = string.IsNullOrWhiteSpace(request.LyDo)
                        ? $"Đặt lịch online - {dv.TenDV}"
                        : $"Đặt lịch online - {dv.TenDV}. Lý do: {request.LyDo.Trim()}"
                };
                await _context.Set<HoaDon>().AddAsync(hd);
                await _context.SaveChangesAsync();

                await _context.Set<CT_HoaDon_DV>().AddAsync(new CT_HoaDon_DV
                {
                    MaHD = hd.MaHD,
                    MaDV = dv.MaDV,
                    DonGia = dv.GiaDichVu,
                    TongTienGoc = dv.GiaDichVu,
                    TienBHYTChiTra = tienBHYT,
                    TienBenhNhanTra = tienBenhNhan,
                    TrangThaiThanhToan = ChuaThanhToan
                });

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new DatLichKhamOnlineResultDTO
                {
                    Success = true,
                    Message = "Đặt lịch khám thành công.",
                    MaPhieuDK = pdk.MaPhieuDK,
                    MaHD = hd.MaHD,
                    TenQuay = quay.TenPhong
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                var detail = ex.InnerException?.Message ?? ex.Message;
                return new DatLichKhamOnlineResultDTO { Success = false, Message = "Lỗi hệ thống: " + detail };
            }
        }

        public async Task<ThanhToanResultDTO> HuyLichAsync(string maBN, int maPhieuDK)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var pdk = await _context.Set<PhieuDangKy>()
                    .FirstOrDefaultAsync(x => x.MaPhieuDK == maPhieuDK && x.MaKH == maBN);
                if (pdk == null)
                {
                    return new ThanhToanResultDTO { Success = false, Message = "Không tìm thấy lịch khám." };
                }

                if (pdk.TrangThai != ChoXuLy)
                {
                    return new ThanhToanResultDTO { Success = false, Message = "Chỉ lịch ở trạng thái chờ xử lý mới được hủy." };
                }

                pdk.TrangThai = Huy;
                var hoaDons = await _context.Set<HoaDon>()
                    .Where(x => x.MaPhieuDK == maPhieuDK && x.MaBN == maBN)
                    .ToListAsync();
                foreach (var hd in hoaDons)
                {
                    hd.TrangThaiThanhToan = DaHuy;
                    var ctdvs = await _context.Set<CT_HoaDon_DV>().Where(x => x.MaHD == hd.MaHD).ToListAsync();
                    foreach (var ct in ctdvs)
                    {
                        ct.TrangThaiThanhToan = Huy;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return new ThanhToanResultDTO { Success = true, Message = "Hủy lịch khám thành công." };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ThanhToanResultDTO { Success = false, Message = "Lỗi hệ thống: " + ex.Message };
            }
        }

        public async Task<IEnumerable<LichKhamBenhNhanDTO>> GetLichKhamAsync(string maBN)
        {
            var query = from pdk in _context.Set<PhieuDangKy>()
                        where pdk.MaKH == maBN
                        join kg in _context.Set<DanhMucKhungGio>() on pdk.MaKhungGio equals kg.MaKhungGio into kgs
                        from kg in kgs.DefaultIfEmpty()
                        join pkb in _context.Set<PhieuKhamBenh>() on pdk.MaPhieuDK equals pkb.MaPhieuDK into pkbs
                        from pkb in pkbs.DefaultIfEmpty()
                        join p in _context.Set<Phong>() on (pkb != null ? pkb.MaPhong : pdk.MaPhong) equals p.MaPhong into ps
                        from p in ps.DefaultIfEmpty()
                        join k in _context.Set<Khoa>() on p.MaKhoa equals k.MaKhoa into ks
                        from k in ks.DefaultIfEmpty()
                        join nv in _context.Set<NhanVien>() on pkb.MaBacSiKham equals nv.MaNV into nvs
                        from nv in nvs.DefaultIfEmpty()
                        orderby pdk.NgayDangKy descending, pdk.MaPhieuDK descending
                        select new LichKhamBenhNhanDTO
                        {
                            MaPhieuDK = pdk.MaPhieuDK,
                            NgayDangKy = pdk.NgayDangKy,
                            HinhThucDangKy = pdk.HinhThucDangKy ?? "",
                            TrangThai = pdk.TrangThai ?? "",
                            MaKhungGio = pdk.MaKhungGio,
                            TenKhungGio = kg != null ? kg.TenKhungGio : null,
                            MaPhieuKhamBenh = pkb != null ? pkb.MaPhieuKhamBenh : null,
                            STT = pkb != null ? pkb.STT : pdk.STT,
                            TrangThaiKham = pkb != null ? pkb.TrangThai : null,
                            NgayKham = pkb != null ? pkb.NgayLap : null,
                            LyDoDenKham = pkb != null ? pkb.LyDoDenKham : null,
                            TenPhong = p != null ? p.TenPhong : null,
                            TenKhoa = k != null ? k.TenKhoa : null,
                            TenBacSi = nv != null ? nv.HoTen : null
                        };

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<LichSuKhamBenhNhanDTO>> GetLichSuKhamAsync(string maBN)
        {
            var query = from pkb in _context.Set<PhieuKhamBenh>()
                        where pkb.MaBN == maBN
                        join p in _context.Set<Phong>() on pkb.MaPhong equals p.MaPhong into ps
                        from p in ps.DefaultIfEmpty()
                        join k in _context.Set<Khoa>() on p.MaKhoa equals k.MaKhoa into ks
                        from k in ks.DefaultIfEmpty()
                        join nv in _context.Set<NhanVien>() on pkb.MaBacSiKham equals nv.MaNV into nvs
                        from nv in nvs.DefaultIfEmpty()
                        orderby pkb.NgayLap descending, pkb.MaPhieuKhamBenh descending
                        select new LichSuKhamBenhNhanDTO
                        {
                            MaPhieuKhamBenh = pkb.MaPhieuKhamBenh,
                            NgayKham = pkb.NgayLap,
                            LyDoDenKham = pkb.LyDoDenKham,
                            TrieuChung = pkb.TrieuChung,
                            KetLuan = pkb.KetLuan,
                            TrangThai = pkb.TrangThai ?? "",
                            TenPhong = p != null ? p.TenPhong : null,
                            TenKhoa = k != null ? k.TenKhoa : null,
                            TenBacSi = nv != null ? nv.HoTen : null
                        };

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<DonThuocBenhNhanDTO>> GetDonThuocAsync(string maBN)
        {
            var query = from dt in _context.Set<DonThuoc>()
                        join pkb in _context.Set<PhieuKhamBenh>() on dt.MaPhieuKhamBenh equals pkb.MaPhieuKhamBenh
                        join nv in _context.Set<NhanVien>() on pkb.MaBacSiKham equals nv.MaNV into nvs
                        from nv in nvs.DefaultIfEmpty()
                        where pkb.MaBN == maBN
                        orderby dt.NgayKe descending, dt.MaDonThuoc descending
                        select new DonThuocBenhNhanDTO
                        {
                            MaDonThuoc = dt.MaDonThuoc,
                            MaPhieuKhamBenh = dt.MaPhieuKhamBenh,
                            NgayKe = dt.NgayKe,
                            LoiDanBS = dt.LoiDanBS,
                            TrangThai = dt.TrangThai ?? "",
                            NgayKham = pkb.NgayLap,
                            TenBacSi = nv != null ? nv.HoTen : null
                        };

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<ChiTietDonThuocBenhNhanDTO>> GetChiTietDonThuocAsync(string maBN, int maDonThuoc)
        {
            var allowed = await (from dt in _context.Set<DonThuoc>()
                                 join pkb in _context.Set<PhieuKhamBenh>() on dt.MaPhieuKhamBenh equals pkb.MaPhieuKhamBenh
                                 where dt.MaDonThuoc == maDonThuoc && pkb.MaBN == maBN
                                 select dt.MaDonThuoc).AnyAsync();
            if (!allowed)
            {
                return Enumerable.Empty<ChiTietDonThuocBenhNhanDTO>();
            }

            return await (from ct in _context.Set<ChiTietDonThuoc>()
                          join t in _context.Set<Thuoc>() on ct.MaThuoc equals t.MaThuoc
                          where ct.MaDonThuoc == maDonThuoc
                          orderby t.TenThuoc
                          select new ChiTietDonThuocBenhNhanDTO
                          {
                              MaCTDonThuoc = ct.MaCTDonThuoc,
                              MaThuoc = ct.MaThuoc,
                              TenThuoc = t.TenThuoc,
                              SoLuongSang = ct.SoLuongSang,
                              SoLuongTrua = ct.SoLuongTrua,
                              SoLuongChieu = ct.SoLuongChieu,
                              SoLuongToi = ct.SoLuongToi,
                              SoNgayDung = ct.SoNgayDung,
                              SoLuong = ct.SoLuong,
                              DonViTinh = ct.DonViTinh ?? t.DonViCoBan,
                              DonGia = ct.DonGia ?? t.GiaBan ?? 0,
                              GhiChu = ct.GhiChu
                          }).ToListAsync();
        }

        public async Task<IEnumerable<HoaDonBenhNhanDTO>> GetHoaDonAsync(string maBN)
        {
            return await BuildHoaDonQuery(maBN)
                .OrderByDescending(x => x.NgayThanhToan ?? x.NgayKham ?? DateTime.MinValue)
                .ThenByDescending(x => x.MaHD)
                .ToListAsync();
        }

        public async Task<HoaDonChiTietBenhNhanDTO?> GetChiTietHoaDonAsync(string maBN, int maHD)
        {
            var hoaDon = await BuildHoaDonQuery(maBN).FirstOrDefaultAsync(x => x.MaHD == maHD);
            if (hoaDon == null)
            {
                return null;
            }

            var dichVus = await (from ct in _context.Set<CT_HoaDon_DV>()
                                 join dv in _context.Set<DichVu>() on ct.MaDV equals dv.MaDV
                                 where ct.MaHD == maHD
                                 select new ChiTietHoaDonDTO
                                 {
                                     MaCTHD = ct.MaCTHD,
                                     LoaiItem = "DV",
                                     MaItem = ct.MaDV ?? "",
                                     TenDV = dv.TenDV,
                                     DonGia = ct.DonGia,
                                     TongTienGoc = ct.TongTienGoc,
                                     TienBHYTChiTra = ct.TienBHYTChiTra ?? 0,
                                     TienBenhNhanTra = ct.TienBenhNhanTra,
                                     TrangThaiThanhToan = ct.TrangThaiThanhToan ?? "",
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
                                    TenDV = t.TenThuoc,
                                    DonGia = t.GiaBan ?? 0,
                                    TongTienGoc = ct.TongTienGoc,
                                    TienBHYTChiTra = ct.TienBHYTChiTra ?? 0,
                                    TienBenhNhanTra = ct.TienBenhNhanTra,
                                    TrangThaiThanhToan = ct.TrangThaiThanhToan ?? "",
                                    SoLuong = (int)ct.SoLuong
                                }).ToListAsync();

            return new HoaDonChiTietBenhNhanDTO
            {
                HoaDon = hoaDon,
                ChiTiet = dichVus.Concat(thuocs).OrderBy(x => x.LoaiItem).ThenBy(x => x.MaCTHD).ToList()
            };
        }

        public async Task<HoaDonBenhNhanDTO?> GetHoaDonChoThanhToanAsync(string maBN, int maHD)
        {
            return await BuildHoaDonQuery(maBN)
                .FirstOrDefaultAsync(x => x.MaHD == maHD && x.TrangThaiThanhToan == ChuaThanhToan && x.TongTienBenhNhanTra > 0);
        }

        public async Task<string?> GetMaBenhNhanTheoHoaDonAsync(int maHD)
        {
            return await _context.Set<HoaDon>()
                .Where(x => x.MaHD == maHD)
                .Select(x => x.MaBN)
                .FirstOrDefaultAsync();
        }

        public async Task<ThanhToanResultDTO> XacNhanThanhToanOnlineAsync(string maBN, int maHD, string phuongThuc)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var hd = await _context.Set<HoaDon>().FirstOrDefaultAsync(x => x.MaHD == maHD && x.MaBN == maBN);
                if (hd == null)
                {
                    return new ThanhToanResultDTO { Success = false, Message = "Không tìm thấy hóa đơn." };
                }

                if (hd.TrangThaiThanhToan == DaThanhToan)
                {
                    return new ThanhToanResultDTO { Success = true, Message = "Hóa đơn đã được thanh toán trước đó." };
                }

                if (hd.TrangThaiThanhToan != ChuaThanhToan)
                {
                    return new ThanhToanResultDTO { Success = false, Message = "Hóa đơn không còn ở trạng thái chờ thanh toán." };
                }

                var chiTietDichVu = await _context.Set<CT_HoaDon_DV>().Where(x => x.MaHD == maHD).ToListAsync();
                var chiTietThuoc = await _context.Set<CT_HoaDon_Thuoc>().Where(x => x.MaHD == maHD).ToListAsync();

                foreach (var ct in chiTietDichVu.Where(x => x.TrangThaiThanhToan != Huy && x.TrangThaiThanhToan != DaHuy))
                {
                    ct.TrangThaiThanhToan = DaThanhToan;
                }

                foreach (var ct in chiTietThuoc.Where(x => x.TrangThaiThanhToan != Huy && x.TrangThaiThanhToan != DaHuy))
                {
                    ct.TrangThaiThanhToan = DaThanhToan;
                }

                hd.TrangThaiThanhToan = DaThanhToan;
                hd.HinhThucThanhToan = phuongThuc;
                hd.NgayThanhToan = DateTime.Now;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return new ThanhToanResultDTO { Success = true, Message = "Thanh toán thành công." };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ThanhToanResultDTO { Success = false, Message = "Lỗi hệ thống: " + ex.Message };
            }
        }

        private IQueryable<HoaDonBenhNhanDTO> BuildHoaDonQuery(string maBN)
        {
            return from hd in _context.Set<HoaDon>()
                   where hd.MaBN == maBN
                   join pkb in _context.Set<PhieuKhamBenh>() on hd.MaPhieuKhamBenh equals pkb.MaPhieuKhamBenh into pkbs
                   from pkb in pkbs.DefaultIfEmpty()
                   select new HoaDonBenhNhanDTO
                   {
                       MaHD = hd.MaHD,
                       MaPhieuKhamBenh = hd.MaPhieuKhamBenh,
                       MaPhieuDK = hd.MaPhieuDK,
                       NgayThanhToan = hd.NgayThanhToan,
                       NgayKham = pkb != null ? pkb.NgayLap : null,
                       TongTienGoc = hd.TongTienGoc ?? 0,
                       TongTienBHYTChiTra = hd.TongTienBHYTChiTra ?? 0,
                       TongTienBenhNhanTra = hd.TongTienBenhNhanTra ?? 0,
                       TrangThaiThanhToan = hd.TrangThaiThanhToan ?? "",
                       HinhThucThanhToan = hd.HinhThucThanhToan,
                       GhiChu = hd.GhiChu
                   };
        }

        private async Task<Phong?> FindQuayTiepTanVangNhatAsync(DateTime ngayKham, int maKhungGio)
        {
            return await _context.Set<Phong>()
                .Where(x => x.MaLoaiPhong == 1 && x.TrangThai == true)
                .Select(x => new
                {
                    Phong = x,
                    SoDangKy = _context.Set<PhieuDangKy>().Count(pdk =>
                        pdk.MaPhong == x.MaPhong
                        && pdk.MaKhungGio == maKhungGio
                        && pdk.NgayDangKy.HasValue
                        && pdk.NgayDangKy.Value.Date == ngayKham
                        && pdk.HinhThucDangKy == Online
                        && pdk.TrangThai != Huy
                        && pdk.TrangThai != DaHuy)
                })
                .OrderBy(x => x.SoDangKy)
                .ThenBy(x => x.Phong.TenPhong)
                .Select(x => x.Phong)
                .FirstOrDefaultAsync();
        }

        private static string? EmptyToNull(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
