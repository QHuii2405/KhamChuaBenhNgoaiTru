using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.BacSi;
using QL_KCB.Infrastructure.Data;
using System.Linq;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Doctor,Staff")]
    public class BacSiApiController : ControllerBase
    {
        private readonly IBacSiService _bacSiService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AppDbContext _context;

        public BacSiApiController(IBacSiService bacSiService, IHttpClientFactory httpClientFactory, AppDbContext context)
        {
            _bacSiService = bacSiService;
            _httpClientFactory = httpClientFactory;
            _context = context;
        }

        [HttpGet("danh-sach/{trangThai}")]
        public async Task<IActionResult> GetDanhSach(string trangThai)
        {
            var maBS = User.Identity?.Name ?? "NV001";
            var data = await _bacSiService.GetDanhSachPhieuKhamAsync(maBS, trangThai);
            return Ok(data);
        }

        [HttpGet("chi-tiet/{maPhieu}")]
        public async Task<IActionResult> GetChiTiet(int maPhieu)
        {
            var data = await _bacSiService.GetThongTinChiTietAsync(maPhieu);
            return data == null ? NotFound(new { Message = "Không tìm thấy phiếu khám." }) : Ok(data);
        }

        [HttpPost("tiep-nhan/{maPhieu}")]
        public async Task<IActionResult> TiepNhan(int maPhieu)
        {
            var maBS = User.Identity?.Name ?? "NV001";
            var data = await _bacSiService.TiepNhanAsync(maPhieu, maBS);
            return data == null
                ? NotFound(new { success = false, Message = "Không tìm thấy phiếu khám." })
                : Ok(new { success = true, data });
        }

        [HttpPost("luu-kham-benh")]
        public async Task<IActionResult> LuuKhamBenh([FromBody] KhamBenhViewModelDTO model)
        {
            var maBS = User.Identity?.Name ?? "NV001";
            var result = await _bacSiService.LuuKhamBenhAsync(model, maBS);
            if (!result)
            {
                return BadRequest(new { success = false, message = "Lỗi khi lưu dữ liệu. Vui lòng thử lại." });
            }

            var msg = model.YeuCauCanLamSang
                ? "Đã chuyển bệnh nhân đi Cận lâm sàng."
                : "Hoàn tất khám và kê đơn.";
            return Ok(new { success = true, message = msg });
        }

        [HttpGet("danh-sach-benh")]
        public async Task<IActionResult> GetDanhSachBenh()
        {
            var data = await _context.Set<QL_KCB.Domain.Entities.DanhMucBenh>()
                .Select(x => new { x.MaBenh, x.TenBenh })
                .ToListAsync();
            return Ok(data);
        }

        [HttpGet("danh-sach-thuoc")]
        public async Task<IActionResult> GetDanhSachThuoc()
        {
            var data = await _context.Set<QL_KCB.Domain.Entities.Thuoc>()
                .Where(x => x.TrangThai == true)
                .Select(x => new { x.MaThuoc, x.TenThuoc, x.GiaBan, x.DonViCoBan, x.CoBHYT })
                .ToListAsync();
            return Ok(data);
        }

        [HttpGet("danh-sach-dv")]
        public async Task<IActionResult> GetDanhSachDichVu()
        {
            var clsTypes = new[] { "LDV02", "LDV03", "LDV04", "LDV05" };
            var data = await _context.Set<QL_KCB.Domain.Entities.DichVu>()
                .Where(x => x.TrangThai == true && clsTypes.Contains(x.MaLoaiDV))
                .Select(x => new { x.MaDV, x.TenDV, x.GiaDichVu, x.CoBHYT })
                .ToListAsync();
            return Ok(data);
        }

        [HttpGet("phong-dich-vu/{maDV}")]
        public async Task<IActionResult> GetPhongDichVu(string maDV)
        {
            var data = await _context.Set<QL_KCB.Domain.Entities.Phong>()
                .Where(x => x.TrangThai == true)
                .Select(x => new
                {
                    x.MaPhong,
                    x.TenPhong,
                    SoNguoiCho = _context.Set<QL_KCB.Domain.Entities.PhieuChiDinh>()
                        .Count(p => p.MaPhong == x.MaPhong && p.TrangThai != "Hoàn thành")
                })
                .OrderBy(x => x.SoNguoiCho)
                .ThenBy(x => x.TenPhong)
                .ToListAsync();
            return Ok(data);
        }

        [HttpGet("goi-y-thuoc")]
        public async Task<IActionResult> GoiYThuocThongMinh([FromQuery] string nodeId, [FromQuery] int top_k = 40)
        {
            try
            {
                if (string.IsNullOrEmpty(nodeId))
                {
                    return BadRequest(new { success = false, message = "Chưa có bệnh hoặc thuốc để AI phân tích." });
                }

                var encodedNodeId = System.Uri.EscapeDataString(nodeId);
                var apiUrl = $"http://127.0.0.1:8000/api/recommend?node_id={encodedNodeId}&top_k={top_k}";

                var client = _httpClientFactory.CreateClient();
                client.Timeout = System.TimeSpan.FromSeconds(5);

                var response = await client.GetAsync(apiUrl);
                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    return Content(jsonResponse, "application/json");
                }

                if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError ||
                    response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return Ok(new { success = false, message = "AI chưa học được dữ liệu về loại thuốc/bệnh này.", goiY = new object[0] });
                }

                return Ok(new { success = false, message = "Không kết nối được với Server AI.", goiY = new object[0] });
            }
            catch
            {
                return Ok(new { success = false, message = "Không thể kết nối đến AI Service (Python).", goiY = new object[0] });
            }
        }

        [HttpGet("danh-sach-benh-nhan")]
        public async Task<IActionResult> GetDanhSachBenhNhan()
        {
            var data = await _bacSiService.GetDanhSachBenhNhanAsync();
            return Ok(data);
        }

        [HttpGet("lich-su-kham/{maBN}")]
        public async Task<IActionResult> GetLichSuKham(string maBN)
        {
            var data = await _bacSiService.GetLichSuKhamToanDienAsync(maBN);
            return Ok(data);
        }

        [HttpGet("ket-qua-cls/{maPhieu}")]
        public async Task<IActionResult> GetKetQuaCLS(string maPhieu)
        {
            var data = await _bacSiService.GetKetQuaCLSAsync(maPhieu);
            return Ok(data);
        }
    }
}
