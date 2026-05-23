using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.ThuNgan;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ThuNganApiController : ControllerBase
    {
        private readonly IThuNganService _thuNganService;

        public ThuNganApiController(IThuNganService thuNganService)
        {
            _thuNganService = thuNganService;
        }

        [HttpPost("thanh-toan")]
        public async Task<IActionResult> ThanhToan([FromBody] ThanhToanDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var maHD = await _thuNganService.ThanhToanToanBoAsync(request);

            if (maHD > 0)
            {
                return Ok(new { success = true, message = "Thanh toán thành công", maHoaDon = maHD });
            }

            return BadRequest(new { success = false, message = "Thanh toán thất bại. Phiếu khám không tồn tại hoặc đã thanh toán." });
        }
    }
}
