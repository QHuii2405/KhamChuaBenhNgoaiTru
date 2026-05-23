using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using QL_KCB.Application.Services;
using QL_KCB.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace QL_KCB.Infrastructure.Services
{
    public class BackupService : IBackupService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        private readonly string _backupFolder;

        public BackupService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
            _backupFolder = Path.Combine(Directory.GetCurrentDirectory(), "Backups");
            if (!Directory.Exists(_backupFolder))
            {
                Directory.CreateDirectory(_backupFolder);
            }
        }

        public async Task<bool> CreateBackupAsync(string type = "FULL")
        {
            try
            {
                var dbName = _context.Database.GetDbConnection().Database;
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string fileName = $"{dbName}_{type}_{timestamp}.bak";
                string fullPath = Path.Combine(_backupFolder, fileName);

                string sql = $"BACKUP DATABASE [{dbName}] TO DISK = '{fullPath}'";
                if (type == "DIFF")
                {
                    sql += " WITH DIFFERENTIAL";
                }

                await _context.Database.ExecuteSqlRawAsync(sql);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Backup failed: " + ex.Message);
                return false;
            }
        }

        public async Task<IEnumerable<BackupFileInfo>> GetBackupFilesAsync()
        {
            if (!Directory.Exists(_backupFolder)) return new List<BackupFileInfo>();
            
            var files = Directory.GetFiles(_backupFolder, "*.bak");
            var result = new List<BackupFileInfo>();

            foreach (var file in files)
            {
                var info = new FileInfo(file);
                result.Add(new BackupFileInfo
                {
                    FileName = info.Name,
                    FilePath = info.FullName,
                    CreatedDate = info.CreationTime,
                    SizeBytes = info.Length
                });
            }

            return await Task.FromResult(result.OrderByDescending(x => x.CreatedDate));
        }

        public async Task<bool> RestoreBackupAsync(string fileName)
        {
            try
            {
                string fullPath = Path.Combine(_backupFolder, fileName);
                if (!File.Exists(fullPath)) return false;

                var dbName = _context.Database.GetDbConnection().Database;
                var masterConnString = _config.GetConnectionString("DefaultConnection")!.Replace($"Database={dbName}", "Database=master");

                using var conn = new SqlConnection(masterConnString);
                await conn.OpenAsync();

                // Disconnect users and restore
                string sql = $@"
                    ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    RESTORE DATABASE [{dbName}] FROM DISK = '{fullPath}' WITH REPLACE;
                    ALTER DATABASE [{dbName}] SET MULTI_USER;
                ";

                using var cmd = new SqlCommand(sql, conn);
                await cmd.ExecuteNonQueryAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Restore failed: " + ex.Message);
                return false;
            }
        }
    }
}
