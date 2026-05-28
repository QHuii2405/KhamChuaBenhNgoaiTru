using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.TiepTan;
using System;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Authorize(Roles = "Reception,Staff")]
    [Route("api/[controller]")]
    [ApiController]
    public class TiepTanApiController : ControllerBase
    {
        private readonly ITiepTanService _tiepTanService;

        public TiepTanApiController(ITiepTanService tiepTanService)
        {
            _tiepTanService = tiepTanService;
        }

        [HttpPost("dang-ky")]
        public async Task<IActionResult> DangKyKham([FromBody] DangKyKhamDTO request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _tiepTanService.DangKyKhamAsync(request);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        [HttpGet("danh-sach-cho")]
        public async Task<IActionResult> GetDanhSachCho([FromQuery] string? tuNgay, [FromQuery] string? denNgay)
        {
            var dtTuNgay = string.IsNullOrEmpty(tuNgay) ? DateTime.Today : DateTime.Parse(tuNgay);
            var dtDenNgay = string.IsNullOrEmpty(denNgay) ? DateTime.Today : DateTime.Parse(denNgay);

            var list = await _tiepTanService.GetDanhSachChoXacNhanAsync(dtTuNgay, dtDenNgay);
            return Ok(list);
        }

        [HttpGet("lich-su")]
        public async Task<IActionResult> GetLichSu([FromQuery] string? tuNgay, [FromQuery] string? denNgay)
        {
            var dtTuNgay = string.IsNullOrEmpty(tuNgay) ? DateTime.Today : DateTime.Parse(tuNgay);
            var dtDenNgay = string.IsNullOrEmpty(denNgay) ? DateTime.Today : DateTime.Parse(denNgay);

            var list = await _tiepTanService.GetLichSuTiepNhanAsync(dtTuNgay, dtDenNgay);
            return Ok(list);
        }

        [HttpGet("dich-vu")]
        public async Task<IActionResult> GetDichVuKham()
        {
            var list = await _tiepTanService.GetDanhSachDichVuKhamAsync();
            return Ok(list);
        }

        [HttpGet("phong-kham-vang/{maDV}")]
        public async Task<IActionResult> GetPhongKhamVangNhat(string maDV)
        {
            var list = await _tiepTanService.GetPhongKhamVangNhatAsync(maDV);
            return Ok(list);
        }

        [HttpPost("xac-nhan")]
        public async Task<IActionResult> XacNhanDichVu([FromBody] XacNhanDichVuDTO request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _tiepTanService.XacNhanDichVuKhamAsync(request);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }
    }
}
