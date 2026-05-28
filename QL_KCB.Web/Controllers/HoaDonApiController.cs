using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.Services;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class HoaDonApiController : ControllerBase
    {
        private readonly IHoaDonService _service;

        public HoaDonApiController(IHoaDonService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllHoaDonAsync();
            return Ok(data);
        }

        [HttpGet("{id}/chi-tiet")]
        public async Task<IActionResult> GetDetails(int id)
        {
            var dv = await _service.GetChiTietDichVuAsync(id);
            var thuoc = await _service.GetChiTietThuocAsync(id);
            return Ok(new { dichVu = dv, thuoc = thuoc });
        }

        [HttpPost("{id}/huy")]
        public async Task<IActionResult> HuyHoaDon(int id, [FromBody] string ghiChu)
        {
            bool success = await _service.HuyHoaDonAsync(id, ghiChu);
            if (success) return Ok(new { success = true, message = "Đã hủy hóa đơn!" });
            return BadRequest(new { message = "Không thể hủy hóa đơn này." });
        }
    }
}
