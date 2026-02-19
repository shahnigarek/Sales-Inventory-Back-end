using Microsoft.EntityFrameworkCore;
using InventoryManagementAPI.Data;
using InventoryManagementAPI.DTOs;

namespace InventoryManagementAPI.Services
{
    public interface IReportService
    {
        Task<SalesReportDTO> GetSalesReport(DateTime? startDate, DateTime? endDate);
        Task<InventoryReportDTO> GetInventoryReport();
        Task<ProfitReportDTO> GetProfitReport(DateTime? startDate, DateTime? endDate);
    }
}