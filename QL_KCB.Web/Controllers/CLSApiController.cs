using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.CLS;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "CLS,Staff")]
    public class CLSApiController : ControllerBase
    {
        private readonly ICLSService _clsService;

        public CLSApiController(ICLSService clsService)
        {
            _clsService = clsService;
        }

        [HttpGet("danh-sach/{maPhong}/{trangThai}")]
        public async Task<IActionResult> GetDanhSach(int maPhong, string trangThai)
        {
            var data = await _clsService.GetDanhSachPhieuCLSAsync(maPhong, trangThai);
            return Ok(data);
        }

        [HttpGet("chi-tiet/{maPhieuChiDinh}")]
        public async Task<IActionResult> GetChiTiet(int maPhieuChiDinh)
        {
            var data = await _clsService.GetChiTietPhieuCLSAsync(maPhieuChiDinh);
            return data == null ? NotFound(new { success = false, message = "Không tìm thấy phiếu." }) : Ok(data);
        }

        [HttpPost("xac-nhan")]
        public async Task<IActionResult> XacNhanKetQua([FromBody] XacNhanKetQuaDTO dto)
        {
            dto.MaBacSiThucHien = User.Identity?.Name ?? "NV001";
            var result = await _clsService.XacNhanKetQuaAsync(dto);
            return result
                ? Ok(new { success = true, message = "Lưu kết quả thành công." })
                : BadRequest(new { success = false, message = "Không thể lưu kết quả." });
        }
    }
}
