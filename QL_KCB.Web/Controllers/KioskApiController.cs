using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.TiepTan;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class KioskApiController : ControllerBase
    {
        private readonly ITiepTanService _tiepTanService;

        public KioskApiController(ITiepTanService tiepTanService)
        {
            _tiepTanService = tiepTanService;
        }

        [HttpPost("xu-ly-quet-the")]
        public async Task<IActionResult> XuLyQuetThe([FromBody] DangKyKhamTuTheDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _tiepTanService.DangKyKhamTuTheAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("tao-benh-nhan-fake")]
        public async Task<IActionResult> TaoBenhNhanFake()
        {
            var result = await _tiepTanService.TaoBenhNhanFakeAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
