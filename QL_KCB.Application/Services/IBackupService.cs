using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public class BackupFileInfo
    {
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public long SizeBytes { get; set; }
    }

    public interface IBackupService
    {
        Task<bool> CreateBackupAsync(string type = "FULL");
        Task<IEnumerable<BackupFileInfo>> GetBackupFilesAsync();
        Task<bool> RestoreBackupAsync(string fileName);
    }
}
