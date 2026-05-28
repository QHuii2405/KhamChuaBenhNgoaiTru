using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.Services;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class BackupApiController : ControllerBase
    {
        private readonly IBackupService _backupService;

        public BackupApiController(IBackupService backupService)
        {
            _backupService = backupService;
        }

        [HttpGet]
        public async Task<IActionResult> GetBackups()
        {
            var files = await _backupService.GetBackupFilesAsync();
            return Ok(files);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateBackup([FromQuery] string type = "FULL")
        {
            bool success = await _backupService.CreateBackupAsync(type);
            if (success) return Ok(new { success = true, message = "Đã sao lưu dữ liệu thành công!" });
            return BadRequest(new { message = "Lỗi khi sao lưu dữ liệu." });
        }

        [HttpPost("restore")]
        public async Task<IActionResult> RestoreBackup([FromQuery] string fileName)
        {
            bool success = await _backupService.RestoreBackupAsync(fileName);
            if (success) return Ok(new { success = true, message = "Đã phục hồi dữ liệu thành công!" });
            return BadRequest(new { message = "Lỗi khi phục hồi dữ liệu." });
        }
    }
}
