using QL_KCB.Domain.Entities;
using QL_KCB.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DashboardStats> GetOverviewStatsAsync()
        {
            var patients = await _unitOfWork.Repository<BenhNhan>().GetAllAsync();
            var invoices = await _unitOfWork.Repository<HoaDon>().GetAllAsync();
            var services = await _unitOfWork.Repository<DichVu>().GetAllAsync();

            return new DashboardStats
            {
                TotalPatients = patients.Count(),
                TotalInvoices = invoices.Count(),
                TotalRevenue = invoices.Where(x => x.TrangThaiThanhToan == "DaThanhToan").Sum(x => x.TongTienGoc ?? 0),
                TotalServices = services.Count()
            };
        }

        public async Task<IEnumerable<ChartData>> GetRevenueLast7DaysAsync()
        {
            var invoices = await _unitOfWork.Repository<HoaDon>().GetAllAsync();
            var last7Days = Enumerable.Range(0, 7)
                .Select(i => DateTime.Today.AddDays(-i))
                .OrderBy(d => d)
                .ToList();

            var data = new List<ChartData>();
            foreach (var date in last7Days)
            {
                var sum = invoices
                    .Where(x => x.NgayThanhToan?.Date == date && x.TrangThaiThanhToan == "DaThanhToan")
                    .Sum(x => x.TongTienGoc ?? 0);
                
                data.Add(new ChartData { Label = date.ToString("dd/MM"), Value = sum });
            }
            return data;
        }

        public async Task<IEnumerable<ChartData>> GetRevenue12MonthsAsync(int year)
        {
            var invoices = await _unitOfWork.Repository<HoaDon>().GetAllAsync();
            var data = new List<ChartData>();

            for (int month = 1; month <= 12; month++)
            {
                var sum = invoices
                    .Where(x => x.NgayThanhToan?.Year == year && x.NgayThanhToan?.Month == month && x.TrangThaiThanhToan == "DaThanhToan")
                    .Sum(x => x.TongTienGoc ?? 0);
                
                data.Add(new ChartData { Label = $"Tháng {month}", Value = sum });
            }
            return data;
        }

        public async Task<int> GetExpiringDrugsCountAsync(int daysThreshold)
        {
            // Placeholder: Need TonKho entity to check expiration date
            // Assuming we just return 0 for now until Kho module is fully fleshed out
            return await Task.FromResult(0);
        }

        public async Task<int> GetLowStockDrugsCountAsync(int stockThreshold)
        {
            // Placeholder: Need TonKho entity to check SoLuong
            return await Task.FromResult(0);
        }
    }
}
