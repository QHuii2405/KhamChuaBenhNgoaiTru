namespace QL_KCB.Domain.Entities
{
    public class Khoa
    {
        public int MaKhoa { get; set; }
        public string TenKhoa { get; set; } = string.Empty;
        public string? MoTa { get; set; }
        public bool? TrangThai { get; set; }
    }
}
