using Microsoft.EntityFrameworkCore;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.BacSi;
using QL_KCB.Domain.Entities;
using QL_KCB.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QL_KCB.Infrastructure.Services
{
    public class BacSiService : IBacSiService
    {
        private const string ChoKham = "Chờ khám";
        private const string DangKham = "Đang khám";
        private const string HoanThanh = "Hoàn thành";
        private const string ChoThanhToan = "Chờ thanh toán";
        private const string ChuaThanhToan = "Chưa thanh toán";
        private const string DaThanhToan = "Đã thanh toán";
        private const string ChoCanLamSang = "Chờ cận lâm sàng";
        private const string DaCoKetQuaCls = "Đã có kết quả CLS";
        private const string ChuaThucHien = "Chưa thực hiện";
        private const string ChuaPhat = "Chưa phát";

        private readonly AppDbContext _context;

        public BacSiService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PhieuKhamBenhInfoDTO>> GetDanhSachPhieuKhamAsync(string maBS, string trangThai)
        {
            var nhanVien = await _context.Set<NhanVien>().FirstOrDefaultAsync(x => x.MaNV == maBS);
            var maPhongBS = nhanVien?.MaPhong ?? 0;
            var today = DateTime.Today;

            var query = from pkb in _context.Set<PhieuKhamBenh>()
                        join bn in _context.Set<BenhNhan>() on pkb.MaBN equals bn.MaBN
                        where pkb.NgayLap.HasValue && pkb.NgayLap.Value.Date == today
                        select new { pkb, bn };

            if (trangThai == ChoKham)
            {
                query = query.Where(x => x.pkb.MaPhong == maPhongBS && x.pkb.TrangThai == ChoKham);
            }
            else if (trangThai == HoanThanh)
            {
                query = query.Where(x => x.pkb.MaBacSiKham == maBS && x.pkb.TrangThai == HoanThanh);
            }
            else
            {
                query = query.Where(x => x.pkb.MaBacSiKham == maBS &&
                    (x.pkb.TrangThai == DangKham || x.pkb.TrangThai == ChoThanhToan ||
                     x.pkb.TrangThai == ChoCanLamSang || x.pkb.TrangThai == DaCoKetQuaCls));
            }

            var result = await query.ToListAsync();

            if (trangThai == ChoKham)
            {
                result = result.OrderBy(x => x.pkb.STT).ThenBy(x => x.pkb.NgayLap).ToList();
            }
            else if (trangThai == HoanThanh)
            {
                result = result.OrderByDescending(x => x.pkb.NgayLap).ToList();
            }
            else
            {
                result = result.OrderBy(x => x.pkb.TrangThai == DaCoKetQuaCls ? 1 : x.pkb.TrangThai == DangKham ? 2 : 3)
                    .ThenBy(x => x.pkb.NgayLap)
                    .ToList();
            }

            return result.Select(x => new PhieuKhamBenhInfoDTO
            {
                MaPhieuKhamBenh = x.pkb.MaPhieuKhamBenh,
                MaBN = x.bn.MaBN,
                STT = x.pkb.STT ?? 0,
                LyDoDenKham = x.pkb.LyDoDenKham,
                TrangThai = x.pkb.TrangThai ?? "",
                TenBN = x.bn.HoTen ?? "",
                GioiTinh = x.bn.GioiTinh,
                Tuoi = DateTime.Now.Year - x.bn.NgaySinh.Year
            });
        }

        public async Task<ThongTinChiTietKhamDTO?> GetThongTinChiTietAsync(int maPhieu)
        {
            var pkb = await _context.Set<PhieuKhamBenh>().Include(x => x.BenhNhan).FirstOrDefaultAsync(x => x.MaPhieuKhamBenh == maPhieu);
            if (pkb == null || pkb.BenhNhan == null)
            {
                return null;
            }

            var bn = pkb.BenhNhan;
            var sl = await _context.Set<PhieuKhamSangLoc>().FirstOrDefaultAsync(x => x.MaPhieuKhamBenh == maPhieu);
            var bs = await _context.Set<NhanVien>().FirstOrDefaultAsync(x => x.MaNV == pkb.MaBacSiKham);
            var hd = await _context.Set<HoaDon>().OrderBy(x => x.MaHD).FirstOrDefaultAsync(x => x.MaPhieuKhamBenh == maPhieu);

            var phiKham = 0m;
            if (hd != null)
            {
                var ct = await _context.Set<CT_HoaDon_DV>().OrderBy(x => x.MaCTHD).FirstOrDefaultAsync(x => x.MaHD == hd.MaHD);
                phiKham = ct?.TienBenhNhanTra ?? 0;
            }

            var dto = new ThongTinChiTietKhamDTO
            {
                MaPhieuKhamBenh = pkb.MaPhieuKhamBenh,
                MaBN = pkb.MaBN,
                TenBN = bn.HoTen ?? "",
                GioiTinh = bn.GioiTinh,
                NgaySinhStr = bn.NgaySinh.ToString("dd/MM/yyyy"),
                Tuoi = DateTime.Now.Year - bn.NgaySinh.Year,
                DiaChi = bn.DiaChi ?? "Chưa cập nhật",
                SoDienThoai = bn.SDT ?? "Chưa cập nhật",
                CCCD = bn.CCCD ?? "Chưa cập nhật",
                BHYT = bn.BHYT,
                SoTheBHYT = bn.SoTheBHYT ?? "",
                HanSuDungBHYTStr = bn.HanSuDungBHYT?.ToString("dd/MM/yyyy") ?? "",
                MucHuongBHYT = bn.MucHuongBHYT ?? 0,
                LyDoDenKham = pkb.LyDoDenKham,
                TrieuChung = pkb.TrieuChung,
                KetLuan = pkb.KetLuan,
                TrangThai = pkb.TrangThai ?? "",
                TenBS = bs?.HoTen ?? "Bác sĩ điều trị",
                DaThanhToanKham = hd == null || hd.TrangThaiThanhToan == DaThanhToan,
                PhiKham = phiKham,
                ChieuCao = sl?.ChieuCao,
                CanNang = sl?.CanNang,
                NhietDo = sl?.NhietDo,
                HuyetApTamThu = sl?.HuyetApTamThu,
                HuyetApTamTruong = sl?.HuyetApTamTruong,
                Mach = sl?.Mach,
                NhipTho = sl?.NhipTho,
                SpO2 = sl?.SpO2,
                DanDo = pkb.DanDo,
                NgayTaiKhamStr = pkb.NgayTaiKham?.ToString("yyyy-MM-dd") ?? ""
            };

            var benhs = await (from ct in _context.Set<ChiTietChanDoan>()
                               join b in _context.Set<DanhMucBenh>() on ct.MaBenh equals b.MaBenh
                               where ct.MaPhieuKhamBenh == maPhieu
                               select new { ct.MaBenh, b.TenBenh }).ToListAsync();
            dto.DanhSachBenh.AddRange(benhs);

            var thuocs = await (from dt in _context.Set<DonThuoc>()
                                join ct in _context.Set<ChiTietDonThuoc>() on dt.MaDonThuoc equals ct.MaDonThuoc
                                join t in _context.Set<Thuoc>() on ct.MaThuoc equals t.MaThuoc
                                where dt.MaPhieuKhamBenh == maPhieu
                                select new
                                {
                                    ct.MaThuoc,
                                    t.TenThuoc,
                                    ct.SoLuongSang,
                                    ct.SoLuongTrua,
                                    ct.SoLuongChieu,
                                    ct.SoLuongToi,
                                    ct.SoNgayDung,
                                    ct.SoLuong,
                                    ct.GhiChu
                                }).ToListAsync();
            dto.DanhSachThuoc.AddRange(thuocs);

            var dichVus = await (from pc in _context.Set<PhieuChiDinh>()
                                 join ct in _context.Set<ChiTietChiDinh>() on pc.MaPhieuChiDinh equals ct.MaPhieuChiDinh
                                 join dv in _context.Set<DichVu>() on ct.MaDV equals dv.MaDV
                                 where pc.MaPhieuKhamBenh == maPhieu
                                 select new { ct.MaDV, dv.TenDV, Gia = ct.DonGia, GiaDichVu = ct.DonGia, pc.MaPhong }).ToListAsync();
            dto.DanhSachDichVu.AddRange(dichVus);

            var strMaPhieu = maPhieu.ToString();
            var ketQuaCLS = await (from kq in _context.Set<KetQuaCLS>()
                                   join dv in _context.Set<DichVu>() on kq.MaDV equals dv.MaDV
                                   join nv in _context.Set<NhanVien>() on kq.MaBacSiThucHien equals nv.MaNV into nvs
                                   from nv in nvs.DefaultIfEmpty()
                                   where kq.MaPhieuKhamBenh == strMaPhieu
                                   select new KetQuaCLSDTO
                                   {
                                       MaKetQua = kq.MaKetQua,
                                       MaDV = kq.MaDV ?? "",
                                       TenDV = dv.TenDV ?? "",
                                       TrangThai = kq.TrangThai ?? "",
                                       NoiDungKetQua = kq.NoiDungKetQua ?? "",
                                       FileKetQua = kq.FileKetQua ?? "",
                                       NguoiThucHien = nv != null ? nv.HoTen : "",
                                       NgayThucHienStr = kq.NgayThucHien.HasValue ? kq.NgayThucHien.Value.ToString("dd/MM/yyyy HH:mm") : ""
                                   }).ToListAsync();
            dto.KetQuaCLS.AddRange(ketQuaCLS);

            return dto;
        }

        public async Task<PhieuKhamBenhInfoDTO?> TiepNhanAsync(int maPhieu, string maBS)
        {
            var pkb = await _context.Set<PhieuKhamBenh>().Include(x => x.BenhNhan).FirstOrDefaultAsync(x => x.MaPhieuKhamBenh == maPhieu);
            if (pkb == null)
            {
                return null;
            }

            pkb.TrangThai = DangKham;
            pkb.MaBacSiKham = maBS;
            await _context.SaveChangesAsync();

            return new PhieuKhamBenhInfoDTO
            {
                MaPhieuKhamBenh = pkb.MaPhieuKhamBenh,
                MaBN = pkb.MaBN,
                STT = pkb.STT ?? 0,
                TenBN = pkb.BenhNhan?.HoTen ?? "",
                GioiTinh = pkb.BenhNhan?.GioiTinh,
                Tuoi = pkb.BenhNhan != null ? DateTime.Now.Year - pkb.BenhNhan.NgaySinh.Year : 0,
                LyDoDenKham = pkb.LyDoDenKham,
                TrangThai = pkb.TrangThai ?? ""
            };
        }

        public async Task<bool> LuuKhamBenhAsync(KhamBenhViewModelDTO model, string maBS)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var pkb = await _context.Set<PhieuKhamBenh>().FirstOrDefaultAsync(x => x.MaPhieuKhamBenh == model.MaPhieuKhamBenh);
                if (pkb == null)
                {
                    return false;
                }

                pkb.TrieuChung = model.TrieuChung;
                pkb.KetLuan = model.KetLuan;
                pkb.DanDo = model.DanDo;
                pkb.NgayTaiKham = model.NgayTaiKham;
                pkb.MaBacSiKham = maBS;

                await UpsertSinhHieuAsync(model, pkb.MaPhieuKhamBenh, maBS, pkb.MaPhong);
                await ReplaceChanDoanAsync(model, pkb.MaPhieuKhamBenh);

                var hoaDon = await GetOrCreateHoaDonAsync(pkb);

                if (model.YeuCauCanLamSang)
                {
                    await TaoChiDinhClsAsync(model, pkb, maBS, hoaDon);
                }
                else
                {
                    await TaoDonThuocAsync(model, pkb, hoaDon);
                }

                await _context.SaveChangesAsync();
                await RecalculateHoaDonAsync(hoaDon);

                pkb.TrangThai = ResolveTrangThaiSauLuu(model, hoaDon);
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

        private async Task UpsertSinhHieuAsync(KhamBenhViewModelDTO model, int maPhieuKham, string maBS, int? maPhong)
        {
            var sl = await _context.Set<PhieuKhamSangLoc>().FirstOrDefaultAsync(x => x.MaPhieuKhamBenh == maPhieuKham);
            if (sl == null)
            {
                sl = new PhieuKhamSangLoc { MaPhieuKhamBenh = maPhieuKham };
                await _context.Set<PhieuKhamSangLoc>().AddAsync(sl);
            }

            sl.ChieuCao = model.ChieuCao;
            sl.CanNang = model.CanNang;
            sl.NhietDo = model.NhietDo;
            sl.HuyetApTamThu = model.HuyetApTamThu;
            sl.HuyetApTamTruong = model.HuyetApTamTruong;
            sl.Mach = model.Mach;
            sl.NhipTho = model.NhipTho;
            sl.SpO2 = model.SpO2;
            sl.MaBacSiKham = maBS;
            sl.MaPhong = maPhong;
        }

        private async Task ReplaceChanDoanAsync(KhamBenhViewModelDTO model, int maPhieuKham)
        {
            var old = await _context.Set<ChiTietChanDoan>().Where(x => x.MaPhieuKhamBenh == maPhieuKham).ToListAsync();
            _context.Set<ChiTietChanDoan>().RemoveRange(old);

            foreach (var maBenh in model.DanhSachMaBenh?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct() ?? Enumerable.Empty<string>())
            {
                await _context.Set<ChiTietChanDoan>().AddAsync(new ChiTietChanDoan
                {
                    MaPhieuKhamBenh = maPhieuKham,
                    MaBenh = maBenh,
                    LoaiBenh = "Bệnh chính",
                    GiaiDoan = false
                });
            }
        }

        private async Task<HoaDon> GetOrCreateHoaDonAsync(PhieuKhamBenh pkb)
        {
            var hoaDon = await _context.Set<HoaDon>().OrderByDescending(x => x.MaHD).FirstOrDefaultAsync(x => x.MaPhieuKhamBenh == pkb.MaPhieuKhamBenh);
            if (hoaDon != null)
            {
                return hoaDon;
            }

            hoaDon = new HoaDon
            {
                MaBN = pkb.MaBN,
                MaPhieuKhamBenh = pkb.MaPhieuKhamBenh,
                MaPhieuDK = pkb.MaPhieuDK,
                NgayThanhToan = null,
                TongTienGoc = 0,
                TongTienBHYTChiTra = 0,
                TongTienBenhNhanTra = 0,
                TrangThaiThanhToan = ChuaThanhToan
            };

            await _context.Set<HoaDon>().AddAsync(hoaDon);
            await _context.SaveChangesAsync();
            return hoaDon;
        }

        private async Task TaoChiDinhClsAsync(KhamBenhViewModelDTO model, PhieuKhamBenh pkb, string maBS, HoaDon hoaDon)
        {
            var bn = await _context.Set<BenhNhan>().FirstAsync(x => x.MaBN == pkb.MaBN);
            var chiDinhs = model.ChiDinhs?.Where(x => !string.IsNullOrWhiteSpace(x.MaDV)).ToList() ?? new List<ChiDinhViewModelDTO>();

            foreach (var group in chiDinhs.GroupBy(x => x.MaPhong > 0 ? x.MaPhong : 0))
            {
                var maPhong = group.Key > 0 ? group.Key : await FindPhongThucHienAsync(group.First().MaDV);
                var phieuChiDinh = new PhieuChiDinh
                {
                    MaPhieuKhamBenh = pkb.MaPhieuKhamBenh,
                    MaBacSiChiDinh = maBS,
                    NgayChiDinh = DateTime.Now,
                    TrangThai = ChoThanhToan,
                    TongTien = 0,
                    MaPhong = maPhong
                };
                await _context.Set<PhieuChiDinh>().AddAsync(phieuChiDinh);
                await _context.SaveChangesAsync();

                foreach (var item in group)
                {
                    var dichVu = await _context.Set<DichVu>().FirstOrDefaultAsync(x => x.MaDV == item.MaDV);
                    if (dichVu == null)
                    {
                        continue;
                    }

                    var donGia = dichVu.GiaDichVu;
                    phieuChiDinh.TongTien = (phieuChiDinh.TongTien ?? 0) + donGia;

                    await _context.Set<ChiTietChiDinh>().AddAsync(new ChiTietChiDinh
                    {
                        MaPhieuChiDinh = phieuChiDinh.MaPhieuChiDinh,
                        MaDV = dichVu.MaDV,
                        DonGia = donGia,
                        TrangThai = ChuaThucHien
                    });

                    var bhytTra = bn.BHYT && dichVu.CoBHYT ? donGia * (bn.MucHuongBHYT ?? 0) / 100m : 0;
                    await _context.Set<CT_HoaDon_DV>().AddAsync(new CT_HoaDon_DV
                    {
                        MaHD = hoaDon.MaHD,
                        MaDV = dichVu.MaDV,
                        DonGia = donGia,
                        TongTienGoc = donGia,
                        TienBHYTChiTra = bhytTra,
                        TienBenhNhanTra = donGia - bhytTra,
                        TrangThaiThanhToan = ChuaThanhToan
                    });
                }
            }
        }

        private async Task TaoDonThuocAsync(KhamBenhViewModelDTO model, PhieuKhamBenh pkb, HoaDon hoaDon)
        {
            var donThuocItems = model.DonThuoc?.Where(x => !string.IsNullOrWhiteSpace(x.MaThuoc)).ToList() ?? new List<DonThuocViewModelDTO>();
            if (donThuocItems.Count == 0)
            {
                return;
            }

            var bn = await _context.Set<BenhNhan>().FirstAsync(x => x.MaBN == pkb.MaBN);
            var donThuoc = new DonThuoc
            {
                MaPhieuKhamBenh = pkb.MaPhieuKhamBenh,
                NgayKe = DateTime.Now,
                LoiDanBS = model.DanDo,
                TrangThai = ChuaPhat
            };
            await _context.Set<DonThuoc>().AddAsync(donThuoc);
            await _context.SaveChangesAsync();

            foreach (var item in donThuocItems)
            {
                var thuoc = await _context.Set<Thuoc>().FirstOrDefaultAsync(x => x.MaThuoc == item.MaThuoc);
                if (thuoc == null)
                {
                    continue;
                }

                var tongSoLuong = item.TongSoLuong > 0
                    ? item.TongSoLuong
                    : (int)Math.Ceiling((item.SoLuongSang + item.SoLuongTrua + item.SoLuongChieu + item.SoLuongToi) * item.SoNgayDung);
                var donGia = thuoc.GiaBan ?? 0;
                var tongGoc = donGia * tongSoLuong;
                var bhytTra = bn.BHYT && thuoc.CoBHYT ? tongGoc * (bn.MucHuongBHYT ?? 0) / 100m : 0;

                await _context.Set<ChiTietDonThuoc>().AddAsync(new ChiTietDonThuoc
                {
                    MaDonThuoc = donThuoc.MaDonThuoc,
                    MaThuoc = thuoc.MaThuoc,
                    SoLuongSang = item.SoLuongSang,
                    SoLuongTrua = item.SoLuongTrua,
                    SoLuongChieu = item.SoLuongChieu,
                    SoLuongToi = item.SoLuongToi,
                    SoNgayDung = item.SoNgayDung,
                    SoLuong = tongSoLuong,
                    DonViTinh = thuoc.DonViCoBan,
                    DonGia = donGia,
                    GhiChu = item.GhiChu
                });

                await _context.Set<CT_HoaDon_Thuoc>().AddAsync(new CT_HoaDon_Thuoc
                {
                    MaHD = hoaDon.MaHD,
                    MaDonThuoc = donThuoc.MaDonThuoc,
                    SoLuong = tongSoLuong,
                    TongTienGoc = tongGoc,
                    TienBHYTChiTra = bhytTra,
                    TienBenhNhanTra = tongGoc - bhytTra,
                    TrangThaiThanhToan = ChuaThanhToan
                });
            }
        }

        private async Task RecalculateHoaDonAsync(HoaDon hoaDon)
        {
            var ctDichVu = await _context.Set<CT_HoaDon_DV>().Where(x => x.MaHD == hoaDon.MaHD && x.TrangThaiThanhToan != "Hủy").ToListAsync();
            var ctThuoc = await _context.Set<CT_HoaDon_Thuoc>().Where(x => x.MaHD == hoaDon.MaHD && x.TrangThaiThanhToan != "Hủy").ToListAsync();

            hoaDon.TongTienGoc = ctDichVu.Sum(x => x.TongTienGoc) + ctThuoc.Sum(x => x.TongTienGoc);
            hoaDon.TongTienBHYTChiTra = ctDichVu.Sum(x => x.TienBHYTChiTra ?? 0) + ctThuoc.Sum(x => x.TienBHYTChiTra ?? 0);
            hoaDon.TongTienBenhNhanTra = ctDichVu.Sum(x => x.TienBenhNhanTra) + ctThuoc.Sum(x => x.TienBenhNhanTra);
            hoaDon.TrangThaiThanhToan = hoaDon.TongTienBenhNhanTra > 0 ? ChuaThanhToan : DaThanhToan;
            hoaDon.NgayThanhToan = hoaDon.TrangThaiThanhToan == DaThanhToan ? DateTime.Now : null;
        }

        private static string ResolveTrangThaiSauLuu(KhamBenhViewModelDTO model, HoaDon hoaDon)
        {
            if (model.YeuCauCanLamSang)
            {
                return hoaDon.TrangThaiThanhToan == DaThanhToan ? ChoCanLamSang : ChoThanhToan;
            }

            var hasThuoc = model.DonThuoc?.Any(x => !string.IsNullOrWhiteSpace(x.MaThuoc)) == true;
            if (hasThuoc)
            {
                return hoaDon.TrangThaiThanhToan == DaThanhToan ? "Chờ lấy thuốc" : ChoThanhToan;
            }

            return HoanThanh;
        }

        private async Task<int> FindPhongThucHienAsync(string maDV)
        {
            var dichVu = await _context.Set<DichVu>().FirstOrDefaultAsync(x => x.MaDV == maDV);
            var query = _context.Set<Phong>().Where(x => x.TrangThai == true);
            if (dichVu != null)
            {
                query = query.Where(x => x.MaKhoa == null || x.MaKhoa == 0 || x.MaKhoa == GetDichVuKhoa(dichVu));
            }

            var phong = await query.OrderBy(x => _context.Set<PhieuChiDinh>().Count(p => p.MaPhong == x.MaPhong && p.TrangThai != HoanThanh))
                .ThenBy(x => x.TenPhong)
                .FirstOrDefaultAsync();

            return phong?.MaPhong ?? 0;
        }

        private static int? GetDichVuKhoa(DichVu dichVu)
        {
            return null;
        }

        public async Task<IEnumerable<dynamic>> GetDanhSachBenhNhanAsync()
        {
            var data = await _context.Set<BenhNhan>()
                .Select(bn => new
                {
                    bn.MaBN,
                    bn.HoTen,
                    bn.GioiTinh,
                    NgaySinh = bn.NgaySinh.ToString("yyyy-MM-dd"),
                    Tuoi = DateTime.Now.Year - bn.NgaySinh.Year,
                    bn.SDT,
                    bn.CCCD,
                    bn.DiaChi,
                    bn.BHYT,
                    bn.SoTheBHYT
                }).OrderBy(x => x.MaBN).ToListAsync();
            return data;
        }

        public async Task<IEnumerable<dynamic>> GetLichSuKhamToanDienAsync(string maBN)
        {
            var data = await (from pkb in _context.Set<PhieuKhamBenh>()
                              join bn in _context.Set<BenhNhan>() on pkb.MaBN equals bn.MaBN
                              where pkb.MaBN == maBN && pkb.TrangThai == HoanThanh
                              select new
                              {
                                  pkb.MaPhieuKhamBenh,
                                  NgayKham = pkb.NgayLap,
                                  pkb.LyDoDenKham,
                                  pkb.TrieuChung,
                                  pkb.KetLuan,
                                  pkb.DanDo,
                                  BacSi = _context.Set<NhanVien>().Where(nv => nv.MaNV == pkb.MaBacSiKham).Select(nv => nv.HoTen).FirstOrDefault(),
                                  ChanDoan = _context.Set<ChiTietChanDoan>()
                                      .Where(cd => cd.MaPhieuKhamBenh == pkb.MaPhieuKhamBenh)
                                      .Join(_context.Set<DanhMucBenh>(), cd => cd.MaBenh, b => b.MaBenh, (cd, b) => b.TenBenh)
                                      .ToList(),
                                  Thuoc = (from dt in _context.Set<DonThuoc>()
                                           join ctdt in _context.Set<ChiTietDonThuoc>() on dt.MaDonThuoc equals ctdt.MaDonThuoc
                                           join t in _context.Set<Thuoc>() on ctdt.MaThuoc equals t.MaThuoc
                                           where dt.MaPhieuKhamBenh == pkb.MaPhieuKhamBenh
                                           select new
                                           {
                                               t.TenThuoc,
                                               ctdt.SoLuong,
                                               ctdt.DonViTinh,
                                               CachDung = $"Sáng {ctdt.SoLuongSang}, Trưa {ctdt.SoLuongTrua}, Chiều {ctdt.SoLuongChieu}, Tối {ctdt.SoLuongToi} - Trong {ctdt.SoNgayDung} ngày"
                                           }).ToList(),
                                  DichVu = (from pcd in _context.Set<PhieuChiDinh>()
                                            join ctcd in _context.Set<ChiTietChiDinh>() on pcd.MaPhieuChiDinh equals ctcd.MaPhieuChiDinh
                                            join dv in _context.Set<DichVu>() on ctcd.MaDV equals dv.MaDV
                                            where pcd.MaPhieuKhamBenh == pkb.MaPhieuKhamBenh
                                            select dv.TenDV).ToList()
                              }).OrderByDescending(x => x.NgayKham).ToListAsync();
            return data;
        }

        public async Task<IEnumerable<dynamic>> GetKetQuaCLSAsync(string maPhieu)
        {
            var ketQuaCLS = await (from kq in _context.Set<KetQuaCLS>()
                                   join dv in _context.Set<DichVu>() on kq.MaDV equals dv.MaDV
                                   join nv in _context.Set<NhanVien>() on kq.MaBacSiThucHien equals nv.MaNV into nvs
                                   from nv in nvs.DefaultIfEmpty()
                                   where kq.MaPhieuKhamBenh == maPhieu
                                   select new 
                                   {
                                       kq.MaKetQua,
                                       kq.MaDV,
                                       TenDV = dv.TenDV ?? "",
                                       TrangThai = kq.TrangThai ?? "",
                                       NoiDungKetQua = kq.NoiDungKetQua ?? "",
                                       FileKetQua = kq.FileKetQua ?? "",
                                       NguoiThucHien = nv != null ? nv.HoTen : "",
                                       NgayThucHienStr = kq.NgayThucHien.HasValue ? kq.NgayThucHien.Value.ToString("dd/MM/yyyy HH:mm") : "",
                                       kq.KetQuaXN,
                                       kq.MauXN,
                                       kq.ChatLuongMau
                                   }).ToListAsync();
            return ketQuaCLS;
        }
    }
}
