using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using QL_KCB.Application.Services;
using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace QL_KCB.Infrastructure.Services
{
    public class AutoScheduleInfo
    {
        public bool IsEnabled { get; set; } = false;
        public string BackupTime { get; set; } = "00:00"; 
        public string ScheduleCycle { get; set; } = "Daily";
        public DateTime? LastBackupDate { get; set; } = null;
    }

    public class BackupConfig
    {
        public AutoScheduleInfo FullBackup { get; set; } = new AutoScheduleInfo { BackupTime = "00:00" };
        public AutoScheduleInfo DiffBackup { get; set; } = new AutoScheduleInfo { BackupTime = "12:00" };
    }

    public class BackupHostedService : BackgroundService
    {
        private readonly ILogger<BackupHostedService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly string _configFilePath;

        public BackupHostedService(ILogger<BackupHostedService> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            
            string baseDir = Path.Combine(Directory.GetCurrentDirectory(), "AppDataConfigs");
            if (!Directory.Exists(baseDir))
            {
                Directory.CreateDirectory(baseDir);
            }
            _configFilePath = Path.Combine(baseDir, "backup_config.json");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("BackupHostedService is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CheckAndRunBackupAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Lỗi xảy ra trong BackupHostedService");
                }

                // Kiểm tra mỗi phút
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }

            _logger.LogInformation("BackupHostedService is stopping.");
        }

        private async Task CheckAndRunBackupAsync()
        {
            var config = GetConfig();
            DateTime now = DateTime.Now;
            bool configChanged = false;

            // 1. Kiểm tra Full Backup
            if (config.FullBackup != null && config.FullBackup.IsEnabled)
            {
                if (TimeSpan.TryParse(config.FullBackup.BackupTime, out TimeSpan fTime))
                {
                    if (IsScheduleDue(config.FullBackup.LastBackupDate, now, fTime, config.FullBackup.ScheduleCycle))
                    {
                        await PerformBackupAsync("FULL");
                        config.FullBackup.LastBackupDate = now;
                        configChanged = true;
                    }
                }
            }

            // 2. Kiểm tra Diff Backup
            if (config.DiffBackup != null && config.DiffBackup.IsEnabled)
            {
                if (TimeSpan.TryParse(config.DiffBackup.BackupTime, out TimeSpan dTime))
                {
                    if (IsScheduleDue(config.DiffBackup.LastBackupDate, now, dTime, config.DiffBackup.ScheduleCycle))
                    {
                        await PerformBackupAsync("DIFF");
                        config.DiffBackup.LastBackupDate = now;
                        configChanged = true;
                    }
                }
            }

            if (configChanged)
            {
                SaveConfig(config);
            }
        }

        private async Task PerformBackupAsync(string type)
        {
            _logger.LogInformation($"Tiến hành {type} Backup...");
            try
            {
                // BackupService là Scoped Service (phụ thuộc AppDbContext) nên phải tạo scope mới
                using (var scope = _serviceProvider.CreateScope())
                {
                    var backupService = scope.ServiceProvider.GetRequiredService<IBackupService>();
                    bool success = await backupService.CreateBackupAsync(type);
                    if (success)
                    {
                        _logger.LogInformation($"{type} Backup thành công.");
                    }
                    else
                    {
                        _logger.LogWarning($"{type} Backup thất bại.");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi chạy {type} Backup.");
            }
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

        private BackupConfig GetConfig()
        {
            if (!File.Exists(_configFilePath)) return new BackupConfig();

            try
            {
                string json = File.ReadAllText(_configFilePath);
                return JsonSerializer.Deserialize<BackupConfig>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) 
                       ?? new BackupConfig();
            }
            catch
            {
                return new BackupConfig();
            }
        }

        private void SaveConfig(BackupConfig config)
        {
            try
            {
                string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_configFilePath, json);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi lưu file cấu hình Backup");
            }
        }
    }
}
