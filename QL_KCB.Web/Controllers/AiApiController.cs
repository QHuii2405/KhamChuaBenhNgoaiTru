using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using QL_KCB.Infrastructure.Services;

namespace QL_KCB.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class AiApiController : ControllerBase
    {
        // Giả lập trạng thái AI
        private static bool _isTraining = false;
        private static string _lastTrained = "2023-10-01 14:00:00";
        private static int _accuracy = 92;

        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            return Ok(new
            {
                isTraining = _isTraining,
                lastTrained = _lastTrained,
                accuracy = _accuracy,
                modelName = "Disease_Predictor_v2.1.pt"
            });
        }

        [HttpPost("train")]
        public async Task<IActionResult> TriggerTraining()
        {
            if (_isTraining) return BadRequest(new { message = "AI đang được huấn luyện rồi." });

            _isTraining = true;
            
            // Giả lập quá trình gọi sang Python Flask API để train model
            _ = Task.Run(async () =>
            {
                await Task.Delay(10000); // Giả lập train mất 10s
                _isTraining = false;
                _lastTrained = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                _accuracy += 1; // Tăng độ chính xác lên 1%
            });

            return Ok(new { success = true, message = "Đã gửi lệnh huấn luyện AI đến máy chủ Python." });
        }

        [HttpPost("settings")]
        public IActionResult SaveSettings([FromBody] AiManagementConfig settings)
        {
            try
            {
                string baseDir = Path.Combine(Directory.GetCurrentDirectory(), "AppDataConfigs");
                if (!Directory.Exists(baseDir)) Directory.CreateDirectory(baseDir);
                
                string configFilePath = Path.Combine(baseDir, "ai_config.json");
                string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
                System.IO.File.WriteAllText(configFilePath, json);
                
                return Ok(new { success = true, message = "Đã lưu cấu hình tự động huấn luyện." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi khi lưu cấu hình: " + ex.Message });
            }
        }
    }
}
