namespace InventoryManagementAPI.DTOs
{
    public class CreateSaleDTO
    {
        public int UserID { get; set; }
        public string PaymentMethod { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string? Notes { get; set; } 
        public decimal DiscountAmount { get; set; } = 0;
        public decimal DiscountPercentage { get; set; } = 0;

        public List<SaleItemDTO> Items { get; set; } = new();
    }


    public class SaleItemDTO
    {
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal DiscountAmount { get; set; } = 0;
        public decimal DiscountPercentage { get; set; } = 0;
    }

    public class SaleResponseDTO
    {
        public int SaleID { get; set; }
        public DateTime SaleDate { get; set; }
        public string CashierName { get; set; } = "";
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalProfit { get; set; }
        public string PaymentMethod { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string? Notes { get; set; } 
        public List<SaleDetailDTO> Items { get; set; }= null!;
    }

    public class SaleDetailDTO
    {
        public int SaleDetailID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal TaxRate { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal SubTotal { get; set; }
        public decimal DiscountTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal LineTotal { get; set; }
        public decimal LineProfit { get; set; }
        public decimal MarginPercentage { get; set; }
    }
}
