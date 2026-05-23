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
                return new PhieuKhamResultDTO { Success = false, Message = "Không tìm thấy thông tin Bệnh nhân" };

            var phieuDk = new PhieuDangKy
            {
                MaKH = request.MaBN,
                NgayDangKy = DateTime.Now,
                HinhThucDangKy = request.HinhThucDangKy ?? "Trực tiếp",
                TrangThai = "Đã tiếp nhận",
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
                TrangThai = "Chờ khám"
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

        public async Task<IEnumerable<DanhSachChoDTO>> GetDanhSachChoXacNhanAsync(DateTime tuNgay, DateTime denNgay)
        {
            var query = from pdk in _context.Set<PhieuDangKy>()
                        join bn in _context.Set<BenhNhan>() on pdk.MaKH equals bn.MaBN
                        where pdk.NgayDangKy.Date >= tuNgay.Date && pdk.NgayDangKy.Date <= denNgay.Date
                           && pdk.TrangThai == "Chờ xử lý"
                        orderby pdk.NgayDangKy descending
                        select new DanhSachChoDTO
                        {
                            MaPhieuDK = pdk.MaPhieuDK,
                            HinhThucDangKy = pdk.HinhThucDangKy ?? "Offline",
                            NgayDangKy = pdk.NgayDangKy,
                            MaBN = bn.MaBN,
                            HoTen = bn.HoTen ?? "",
                            NgaySinh = bn.NgaySinh,
                            GioiTinh = bn.GioiTinh,
                            SDT = bn.SDT,
                            CoBHYT = bn.BHYT ?? false,
                            SoTheBHYT = bn.SoTheBHYT,
                            MucHuongBHYT = bn.MucHuongBHYT,
                            TrangThai = pdk.TrangThai ?? ""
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
                            GiaDichVu = dv.GiaDichVu ?? 0,
                            CoBHYT = dv.CoBHYT ?? false
                        };
            return await query.ToListAsync();
        }

        public async Task<IEnumerable<PhongKhamVangDTO>> GetPhongKhamVangNhatAsync(string maDV)
        {
            var dichVu = await _context.Set<DichVu>().FirstOrDefaultAsync(x => x.MaDV == maDV);
            if (dichVu == null) return new List<PhongKhamVangDTO>();

            var today = DateTime.Today;

            var query = from p in _context.Set<Phong>()
                        where p.MaKhoa == dichVu.MaKhoa && p.TrangThai == true
                        select new PhongKhamVangDTO
                        {
                            MaPhong = p.MaPhong,
                            TenPhong = p.TenPhong ?? "",
                            SoNguoiCho = _context.Set<PhieuKhamBenh>().Count(pkb => pkb.MaPhong == p.MaPhong && pkb.NgayLap.Date == today && pkb.TrangThai == "Chờ khám")
                        };

            var ds = await query.ToListAsync();
            return ds.OrderBy(x => x.SoNguoiCho);
        }

        public async Task<XacNhanResultDTO> XacNhanDichVuKhamAsync(XacNhanDichVuDTO request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var pdk = await _context.Set<PhieuDangKy>().FirstOrDefaultAsync(x => x.MaPhieuDK == request.MaPhieuDK);
                if (pdk == null || pdk.TrangThai != "Chờ xử lý")
                    return new XacNhanResultDTO { Success = false, Message = "Phiếu đăng ký không hợp lệ hoặc đã xử lý." };

                var bn = await _context.Set<BenhNhan>().FirstOrDefaultAsync(x => x.MaBN == pdk.MaKH);
                var dv = await _context.Set<DichVu>().FirstOrDefaultAsync(x => x.MaDV == request.MaDV);
                var phong = await _context.Set<Phong>().FirstOrDefaultAsync(x => x.MaPhong == request.MaPhong);
                var khoa = await _context.Set<Khoa>().FirstOrDefaultAsync(x => x.MaKhoa == phong!.MaKhoa);

                if (bn == null || dv == null || phong == null)
                    return new XacNhanResultDTO { Success = false, Message = "Thông tin không hợp lệ." };

                decimal tienBHYTChiTra = 0;
                decimal tienBenhNhanTra = dv.GiaDichVu ?? 0;
                decimal tongTienGoc = dv.GiaDichVu ?? 0;
                bool hasBHYT = bn.BHYT == true;
                bool dvCoBHYT = dv.CoBHYT == true;

                if (hasBHYT && dvCoBHYT)
                {
                    tienBHYTChiTra = (dv.GiaDichVu ?? 0) * (bn.MucHuongBHYT ?? 0) / 100;
                    tienBenhNhanTra = (dv.GiaDichVu ?? 0) - tienBHYTChiTra;
                }

                bool requirePayment = tienBenhNhanTra > 0;
                string trangThaiKham = requirePayment ? "Chờ thanh toán" : "Chờ khám";

                int? sttPhong = null;
                var today = DateTime.Today;

                if (!requirePayment)
                {
                    sttPhong = await _context.Set<PhieuKhamBenh>()
                        .Where(x => x.MaPhong == request.MaPhong && x.NgayLap.Date == today)
                        .CountAsync() + 1;
                }

                var pkb = new PhieuKhamBenh
                {
                    MaPhieuDK = pdk.MaPhieuDK,
                    MaBN = bn.MaBN,
                    MaPhong = request.MaPhong,
                    STT = sttPhong,
                    LyDoDenKham = request.LyDo ?? pdk.LyDoKham,
                    NgayLap = DateTime.Now,
                    TrangThai = trangThaiKham
                };
                await _context.Set<PhieuKhamBenh>().AddAsync(pkb);
                await _context.SaveChangesAsync();

                if (requirePayment)
                {
                    var hd = new HoaDon
                    {
                        MaBN = bn.MaBN,
                        MaPhieuDK = pdk.MaPhieuDK,
                        MaPhieuKhamBenh = pkb.MaPhieuKhamBenh,
                        TongTienGoc = tongTienGoc,
                        TongTienBHYTChiTra = tienBHYTChiTra,
                        TongTienBenhNhanTra = tienBenhNhanTra,
                        TrangThaiThanhToan = "Chưa thanh toán"
                    };
                    await _context.Set<HoaDon>().AddAsync(hd);
                    await _context.SaveChangesAsync();
                    
                    var cthd = new CT_HoaDon_DV
                    {
                        MaHD = hd.MaHD,
                        MaDV = dv.MaDV,
                        DonGia = dv.GiaDichVu ?? 0,
                        TongTienGoc = tongTienGoc,
                        TienBHYTChiTra = tienBHYTChiTra,
                        TienBenhNhanTra = tienBenhNhanTra
                    };
                    await _context.Set<CT_HoaDon_DV>().AddAsync(cthd);
                }

                pdk.TrangThai = "Đã tiếp nhận";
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
    }
}
