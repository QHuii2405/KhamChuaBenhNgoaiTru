using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.Services.PhatThuoc;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Pharmacy,Staff")]
    public class PhatThuocApiController : ControllerBase
    {
        private readonly IPhatThuocService _phatThuocService;

        public PhatThuocApiController(IPhatThuocService phatThuocService)
        {
            _phatThuocService = phatThuocService;
        }

        [HttpGet("danh-sach/{trangThai}")]
        public async Task<IActionResult> GetDanhSach(string trangThai)
        {
            var data = await _phatThuocService.GetDanhSachChoPhatAsync(trangThai);
            return Ok(data);
        }

        [HttpGet("chi-tiet/{maDonThuoc}")]
        public async Task<IActionResult> GetChiTiet(int maDonThuoc)
        {
            var data = await _phatThuocService.GetChiTietDonThuocAsync(maDonThuoc);
            return data == null ? NotFound(new { success = false, message = "Không tìm thấy đơn thuốc." }) : Ok(data);
        }

        [HttpPost("xac-nhan/{maDonThuoc}")]
        public async Task<IActionResult> XacNhanPhat(int maDonThuoc)
        {
            try
            {
                var maNV = User.Identity?.Name ?? "NV001";
                var result = await _phatThuocService.XacNhanPhatThuocAsync(maDonThuoc, maNV);
                return result
                    ? Ok(new { success = true, message = "Đã phát thuốc thành công." })
                    : BadRequest(new { success = false, message = "Không thể phát thuốc. Vui lòng kiểm tra trạng thái thanh toán." });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("lich-su")]
        public async Task<IActionResult> GetLichSu([FromQuery] System.DateTime? tuNgay, [FromQuery] System.DateTime? denNgay)
        {
            var dTu = tuNgay ?? System.DateTime.Today.AddDays(-7);
            var dDen = denNgay ?? System.DateTime.Today;
            var data = await _phatThuocService.GetLichSuPhatThuocAsync(dTu, dDen);
            return Ok(data);
        }
    }
}
