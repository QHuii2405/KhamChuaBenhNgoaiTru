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
    public class NhanVienApiController : ControllerBase
    {
        private readonly INhanVienService _service;

        public NhanVienApiController(INhanVienService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(data.OrderByDescending(x => x.MaNV));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var entity = await _service.GetByIdAsync(id);
            if (entity == null) return NotFound(new { message = "Không tìm thấy nhân viên" });
            return Ok(entity);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] NhanVien entity)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            
            var exists = await _service.GetByIdAsync(entity.MaNV);
            if (exists != null) return BadRequest(new { message = "Mã Nhân viên đã tồn tại" });

            await _service.CreateAsync(entity);
            return Ok(new { success = true, message = "Thêm mới thành công" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] NhanVien entity)
        {
            if (id != entity.MaNV) return BadRequest(new { message = "Mã nhân viên không khớp" });

            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound(new { message = "Không tìm thấy nhân viên" });

            existing.HoTen = entity.HoTen;
            existing.GioiTinh = entity.GioiTinh;
            existing.NgaySinh = entity.NgaySinh;
            existing.SDT = entity.SDT;
            existing.Email = entity.Email;
            existing.DiaChi = entity.DiaChi;
            existing.TrangThai = entity.TrangThai;

            await _service.UpdateAsync(existing);
            return Ok(new { success = true, message = "Cập nhật thành công" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound(new { message = "Không tìm thấy nhân viên" });

            await _service.DeleteAsync(existing);
            return Ok(new { success = true, message = "Xóa thành công" });
        }
    }
}
