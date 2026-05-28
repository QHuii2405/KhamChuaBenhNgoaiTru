using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.BenhNhanPortal;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BenhNhanPortalApiController : ControllerBase
    {
        private readonly IBenhNhanPortalService _portalService;

        public BenhNhanPortalApiController(IBenhNhanPortalService portalService)
        {
            _portalService = portalService;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Forbid();

            var data = await _portalService.GetDashboardAsync(maBN);
            return Ok(data);
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Forbid();

            var data = await _portalService.GetProfileAsync(maBN);
            return data == null ? NotFound(new { message = "Không tìm thấy hồ sơ bệnh nhân." }) : Ok(data);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] BenhNhanProfileDTO request)
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Forbid();

            var ok = await _portalService.UpdateProfileAsync(maBN, request);
            return ok ? Ok(new { success = true, message = "Cập nhật hồ sơ thành công." }) : NotFound(new { message = "Không tìm thấy hồ sơ bệnh nhân." });
        }

        [HttpGet("khung-gio")]
        public async Task<IActionResult> GetKhungGio([FromQuery] DateTime ngayKham)
        {
            var data = await _portalService.GetKhungGioAsync(ngayKham == default ? DateTime.Today : ngayKham);
            return Ok(data);
        }

        [HttpGet("dich-vu")]
        public async Task<IActionResult> GetDichVu()
        {
            var data = await _portalService.GetDichVuKhamAsync();
            return Ok(data);
        }

        [HttpPost("dat-lich")]
        public async Task<IActionResult> DatLich([FromBody] DatLichKhamOnlineDTO request)
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Forbid();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _portalService.DatLichKhamAsync(maBN, request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("huy-lich/{maPhieuDK:int}")]
        public async Task<IActionResult> HuyLich(int maPhieuDK)
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Forbid();

            var result = await _portalService.HuyLichAsync(maBN, maPhieuDK);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("lich-kham")]
        public async Task<IActionResult> GetLichKham()
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Forbid();

            return Ok(await _portalService.GetLichKhamAsync(maBN));
        }

        [HttpGet("lich-su-kham")]
        public async Task<IActionResult> GetLichSuKham()
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Forbid();

            return Ok(await _portalService.GetLichSuKhamAsync(maBN));
        }

        [HttpGet("don-thuoc")]
        public async Task<IActionResult> GetDonThuoc()
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Forbid();

            return Ok(await _portalService.GetDonThuocAsync(maBN));
        }

        [HttpGet("don-thuoc/{maDonThuoc:int}")]
        public async Task<IActionResult> GetChiTietDonThuoc(int maDonThuoc)
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Forbid();

            return Ok(await _portalService.GetChiTietDonThuocAsync(maBN, maDonThuoc));
        }

        [HttpGet("hoa-don")]
        public async Task<IActionResult> GetHoaDon()
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Forbid();

            return Ok(await _portalService.GetHoaDonAsync(maBN));
        }

        [HttpGet("hoa-don/{maHD:int}")]
        public async Task<IActionResult> GetChiTietHoaDon(int maHD)
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Forbid();

            var data = await _portalService.GetChiTietHoaDonAsync(maBN, maHD);
            return data == null ? NotFound(new { message = "Không tìm thấy hóa đơn." }) : Ok(data);
        }

        private string? GetCurrentMaBN()
        {
            var maBN = User.FindFirstValue("maBN");
            if (!string.IsNullOrWhiteSpace(maBN))
            {
                return maBN;
            }

            return User.IsInRole("Patient") ? User.FindFirstValue(ClaimTypes.NameIdentifier) : null;
        }
    }
}
