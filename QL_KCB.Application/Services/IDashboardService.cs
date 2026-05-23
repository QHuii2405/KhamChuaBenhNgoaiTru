using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public class DashboardStats
    {
        public int TotalPatients { get; set; }
        public int TotalInvoices { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalServices { get; set; }
    }

    public class ChartData
    {
        public string Label { get; set; } = string.Empty;
        public decimal Value { get; set; }
    }

    public interface IDashboardService
    {
        Task<DashboardStats> GetOverviewStatsAsync();
        Task<IEnumerable<ChartData>> GetRevenueLast7DaysAsync();
        Task<IEnumerable<ChartData>> GetRevenue12MonthsAsync(int year);
        Task<int> GetExpiringDrugsCountAsync(int daysThreshold);
        Task<int> GetLowStockDrugsCountAsync(int stockThreshold);
    }
}
