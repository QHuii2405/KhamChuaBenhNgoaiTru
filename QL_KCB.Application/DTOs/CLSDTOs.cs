using System;
using System.Collections.Generic;

namespace QL_KCB.Application.DTOs
{
    public class PhieuChiDinhInfoDTO
    {
        public int MaPhieuChiDinh { get; set; }
        public string TenBN { get; set; } = string.Empty;
        public string GioiTinh { get; set; } = string.Empty;
        public int Tuoi { get; set; }
        public string MaBacSiChiDinh { get; set; } = string.Empty;
        public string TenBacSiChiDinh { get; set; } = string.Empty;
        public string NgayChiDinhStr { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
        public int MaPhong { get; set; }
    }

    public class ChiTietChiDinhInfoDTO
    {
        public int MaPhieuChiDinh { get; set; }
        public string TenBN { get; set; } = string.Empty;
        public string GioiTinh { get; set; } = string.Empty;
        public int Tuoi { get; set; }
        public string BHYT { get; set; } = string.Empty;
        public string BacSiChiDinh { get; set; } = string.Empty;
        
        public List<DichVuCLSDTO> DanhSachDichVu { get; set; } = new List<DichVuCLSDTO>();
    }

    public class DichVuCLSDTO
    {
        public int MaCTChiDinh { get; set; }
        public string MaDV { get; set; } = string.Empty;
        public string TenDV { get; set; } = string.Empty;
        public string KetQua { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty; // "Chưa thực hiện", "Đã thực hiện"
        public string FileKetQua { get; set; } = string.Empty;
    }

    public class XacNhanKetQuaDTO
    {
        public int MaCTChiDinh { get; set; }
        public string NoiDungKetQua { get; set; } = string.Empty;
        public string FileKetQua { get; set; } = string.Empty;
        public string MaBacSiThucHien { get; set; } = string.Empty;
    }
}
