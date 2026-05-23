using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.TiepTan;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Authorize]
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
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _tiepTanService.DangKyKhamAsync(request);

            if (result.Success)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }
    }
}
