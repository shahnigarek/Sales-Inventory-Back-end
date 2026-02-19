using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InventoryManagementAPI.Services;

namespace InventoryManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Manager")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("sales")]
        public async Task<IActionResult> GetSalesReport(DateTime? startDate, DateTime? endDate)
        {
            return Ok(await _reportService.GetSalesReport(startDate, endDate));
        }

        [HttpGet("inventory")]
        public async Task<IActionResult> GetInventoryReport()
        {
            return Ok(await _reportService.GetInventoryReport());
        }

        [HttpGet("profit")]
        public async Task<IActionResult> GetProfitReport(DateTime? startDate, DateTime? endDate)
        {
            return Ok(await _reportService.GetProfitReport(startDate, endDate));
        }
    }
}
