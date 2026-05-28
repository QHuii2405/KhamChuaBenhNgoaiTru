using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.Services;
using QL_KCB.Domain.Entities;
using System.Threading.Tasks;
using System.Linq;

namespace QL_KCB.Web.Controllers
{
    [Authorize(Roles = "Admin,Warehouse")]
    [Route("api/[controller]")]
    [ApiController]
    public class DanhMucThuocApiController : ControllerBase
    {
        private readonly IDanhMucThuocService _service;

        public DanhMucThuocApiController(IDanhMucThuocService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(data.OrderBy(x => x.TenDanhMuc));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var data = await _service.GetByIdAsync(id);
            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DanhMucThuoc entity)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            
            var exists = await _service.GetByIdAsync(entity.MaDanhMuc);
            if (exists != null) return BadRequest(new { message = "Mã Loại Thuốc đã tồn tại" });

            await _service.CreateAsync(entity);
            return Ok(new { success = true, message = "Thêm mới thành công" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] DanhMucThuoc entity)
        {
            if (id != entity.MaDanhMuc) return BadRequest(new { message = "Mã không khớp" });
            
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.TenDanhMuc = entity.TenDanhMuc;
            existing.MoTa = entity.MoTa;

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
