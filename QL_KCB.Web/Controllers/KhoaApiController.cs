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
    public class KhoaApiController : ControllerBase
    {
        private readonly IKhoaService _service;

        public KhoaApiController(IKhoaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(data.OrderByDescending(x => x.MaKhoa));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Khoa entity)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _service.CreateAsync(entity);
            return Ok(new { success = true, message = "Thêm mới thành công" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Khoa entity)
        {
            if (id != entity.MaKhoa) return BadRequest(new { message = "Mã khoa không khớp" });
            
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.TenKhoa = entity.TenKhoa;
            existing.MoTa = entity.MoTa;
            existing.TrangThai = entity.TrangThai;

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
