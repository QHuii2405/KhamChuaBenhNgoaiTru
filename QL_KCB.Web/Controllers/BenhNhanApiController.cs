using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.Services;
using QL_KCB.Domain.Entities;
using System.Threading.Tasks;
using System.Linq;

namespace QL_KCB.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class BenhNhanApiController : ControllerBase
    {
        private readonly IBenhNhanService _benhNhanService;

        public BenhNhanApiController(IBenhNhanService benhNhanService)
        {
            _benhNhanService = benhNhanService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _benhNhanService.GetAllBenhNhanAsync();
            return Ok(data.OrderByDescending(x => x.MaBN)); // Sắp xếp mới nhất lên đầu
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var benhNhan = await _benhNhanService.GetBenhNhanByIdAsync(id);
            if (benhNhan == null) return NotFound(new { message = "Không tìm thấy bệnh nhân" });
            return Ok(benhNhan);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BenhNhan benhNhan)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            
            // Check if exists
            var exists = await _benhNhanService.GetBenhNhanByIdAsync(benhNhan.MaBN);
            if (exists != null) return BadRequest(new { message = "Mã Bệnh nhân đã tồn tại" });

            await _benhNhanService.CreateBenhNhanAsync(benhNhan);
            return Ok(new { success = true, message = "Thêm mới thành công" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] BenhNhan benhNhan)
        {
            if (id != benhNhan.MaBN) return BadRequest(new { message = "Mã bệnh nhân không khớp" });

            var existing = await _benhNhanService.GetBenhNhanByIdAsync(id);
            if (existing == null) return NotFound(new { message = "Không tìm thấy bệnh nhân" });

            // Copy attributes (In real app, use AutoMapper)
            existing.HoTen = benhNhan.HoTen;
            existing.GioiTinh = benhNhan.GioiTinh;
            existing.NgaySinh = benhNhan.NgaySinh;
            existing.SDT = benhNhan.SDT;
            existing.DiaChi = benhNhan.DiaChi;
            existing.CCCD = benhNhan.CCCD;
            existing.BHYT = benhNhan.BHYT;
            existing.SoTheBHYT = benhNhan.SoTheBHYT;

            await _benhNhanService.UpdateBenhNhanAsync(existing);
            return Ok(new { success = true, message = "Cập nhật thành công" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var existing = await _benhNhanService.GetBenhNhanByIdAsync(id);
            if (existing == null) return NotFound(new { message = "Không tìm thấy bệnh nhân" });

            await _benhNhanService.DeleteBenhNhanAsync(existing);
            return Ok(new { success = true, message = "Xóa thành công" });
        }
    }
}
