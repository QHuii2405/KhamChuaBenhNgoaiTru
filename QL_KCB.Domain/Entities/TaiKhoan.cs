using System;

namespace QL_KCB.Domain.Entities
{
    public class TaiKhoan
    {
        public int MaTK { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? PasswordHash { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
