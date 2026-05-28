using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.Kho;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Warehouse")]
    public class KhoApiController : ControllerBase
    {
        private readonly IKhoService _khoService;

        public KhoApiController(IKhoService khoService)
        {
            _khoService = khoService;
        }

        [HttpGet("ton-kho")]
        public async Task<IActionResult> GetTonKho()
        {
            var data = await _khoService.GetDanhSachTonKhoAsync();
            return Ok(data);
        }

        [HttpGet("phieu-nhap")]
        public async Task<IActionResult> GetPhieuNhap()
        {
            var data = await _khoService.GetDanhSachPhieuNhapAsync();
            return Ok(data);
        }

        [HttpPost("tao-phieu-nhap")]
        public async Task<IActionResult> TaoPhieuNhap([FromBody] TaoPhieuNhapRequest req)
        {
            string maNV = "NV001"; // Giả lập người lập
            var result = await _khoService.TaoPhieuNhapAsync(req, maNV);
            if (result) return Ok(new { success = true, message = "Tạo phiếu nhập và cập nhật tồn kho thành công!" });
            return BadRequest(new { success = false, message = "Lỗi khi tạo phiếu nhập." });
        }

        [HttpGet("phieu-chuyen")]
        public async Task<IActionResult> GetPhieuChuyen()
        {
            var data = await _khoService.GetDanhSachPhieuChuyenAsync();
            return Ok(data);
        }

        [HttpPost("tao-phieu-chuyen")]
        public async Task<IActionResult> TaoPhieuChuyen([FromBody] TaoPhieuChuyenRequest req)
        {
            string maNV = "NV001"; // Giả lập người lập
            var result = await _khoService.TaoPhieuChuyenAsync(req, maNV);
            if (result) return Ok(new { success = true, message = "Tạo phiếu chuyển và cập nhật tồn kho thành công!" });
            return BadRequest(new { success = false, message = "Lỗi khi tạo phiếu chuyển hoặc không đủ tồn kho." });
        }
    }
}
