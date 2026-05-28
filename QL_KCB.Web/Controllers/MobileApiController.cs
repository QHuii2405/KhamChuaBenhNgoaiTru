using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.BenhNhanPortal;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MobileApiController : ControllerBase
    {
        private readonly IBenhNhanPortalService _portalService;

        public MobileApiController(IBenhNhanPortalService portalService)
        {
            _portalService = portalService;
        }

        [HttpGet("GetDichVu")]
        public async Task<IActionResult> GetDichVu()
        {
            return Ok(new { success = true, data = await _portalService.GetDichVuKhamAsync() });
        }

        [Authorize(Roles = "Patient")]
        [HttpGet("GetCurrentUser")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Unauthorized(new { success = false });

            var profile = await _portalService.GetProfileAsync(maBN);
            return profile == null
                ? NotFound(new { success = false, message = "Không tìm thấy hồ sơ bệnh nhân." })
                : Ok(new { success = true, user = profile });
        }

        [Authorize(Roles = "Patient")]
        [HttpGet("GetProfile")]
        public async Task<IActionResult> GetProfile()
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Unauthorized(new { success = false });

            var profile = await _portalService.GetProfileAsync(maBN);
            return profile == null
                ? NotFound(new { success = false, message = "Không tìm thấy hồ sơ bệnh nhân." })
                : Ok(new { success = true, profile });
        }

        [Authorize(Roles = "Patient")]
        [HttpGet("GetLichKham")]
        public async Task<IActionResult> GetLichKham()
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Unauthorized(new { success = false });
            return Ok(new { success = true, data = await _portalService.GetLichKhamAsync(maBN) });
        }

        [Authorize(Roles = "Patient")]
        [HttpGet("GetLichSuKham")]
        public async Task<IActionResult> GetLichSuKham()
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Unauthorized(new { success = false });
            return Ok(new { success = true, data = await _portalService.GetLichSuKhamAsync(maBN) });
        }

        [Authorize(Roles = "Patient")]
        [HttpGet("GetDonThuoc")]
        public async Task<IActionResult> GetDonThuoc()
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Unauthorized(new { success = false });
            return Ok(new { success = true, data = await _portalService.GetDonThuocAsync(maBN) });
        }

        [Authorize(Roles = "Patient")]
        [HttpGet("GetChiTietDonThuoc")]
        public async Task<IActionResult> GetChiTietDonThuoc([FromQuery] int id)
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Unauthorized(new { success = false });
            return Ok(new { success = true, data = await _portalService.GetChiTietDonThuocAsync(maBN, id) });
        }

        [Authorize(Roles = "Patient")]
        [HttpGet("GetHoaDon")]
        public async Task<IActionResult> GetHoaDon()
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Unauthorized(new { success = false });
            return Ok(new { success = true, data = await _portalService.GetHoaDonAsync(maBN) });
        }

        [Authorize(Roles = "Patient")]
        [HttpPost("LoadKhungGio")]
        public async Task<IActionResult> LoadKhungGio([FromForm] DateTime ngayKham)
        {
            return Ok(new { success = true, data = await _portalService.GetKhungGioAsync(ngayKham) });
        }

        [Authorize(Roles = "Patient")]
        [HttpPost("DatLichKham")]
        public async Task<IActionResult> DatLichKham([FromForm] DateTime ngayKham, [FromForm] int maKhungGio, [FromForm] string maDV, [FromForm] string? lyDo)
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Unauthorized(new { success = false });

            var result = await _portalService.DatLichKhamAsync(maBN, new DatLichKhamOnlineDTO
            {
                NgayKham = ngayKham,
                MaKhungGio = maKhungGio,
                MaDV = maDV,
                LyDo = lyDo
            });
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Authorize(Roles = "Patient")]
        [HttpPost("HuyLich")]
        public async Task<IActionResult> HuyLich([FromForm] int maPhieuDK)
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Unauthorized(new { success = false });

            var result = await _portalService.HuyLichAsync(maBN, maPhieuDK);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        private string? GetCurrentMaBN()
        {
            var maBN = User.FindFirstValue("maBN");
            return string.IsNullOrWhiteSpace(maBN) ? null : maBN;
        }
    }
}
