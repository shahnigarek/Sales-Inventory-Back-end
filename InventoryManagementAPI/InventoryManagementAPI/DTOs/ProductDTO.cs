namespace InventoryManagementAPI.DTOs
{
    public class ProductDTO
    {
        public int ProductID { get; set; }
        public  string ProductName { get; set; } = "";
        public  string ProductCode { get; set; } = "";
        public int CategoryID { get; set; }
        public  string CategoryName { get; set; } = "";
        public int SupplierID { get; set; }
        public  string SupplierName { get; set; } = "";
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal TaxRate { get; set; }
        public int CurrentQuantity { get; set; }
        public int LowStockThreshold { get; set; }
        public  string Description { get; set; } = "";
        public decimal ProfitPerUnit { get; set; }
        public decimal MarginPercentage { get; set; }
        public  string StockStatus { get; set; } = "";
        public bool IsLowStock { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateProductDTO
    {
        public  string ProductName { get; set; } = "";
        public  string ProductCode { get; set; } = "";
        public int CategoryID { get; set; }
        public int SupplierID { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal TaxRate { get; set; }
        public int CurrentQuantity { get; set; }
        public int LowStockThreshold { get; set; }
        public  string Description { get; set; } = "";
    }

    public class UpdateProductDTO
    {
        public  string ProductName { get; set; } = "";
        public int CategoryID { get; set; }
        public int SupplierID { get; set; }
        public string ProductCode { get; set; } = "";

        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal TaxRate { get; set; }
        public int LowStockThreshold { get; set; }
        public int CurrentQuantity { get; set; }
        public  string Description { get; set; } = "";
    }
}
