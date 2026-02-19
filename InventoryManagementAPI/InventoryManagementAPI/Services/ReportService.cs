using InventoryManagementAPI.Data;
using InventoryManagementAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementAPI.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<SalesReportDTO> GetSalesReport(DateTime? startDate, DateTime? endDate)
        {
            var start = startDate ?? DateTime.Now.AddMonths(-1);
            var end = endDate ?? DateTime.Now;

            var sales = await _context.Sales
                .Where(s => s.SaleDate >= start && s.SaleDate <= end)
                .ToListAsync();

            var dailySales = sales
                .GroupBy(s => s.SaleDate.Date)
                .Select(g => new DailySalesDTO
                {
                    Date = g.Key,
                    Transactions = g.Count(),
                    Revenue = g.Sum(s => s.TotalAmount),
                    Profit = g.Sum(s => s.TotalProfit)
                })
                .OrderBy(d => d.Date)
                .ToList();

            var topProducts = await _context.SalesDetails
                .Where(sd => sd.Sale.SaleDate >= start && sd.Sale.SaleDate <= end)
                .GroupBy(sd => new { sd.ProductID, sd.ProductName })
                .Select(g => new TopProductDTO
                {
                    ProductID = g.Key.ProductID,
                    ProductName = g.Key.ProductName ?? "Unknown",
                    QuantitySold = g.Sum(sd => sd.Quantity),
                    Revenue = g.Sum(sd => sd.LineTotal),
                    Profit = g.Sum(sd => sd.LineProfit)
                })
                .OrderByDescending(p => p.Revenue)
                .Take(10)
                .ToListAsync();

            return new SalesReportDTO
            {
                StartDate = start,
                EndDate = end,
                TotalTransactions = sales.Count,
                TotalRevenue = sales.Sum(s => s.TotalAmount),
                TotalProfit = sales.Sum(s => s.TotalProfit),
                TotalDiscount = sales.Sum(s => s.DiscountAmount),
                TotalTax = sales.Sum(s => s.TaxAmount),
                DailySales = dailySales,
                TopProducts = topProducts
            };
        }

        public async Task<InventoryReportDTO> GetInventoryReport()
        {
            var products = await _context.Products
                .Where(p => p.IsActive)
                .Select(p => new ProductDTO
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName ?? "Unknown",
                    ProductCode = p.ProductCode ?? "Unknown",
                    CategoryName = p.Category != null ? (p.Category.CategoryName ?? "Unknown") : "Unknown",
                    SupplierName = p.Supplier != null ? (p.Supplier.SupplierName ?? "Unknown") : "Unknown",
                    CurrentQuantity = p.CurrentQuantity,
                    LowStockThreshold = p.LowStockThreshold,
                    CostPrice = p.CostPrice,
                    SellingPrice = p.SellingPrice,
                    StockStatus = p.StockStatus
                })
                .ToListAsync();

            return new InventoryReportDTO
            {
                TotalProducts = products.Count,
                LowStockProducts = products.Count(p => p.CurrentQuantity <= p.LowStockThreshold && p.CurrentQuantity > 0),
                OutOfStockProducts = products.Count(p => p.CurrentQuantity == 0),
                TotalInventoryValue = products.Sum(p => p.CostPrice * p.CurrentQuantity),
                Products = products
            };
        }

        public async Task<ProfitReportDTO> GetProfitReport(DateTime? startDate, DateTime? endDate)
        {
            var start = startDate ?? DateTime.Now.AddMonths(-1);
            var end = endDate ?? DateTime.Now;

            var sales = await _context.Sales
                .Include(s => s.SalesDetails)
                    .ThenInclude(sd => sd.Product)
                        .ThenInclude(p => p.Category)
                .Where(s => s.SaleDate >= start && s.SaleDate <= end)
                .ToListAsync();

            var totalRevenue = sales.Sum(s => s.TotalAmount);
            var totalProfit = sales.Sum(s => s.TotalProfit);

            var profitByCategory = sales
                .SelectMany(s => s.SalesDetails)
                .GroupBy(sd => sd.Product?.Category?.CategoryName ?? "Unknown")
                .Select(g => new CategoryProfitDTO
                {
                    CategoryName = g.Key,
                    Revenue = g.Sum(sd => sd.LineTotal),
                    Profit = g.Sum(sd => sd.LineProfit),
                    ProfitMargin = g.Sum(sd => sd.LineTotal) > 0
                        ? Math.Round((g.Sum(sd => sd.LineProfit) / g.Sum(sd => sd.LineTotal) * 100), 2)
                        : 0
                })
                .OrderByDescending(c => c.Profit)
                .ToList();

            return new ProfitReportDTO
            {
                StartDate = start,
                EndDate = end,
                TotalRevenue = totalRevenue,
                TotalCost = totalRevenue - totalProfit,
                TotalProfit = totalProfit,
                ProfitMargin = totalRevenue > 0 ? Math.Round((totalProfit / totalRevenue * 100), 2) : 0,
                ProfitByCategory = profitByCategory
            };
        }
    }
}