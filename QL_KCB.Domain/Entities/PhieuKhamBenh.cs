using System;

namespace QL_KCB.Domain.Entities
{
    public class PhieuKhamBenh
    {
        public int MaPhieuKhamBenh { get; set; }
        public int? MaPhieuDK { get; set; }
        public string MaBN { get; set; } = string.Empty;
        public int? STT { get; set; }
        public string? LyDoDenKham { get; set; }
        public DateTime? NgayLap { get; set; }
        public string? TrangThai { get; set; }
        public string? TrieuChung { get; set; }
        public string? KetLuan { get; set; }
        public string? MaBacSiKham { get; set; }
        public int? MaPhong { get; set; }
        public string? DanDo { get; set; }
        public DateTime? NgayTaiKham { get; set; }
        public virtual BenhNhan? BenhNhan { get; set; }
    }

    public class ChiTietChanDoan
    {
        public int MaCTChanDoan { get; set; }
        public int MaPhieuKhamBenh { get; set; }
        public string MaBenh { get; set; } = string.Empty;
        public string? LoaiBenh { get; set; }
        public string? KetLuanChiTiet { get; set; }
        public bool GiaiDoan { get; set; }
    }

    public class PhieuChiDinh
    {
        public int MaPhieuChiDinh { get; set; }
        public int MaPhieuKhamBenh { get; set; }
        public string? MaBacSiChiDinh { get; set; }
        public DateTime? NgayChiDinh { get; set; }
        public string? TrangThai { get; set; }
        public decimal? TongTien { get; set; }
        public int? MaPhong { get; set; }
    }

    public class ChiTietChiDinh
    {
        public int MaCTChiDinh { get; set; }
        public int MaPhieuChiDinh { get; set; }
        public string MaDV { get; set; } = string.Empty;
        public decimal? DonGia { get; set; }
        public string? MaBacSiThucHien { get; set; }
        public string? KetQua { get; set; }
        public string? FileKetQua { get; set; }
        public TimeSpan? ThoiGianCoKetQua { get; set; }
        public string? TrangThai { get; set; }
    }
}
