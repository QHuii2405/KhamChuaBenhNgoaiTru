using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.ThuNgan;
using System;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Authorize(Roles = "Cashier,Staff")]
    [Route("api/[controller]")]
    [ApiController]
    public class ThuNganApiController : ControllerBase
    {
        private readonly IThuNganService _thuNganService;

        public ThuNganApiController(IThuNganService thuNganService)
        {
            _thuNganService = thuNganService;
        }

        [HttpGet("danh-sach-no")]
        public async Task<IActionResult> GetDanhSachNo()
        {
            var list = await _thuNganService.GetDanhSachChoThuTienAsync();
            return Ok(list);
        }

        [HttpGet("chi-tiet/{maHD}")]
        public async Task<IActionResult> GetChiTietHoaDon(int maHD)
        {
            var list = await _thuNganService.GetChiTietHoaDonAsync(maHD);
            return Ok(list);
        }

        [HttpPost("xac-nhan")]
        public async Task<IActionResult> XacNhanThanhToan([FromBody] XacNhanThanhToanDTO request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _thuNganService.XacNhanThuTienAsync(request);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        [HttpGet("lich-su")]
        public async Task<IActionResult> GetLichSu([FromQuery] string? tuNgay, [FromQuery] string? denNgay)
        {
            var dtTuNgay = string.IsNullOrEmpty(tuNgay) ? DateTime.Today : DateTime.Parse(tuNgay);
            var dtDenNgay = string.IsNullOrEmpty(denNgay) ? DateTime.Today : DateTime.Parse(denNgay);

            var list = await _thuNganService.GetLichSuThuTienAsync(dtTuNgay, dtDenNgay);
            return Ok(list);
        }

        [HttpGet("in-bien-lai/{maHD}")]
        public async Task<IActionResult> InBienLai(int maHD)
        {
            try
            {
                var filePath = await _thuNganService.GenerateInvoicePdfAsync(maHD);
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound(new { success = false, message = "Không thể tạo file PDF" });
                }
                
                var bytes = await System.IO.File.ReadAllBytesAsync(filePath);
                return File(bytes, "application/pdf", System.IO.Path.GetFileName(filePath));
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
