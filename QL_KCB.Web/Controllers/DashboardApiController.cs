using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.Services;
using System;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardApiController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardApiController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("overview")]
        public async Task<IActionResult> GetOverview()
        {
            var stats = await _dashboardService.GetOverviewStatsAsync();
            return Ok(stats);
        }

        [HttpGet("revenue-7-days")]
        public async Task<IActionResult> GetRevenueLast7Days()
        {
            var data = await _dashboardService.GetRevenueLast7DaysAsync();
            return Ok(data);
        }

        [HttpGet("revenue-12-months")]
        public async Task<IActionResult> GetRevenue12Months([FromQuery] int? year)
        {
            int targetYear = year ?? DateTime.Now.Year;
            var data = await _dashboardService.GetRevenue12MonthsAsync(targetYear);
            return Ok(data);
        }

        [HttpGet("alerts")]
        public async Task<IActionResult> GetAlerts()
        {
            var expiring = await _dashboardService.GetExpiringDrugsCountAsync(30);
            var lowStock = await _dashboardService.GetLowStockDrugsCountAsync(10);
            return Ok(new { expiring, lowStock });
        }
    }
}
