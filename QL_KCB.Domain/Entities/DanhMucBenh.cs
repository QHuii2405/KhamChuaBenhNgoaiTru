namespace QL_KCB.Domain.Entities
{
    public class DanhMucBenh
    {
        public string MaBenh { get; set; } = string.Empty;
        public string? TenBenh { get; set; }
        public string? TrieuChung { get; set; }
        public string? MoTa { get; set; }
        public bool? SoGiaiDoan { get; set; }
    }
}
