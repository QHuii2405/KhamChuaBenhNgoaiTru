namespace QL_KCB.Domain.Entities
{
    public class DichVu
    {
        public string MaDV { get; set; } = string.Empty;
        public string TenDV { get; set; } = string.Empty;
        public string MaLoaiDV { get; set; } = string.Empty;
        public decimal GiaDichVu { get; set; }
        public string? DonViTinh { get; set; }
        public bool CoBHYT { get; set; }
        public bool? TrangThai { get; set; }
        public string? MoTa { get; set; }
    }

    public class LoaiDichVu
    {
        public string MaLoaiDV { get; set; } = string.Empty;
        public string TenLoaiDV { get; set; } = string.Empty;
    }
}
