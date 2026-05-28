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
    public class PhongApiController : ControllerBase
    {
        private readonly IPhongService _service;

        public PhongApiController(IPhongService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(data.OrderByDescending(x => x.MaPhong));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Phong entity)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _service.CreateAsync(entity);
            return Ok(new { success = true, message = "Thêm mới thành công" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Phong entity)
        {
            if (id != entity.MaPhong) return BadRequest(new { message = "Mã phòng không khớp" });
            
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.TenPhong = entity.TenPhong;
            existing.MaLoaiPhong = entity.MaLoaiPhong;
            existing.TrangThai = entity.TrangThai;
            existing.MaKhoa = entity.MaKhoa;

            await _service.UpdateAsync(existing);
            return Ok(new { success = true, message = "Cập nhật thành công" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _service.DeleteAsync(existing);
            return Ok(new { success = true, message = "Xóa thành công" });
        }
    }
}
