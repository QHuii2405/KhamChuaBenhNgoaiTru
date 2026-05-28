using Microsoft.EntityFrameworkCore;
using QL_KCB.Domain.Entities;
using System.Linq;

namespace QL_KCB.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Phase 1: Proof of concept
        public DbSet<BenhNhan> BenhNhan { get; set; }

        // Phase 2: All remaining entities
        public DbSet<TaiKhoan> TaiKhoan { get; set; }
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<ChucVu> ChucVu { get; set; }
        public DbSet<Khoa> Khoa { get; set; }
        public DbSet<Phong> Phong { get; set; }
        public DbSet<DanhMucLoaiPhong> DanhMucLoaiPhong { get; set; }
        
        public DbSet<DichVu> DichVu { get; set; }
        public DbSet<LoaiDichVu> LoaiDichVu { get; set; }
        public DbSet<DanhMucBenh> DanhMucBenh { get; set; }
        
        public DbSet<DanhMucKhungGio> DanhMucKhungGio { get; set; }
        public DbSet<PhieuDangKy> PhieuDangKy { get; set; }
        
        public DbSet<PhieuKhamBenh> PhieuKhamBenh { get; set; }
        public DbSet<ChiTietChanDoan> ChiTietChanDoan { get; set; }
        public DbSet<PhieuChiDinh> PhieuChiDinh { get; set; }
        public DbSet<ChiTietChiDinh> ChiTietChiDinh { get; set; }
        public DbSet<PhieuKhamSangLoc> PhieuKhamSangLoc { get; set; }
        
        public DbSet<DonThuoc> DonThuoc { get; set; }
        public DbSet<ChiTietDonThuoc> ChiTietDonThuoc { get; set; }
        
        public DbSet<DanhMucThuoc> DanhMucThuoc { get; set; }
        public DbSet<DanhMucHoatChat> DanhMucHoatChat { get; set; }
        public DbSet<NhaSanXuat> NhaSanXuat { get; set; }
        public DbSet<Thuoc> Thuoc { get; set; }
        public DbSet<ThanhPhanThuoc> ThanhPhanThuoc { get; set; }
        public DbSet<PhieuPhatThuoc> PhieuPhatThuoc { get; set; }
        public DbSet<CT_PhieuPhat> CT_PhieuPhat { get; set; }
        public DbSet<Kho> Kho { get; set; }
        public DbSet<TonKho> TonKho { get; set; }
        public DbSet<PhieuNhap> PhieuNhap { get; set; }
        public DbSet<CT_PhieuNhap> CT_PhieuNhap { get; set; }
        public DbSet<PhieuChuyen> PhieuChuyen { get; set; }
        public DbSet<CT_PhieuChuyen> CT_PhieuChuyen { get; set; }
        
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<CT_HoaDon_DV> CT_HoaDon_DV { get; set; }
        public DbSet<CT_HoaDon_Thuoc> CT_HoaDon_Thuoc { get; set; }
        public DbSet<BienLaiThuTien> BienLaiThuTien { get; set; }
        
        public DbSet<KetQuaCLS> KetQuaCLS { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Primary Keys for all entities
            modelBuilder.Entity<BenhNhan>().HasKey(x => x.MaBN);
            
            modelBuilder.Entity<TaiKhoan>().HasKey(x => x.MaTK);
            modelBuilder.Entity<NhanVien>().HasKey(x => x.MaNV);
            modelBuilder.Entity<ChucVu>().HasKey(x => x.MaChucVu);
            modelBuilder.Entity<Khoa>().HasKey(x => x.MaKhoa);
            modelBuilder.Entity<Phong>().HasKey(x => x.MaPhong);
            modelBuilder.Entity<DanhMucLoaiPhong>().HasKey(x => x.MaLoaiPhong);
            
            modelBuilder.Entity<DichVu>().HasKey(x => x.MaDV);
            modelBuilder.Entity<LoaiDichVu>().HasKey(x => x.MaLoaiDV);
            modelBuilder.Entity<DanhMucBenh>().HasKey(x => x.MaBenh);
            
            modelBuilder.Entity<DanhMucKhungGio>().HasKey(x => x.MaKhungGio);
            modelBuilder.Entity<PhieuDangKy>().HasKey(x => x.MaPhieuDK);
            
            modelBuilder.Entity<PhieuKhamBenh>().HasKey(x => x.MaPhieuKhamBenh);
            modelBuilder.Entity<ChiTietChanDoan>().HasKey(x => x.MaCTChanDoan);
            modelBuilder.Entity<PhieuChiDinh>().HasKey(x => x.MaPhieuChiDinh);
            modelBuilder.Entity<ChiTietChiDinh>().HasKey(x => x.MaCTChiDinh);
            modelBuilder.Entity<PhieuKhamSangLoc>().HasKey(x => x.MaPhieuKhamSL);
            modelBuilder.Entity<PhieuKhamBenh>()
                .HasOne(x => x.BenhNhan)
                .WithMany()
                .HasForeignKey(x => x.MaBN)
                .HasPrincipalKey(x => x.MaBN);
            
            modelBuilder.Entity<DonThuoc>().HasKey(x => x.MaDonThuoc);
            modelBuilder.Entity<ChiTietDonThuoc>().HasKey(x => x.MaCTDonThuoc);
            
            modelBuilder.Entity<DanhMucThuoc>().HasKey(x => x.MaDanhMuc);
            modelBuilder.Entity<DanhMucHoatChat>().HasKey(x => x.MaHoatChat);
            modelBuilder.Entity<NhaSanXuat>().HasKey(x => x.MaNSX);
            modelBuilder.Entity<Thuoc>().HasKey(x => x.MaThuoc);
            modelBuilder.Entity<ThanhPhanThuoc>().HasKey(x => x.MaThanhPhan);
            modelBuilder.Entity<PhieuPhatThuoc>().HasKey(x => x.MaPhieuPhat);
            modelBuilder.Entity<CT_PhieuPhat>().HasKey(x => x.MaCTPhieuPhat);
            
            modelBuilder.Entity<Kho>().HasKey(x => x.MaKho);
            modelBuilder.Entity<TonKho>().HasKey(x => x.MaTonKho);
            modelBuilder.Entity<PhieuNhap>().HasKey(x => x.MaPhieuNhap);
            modelBuilder.Entity<CT_PhieuNhap>().HasKey(x => x.MaCTPN);
            modelBuilder.Entity<PhieuChuyen>().HasKey(x => x.MaPhieuChuyen);
            modelBuilder.Entity<CT_PhieuChuyen>().HasKey(x => x.MaCTPC);
            
            modelBuilder.Entity<HoaDon>().HasKey(x => x.MaHD);
            modelBuilder.Entity<CT_HoaDon_DV>().HasKey(x => x.MaCTHD);
            modelBuilder.Entity<CT_HoaDon_Thuoc>().HasKey(x => x.MaCTHD);
            modelBuilder.Entity<BienLaiThuTien>().HasKey(x => x.MaBienLai);
            
            modelBuilder.Entity<KetQuaCLS>().HasKey(x => x.MaKetQua);

            foreach (var property in modelBuilder.Model
                .GetEntityTypes()
                .SelectMany(entity => entity.GetProperties())
                .Where(property => property.ClrType == typeof(decimal) || property.ClrType == typeof(decimal?)))
            {
                property.SetPrecision(18);
                property.SetScale(2);
            }
        }
    }
}
