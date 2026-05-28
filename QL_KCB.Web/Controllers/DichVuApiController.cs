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
    public class DichVuApiController : ControllerBase
    {
        private readonly IDichVuService _service;

        public DichVuApiController(IDichVuService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(data.OrderByDescending(x => x.MaDV));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DichVu entity)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            
            var exists = await _service.GetByIdAsync(entity.MaDV);
            if (exists != null) return BadRequest(new { message = "Mã Dịch vụ đã tồn tại" });

            await _service.CreateAsync(entity);
            return Ok(new { success = true, message = "Thêm mới thành công" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] DichVu entity)
        {
            if (id != entity.MaDV) return BadRequest(new { message = "Mã dịch vụ không khớp" });
            
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.TenDV = entity.TenDV;
            existing.MaLoaiDV = entity.MaLoaiDV;
            existing.GiaDichVu = entity.GiaDichVu;
            existing.DonViTinh = entity.DonViTinh;
            existing.CoBHYT = entity.CoBHYT;
            existing.TrangThai = entity.TrangThai;

            await _service.UpdateAsync(existing);
            return Ok(new { success = true, message = "Cập nhật thành công" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _service.DeleteAsync(existing);
            return Ok(new { success = true, message = "Xóa thành công" });
        }
    }
}
