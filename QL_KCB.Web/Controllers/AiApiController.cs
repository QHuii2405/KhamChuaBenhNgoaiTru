using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Authorize]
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
        public IActionResult SaveSettings([FromBody] object settings)
        {
            return Ok(new { success = true, message = "Đã lưu cấu hình tự động huấn luyện." });
        }
    }
}
