namespace InventoryManagementAPI.DTOs
{
    public class SalesReportDTO
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int TotalTransactions { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalProfit { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalTax { get; set; }
        public List<DailySalesDTO> DailySales { get; set; } = new List<DailySalesDTO>();
        public List<TopProductDTO> TopProducts { get; set; } = new List<TopProductDTO>();

    }

    public class DailySalesDTO
    {
        public DateTime Date { get; set; }
        public int Transactions { get; set; }
        public decimal Revenue { get; set; }
        public decimal Profit { get; set; }
    }

    public class TopProductDTO
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "";
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
        public decimal Profit { get; set; }
    }

    public class InventoryReportDTO
    {
        public int TotalProducts { get; set; }
        public int LowStockProducts { get; set; }
        public int OutOfStockProducts { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public List<ProductDTO> Products { get; set; } = new List<ProductDTO>();
   
    }

    public class ProfitReportDTO
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalCost { get; set; }
        public decimal TotalProfit { get; set; }
        public decimal ProfitMargin { get; set; }
        public List<CategoryProfitDTO> ProfitByCategory { get; set; } = new List<CategoryProfitDTO>();
    }

    public class CategoryProfitDTO
    {
        public string CategoryName { get; set; } = "";
        public decimal Revenue { get; set; }
        public decimal Profit { get; set; }
        public decimal ProfitMargin { get; set; }
    }
}
