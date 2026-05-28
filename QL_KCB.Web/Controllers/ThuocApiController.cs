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
    public class ThuocApiController : ControllerBase
    {
        private readonly IThuocService _service;

        public ThuocApiController(IThuocService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(data.OrderByDescending(x => x.MaThuoc));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Thuoc entity)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            
            var exists = await _service.GetByIdAsync(entity.MaThuoc);
            if (exists != null) return BadRequest(new { message = "Mã Thuốc đã tồn tại" });

            await _service.CreateAsync(entity);
            return Ok(new { success = true, message = "Thêm mới thành công" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] Thuoc entity)
        {
            if (id != entity.MaThuoc) return BadRequest(new { message = "Mã thuốc không khớp" });
            
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.TenThuoc = entity.TenThuoc;
            existing.QuyCach = entity.QuyCach;
            existing.DonViCoBan = entity.DonViCoBan;
            existing.MaLoaiThuoc = entity.MaLoaiThuoc;
            existing.DuongDung = entity.DuongDung;
            existing.GiaBan = entity.GiaBan;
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
