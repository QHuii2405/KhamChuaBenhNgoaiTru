using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.BacSi;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BacSiApiController : ControllerBase
    {
        private readonly IBacSiService _bacSiService;

        public BacSiApiController(IBacSiService bacSiService)
        {
            _bacSiService = bacSiService;
        }

        [HttpPost("luu-kham")]
        public async Task<IActionResult> LuuKhamBenh([FromBody] KhamBenhDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _bacSiService.LuuKetQuaKhamAsync(request);

            if (result)
            {
                return Ok(new { success = true, message = "Lưu kết quả khám và đơn thuốc thành công" });
            }

            return BadRequest(new { success = false, message = "Không thể lưu kết quả. Vui lòng kiểm tra lại mã Phiếu Khám." });
        }
    }
}
