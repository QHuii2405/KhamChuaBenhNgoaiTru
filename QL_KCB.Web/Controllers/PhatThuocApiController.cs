using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.Services.PhatThuoc;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PhatThuocApiController : ControllerBase
    {
        private readonly IPhatThuocService _phatThuocService;

        public PhatThuocApiController(IPhatThuocService phatThuocService)
        {
            _phatThuocService = phatThuocService;
        }

        public class PhatThuocRequest
        {
            public int MaDonThuoc { get; set; }
            public string MaNhanVien { get; set; } = string.Empty;
        }

        [HttpPost("xac-nhan")]
        public async Task<IActionResult> XacNhanPhatThuoc([FromBody] PhatThuocRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _phatThuocService.PhatThuocAsync(request.MaDonThuoc, request.MaNhanVien);

            if (result)
            {
                return Ok(new { success = true, message = "Phát thuốc thành công và đã trừ tồn kho." });
            }

            return BadRequest(new { success = false, message = "Phát thuốc thất bại. Đơn thuốc không tồn tại hoặc chưa được thanh toán." });
        }
    }
}
