using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using QL_KCB.Domain.Entities;
using QL_KCB.Infrastructure.Data;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private const string HashPrefix = "PBKDF2";

        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;

        public AuthController(IConfiguration configuration, AppDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        public class LoginRequest
        {
            public string Username { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var username = request.Username?.Trim();
            var password = request.Password?.Trim();
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return BadRequest(new { message = "Vui lòng nhập đầy đủ tài khoản và mật khẩu." });
            }

            var account = await FindAccountAsync(username);
            if (account == null || !account.IsActive || !VerifyPassword(password, account.PasswordHash))
            {
                return Unauthorized(new { message = "Tài khoản hoặc mật khẩu không chính xác, hoặc đã bị khóa." });
            }

            if (!IsHashed(account.PasswordHash))
            {
                account.PasswordHash = HashPassword(password);
                await _context.SaveChangesAsync();
            }

            var employee = await _context.Set<NhanVien>()
                .FirstOrDefaultAsync(x => x.MaTK == account.MaTK && x.TrangThai == true);
            var patient = employee == null
                ? await _context.Set<BenhNhan>().FirstOrDefaultAsync(x => x.MaTK == account.MaTK)
                : null;

            var userId = employee?.MaNV ?? patient?.MaBN ?? account.Username;
            var displayName = employee?.HoTen ?? patient?.HoTen ?? account.Username;
            var roleInfo = ResolveRole(employee?.MaChucVu);

            var token = CreateToken(userId, account.Username, displayName, roleInfo.Role, employee, patient);

            return Ok(new
            {
                token,
                username = account.Username,
                displayName,
                role = roleInfo.Role,
                defaultPath = roleInfo.DefaultPath,
                maNV = employee?.MaNV,
                maBN = patient?.MaBN,
                maChucVu = employee?.MaChucVu,
                maPhong = employee?.MaPhong,
                maKhoa = employee?.MaKhoa
            });
        }

        private async Task<TaiKhoan?> FindAccountAsync(string username)
        {
            var account = await _context.Set<TaiKhoan>().FirstOrDefaultAsync(x => x.Username == username);
            if (account != null)
            {
                return account;
            }

            var patient = await _context.Set<BenhNhan>()
                .FirstOrDefaultAsync(x => x.SDT == username || x.Email == username);
            return patient?.MaTK == null
                ? null
                : await _context.Set<TaiKhoan>().FirstOrDefaultAsync(x => x.MaTK == patient.MaTK.Value);
        }

        private string CreateToken(
            string userId,
            string username,
            string displayName,
            string role,
            NhanVien? employee,
            BenhNhan? patient)
        {
            var secretKey = _configuration["JwtSettings:SecretKey"] ?? "a_very_long_secret_key_for_testing_purposes_only_12345!";
            var key = Encoding.UTF8.GetBytes(secretKey);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, userId),
                new Claim("username", username),
                new Claim("displayName", displayName),
                new Claim(ClaimTypes.Role, role),
                new Claim("maNV", employee?.MaNV ?? ""),
                new Claim("maBN", patient?.MaBN ?? ""),
                new Claim("maChucVu", employee?.MaChucVu?.ToString() ?? ""),
                new Claim("maPhong", employee?.MaPhong?.ToString() ?? ""),
                new Claim("maKhoa", employee?.MaKhoa?.ToString() ?? "")
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
        }

        private static (string Role, string DefaultPath) ResolveRole(int? maChucVu)
        {
            return maChucVu switch
            {
                1 or 2 => ("Admin", "/admin/dashboard"),
                3 or 4 => ("Doctor", "/doctor"),
                5 or 6 => ("CLS", "/cls"),
                8 => ("Reception", "/reception"),
                9 => ("Cashier", "/cashier"),
                12 => ("Pharmacy", "/pharmacy"),
                13 => ("Warehouse", "/admin/kho"),
                null => ("Patient", "/patient"),
                _ => ("Staff", "/reception")
            };
        }

        private static bool IsHashed(string? passwordHash)
        {
            return !string.IsNullOrWhiteSpace(passwordHash) &&
                   passwordHash.StartsWith(HashPrefix + "$", StringComparison.Ordinal);
        }

        private static string HashPassword(string password)
        {
            var salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100000, HashAlgorithmName.SHA256, 32);
            return string.Join("$", HashPrefix, 100000, Convert.ToBase64String(salt), Convert.ToBase64String(key));
        }

        private static bool VerifyPassword(string password, string? storedPassword)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedPassword))
            {
                return false;
            }

            if (!IsHashed(storedPassword))
            {
                return SlowEquals(Encoding.UTF8.GetBytes(password), Encoding.UTF8.GetBytes(storedPassword));
            }

            var parts = storedPassword.Split('$');
            if (parts.Length != 4 || !int.TryParse(parts[1], out var iterations))
            {
                return false;
            }

            try
            {
                var salt = Convert.FromBase64String(parts[2]);
                var expectedKey = Convert.FromBase64String(parts[3]);
                var actualKey = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expectedKey.Length);
                return SlowEquals(actualKey, expectedKey);
            }
            catch
            {
                return false;
            }
        }

        private static bool SlowEquals(byte[] left, byte[] right)
        {
            var diff = (uint)left.Length ^ (uint)right.Length;
            var max = Math.Max(left.Length, right.Length);
            for (var i = 0; i < max; i++)
            {
                var l = i < left.Length ? left[i] : (byte)0;
                var r = i < right.Length ? right[i] : (byte)0;
                diff |= (uint)(l ^ r);
            }

            return diff == 0;
        }
    }
}
