namespace InventoryManagementAPI.DTOs
{
    public class CreateRestockDTO
    {
        public int ProductID { get; set; }
        public int SupplierID { get; set; }
        public int QuantityAdded { get; set; }
        public decimal CostPriceAtRestock { get; set; }
        public string? Notes { get; set; } 
    }

    public class RestockHistoryDTO
    {
        public int RestockID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "";
        public int SupplierID { get; set; }
        public string SupplierName { get; set; } = "";
        public int QuantityAdded { get; set; }
        public decimal CostPriceAtRestock { get; set; }
        public decimal TotalCost { get; set; }
        public DateTime RestockDate { get; set; }
        public string Notes { get; set; } = "";
        public int? RestockedBy { get; set; }
        public string RestockedByName { get; set; } = "";
    }
}
