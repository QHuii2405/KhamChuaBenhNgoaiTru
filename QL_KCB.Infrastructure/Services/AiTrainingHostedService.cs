using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace QL_KCB.Infrastructure.Services
{
    public class AiManagementConfig
    {
        public bool IsAutoTrainEnabled { get; set; } = false;
        public string TrainTime { get; set; } = "01:00";
        public string ScheduleCycle { get; set; } = "Daily";
        public DateTime? LastTrainDate { get; set; } = null;
        public bool AutoActivateAfterTrain { get; set; } = true;
        public string LastError { get; set; }
        public DateTime? LastErrorAt { get; set; } = null;
    }

    public class AiTrainingHostedService : BackgroundService
    {
        private readonly ILogger<AiTrainingHostedService> _logger;
        private readonly string _configFilePath;

        public AiTrainingHostedService(ILogger<AiTrainingHostedService> logger)
        {
            _logger = logger;
            // Lưu cấu hình vào thư mục Data hoặc dùng chung thư mục App (để đơn giản ta lưu ở thư mục gốc chạy app)
            string baseDir = Path.Combine(Directory.GetCurrentDirectory(), "AppDataConfigs");
            if (!Directory.Exists(baseDir))
            {
                Directory.CreateDirectory(baseDir);
            }
            _configFilePath = Path.Combine(baseDir, "ai_config.json");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("AiTrainingHostedService is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CheckAndRunTrainingAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Lỗi xảy ra trong AiTrainingHostedService");
                }

                // Chờ 1 phút rồi lặp lại
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }

            _logger.LogInformation("AiTrainingHostedService is stopping.");
        }

        private async Task CheckAndRunTrainingAsync()
        {
            var config = GetConfig();
            if (!config.IsAutoTrainEnabled) return;

            if (!TimeSpan.TryParse(config.TrainTime, out TimeSpan trainTime)) return;

            var now = DateTime.Now;
            if (!IsScheduleDue(config.LastTrainDate, now, trainTime, config.ScheduleCycle)) return;

            _logger.LogInformation("Đến giờ huấn luyện AI. Đang gọi tác vụ...");
            
            try
            {
                // Gọi AI Train mô phỏng
                await SimulateAiTrainAsync(config.AutoActivateAfterTrain);

                config.LastTrainDate = now;
                config.LastError = null;
                config.LastErrorAt = null;
                SaveConfig(config);
            }
            catch (Exception ex)
            {
                config.LastError = ex.Message;
                config.LastErrorAt = DateTime.Now;
                SaveConfig(config);
                _logger.LogError(ex, "Lỗi khi gọi API huấn luyện AI.");
            }
        }

        private async Task SimulateAiTrainAsync(bool autoActivate)
        {
            // Trong thực tế sẽ gọi HttpClient tới service Python. 
            // Ở đây giả lập thời gian delay
            await Task.Delay(2000); 
            _logger.LogInformation($"Huấn luyện AI thành công. AutoActivate={autoActivate}");
        }

        private bool IsScheduleDue(DateTime? lastRunAt, DateTime now, TimeSpan scheduleTime, string cycle)
        {
            if (now.TimeOfDay < scheduleTime) return false;
            if (!lastRunAt.HasValue) return true;
            if (lastRunAt.Value > now) return true;

            var lastDate = lastRunAt.Value.Date;
            var today = now.Date;
            switch ((cycle ?? "Daily").Trim().ToLowerInvariant())
            {
                case "weekly":
                    return lastDate.AddDays(7) <= today;
                case "monthly":
                    return lastDate.AddMonths(1) <= today;
                default:
                    return lastDate < today;
            }
        }

        private AiManagementConfig GetConfig()
        {
            if (!File.Exists(_configFilePath)) return new AiManagementConfig();

            try
            {
                string json = File.ReadAllText(_configFilePath);
                return JsonSerializer.Deserialize<AiManagementConfig>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) 
                       ?? new AiManagementConfig();
            }
            catch
            {
                return new AiManagementConfig();
            }
        }

        private void SaveConfig(AiManagementConfig config)
        {
            try
            {
                string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_configFilePath, json);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi lưu file cấu hình AI");
            }
        }
    }
}
