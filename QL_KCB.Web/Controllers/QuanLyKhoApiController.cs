using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.Services;
using System.Security.Claims;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Authorize(Roles = "Admin,Warehouse")]
    [Route("api/[controller]")]
    [ApiController]
    public class QuanLyKhoApiController : ControllerBase
    {
        private readonly IQuanLyKhoService _service;

        public QuanLyKhoApiController(IQuanLyKhoService service)
        {
            _service = service;
        }

        [HttpGet("ton-kho")]
        public async Task<IActionResult> GetTonKho([FromQuery] int? maKho)
        {
            var data = await _service.GetAllTonKhoAsync(maKho);
            return Ok(data);
        }

        [HttpGet("phieu-nhap")]
        public async Task<IActionResult> GetPhieuNhap()
        {
            var data = await _service.GetAllPhieuNhapAsync();
            return Ok(data);
        }

        [HttpGet("phieu-nhap/{id}/chi-tiet")]
        public async Task<IActionResult> GetChiTietPhieuNhap(int id)
        {
            var data = await _service.GetCTPhieuNhapAsync(id);
            return Ok(data);
        }

        [HttpPost("phieu-nhap/{id}/duyet")]
        public async Task<IActionResult> DuyetPhieuNhap(int id)
        {
            string maNV = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "ADMIN";
            bool success = await _service.DuyetPhieuNhapAsync(id, maNV);
            if (success) return Ok(new { success = true, message = "Đã duyệt phiếu nhập!" });
            return BadRequest(new { message = "Không thể duyệt phiếu nhập này." });
        }

        [HttpPost("phieu-nhap/{id}/huy")]
        public async Task<IActionResult> HuyPhieuNhap(int id)
        {
            string maNV = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "ADMIN";
            bool success = await _service.HuyPhieuNhapAsync(id, maNV);
            if (success) return Ok(new { success = true, message = "Đã hủy phiếu nhập!" });
            return BadRequest(new { message = "Không thể hủy phiếu nhập này." });
        }

        [HttpGet("phieu-chuyen")]
        public async Task<IActionResult> GetPhieuChuyen()
        {
            var data = await _service.GetAllPhieuChuyenAsync();
            return Ok(data);
        }

        [HttpPost("phieu-chuyen/{id}/duyet")]
        public async Task<IActionResult> DuyetPhieuChuyen(int id)
        {
            string maNV = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "ADMIN";
            bool success = await _service.DuyetPhieuChuyenAsync(id, maNV);
            if (success) return Ok(new { success = true, message = "Đã duyệt phiếu chuyển!" });
            return BadRequest(new { message = "Không thể duyệt. Kiểm tra lại tồn kho." });
        }

        [HttpPost("phieu-chuyen/{id}/huy")]
        public async Task<IActionResult> HuyPhieuChuyen(int id)
        {
            string maNV = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "ADMIN";
            bool success = await _service.HuyPhieuChuyenAsync(id, maNV);
            if (success) return Ok(new { success = true, message = "Đã hủy phiếu chuyển!" });
            return BadRequest(new { message = "Không thể hủy phiếu chuyển này." });
        }
    }
}
