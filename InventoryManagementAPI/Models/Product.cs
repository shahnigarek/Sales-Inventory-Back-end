using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementAPI.Models
{
    [Table("Products")]
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        [Required]
        [StringLength(200)]
        public string ProductName { get; set; } = "";

        [Required]
        [StringLength(50)]
        public string ProductCode { get; set; } = "";

        [Required]
        public int CategoryID { get; set; }

        [Required]
        public int SupplierID { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CostPrice { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal SellingPrice { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal TaxRate { get; set; } = 0;

        [Required]
        public int CurrentQuantity { get; set; } = 0;

        [Required]
        public int LowStockThreshold { get; set; } = 10;

        [StringLength(1000)]
        public string Description { get; set; } = "";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime LastModifiedDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        [ForeignKey("CategoryID")]
        public virtual Category Category { get; set; } = null!;

        [ForeignKey("SupplierID")]
        public virtual Supplier Supplier { get; set; } = null!;

        public virtual ICollection<SalesDetail> SalesDetails { get; set; } = null!;
        public virtual ICollection<RestockHistory> RestockHistories { get; set; } = null!;

        [NotMapped]
        public decimal ProfitPerUnit => SellingPrice - CostPrice;

        [NotMapped]
        public decimal MarginPercentage => SellingPrice > 0 ?
            Math.Round(((SellingPrice - CostPrice) / SellingPrice * 100), 2) : 0;

        [NotMapped]
        public string StockStatus
        {
            get
            {
                if (CurrentQuantity == 0) return "Out of Stock";
                if (CurrentQuantity <= LowStockThreshold) return "Low Stock";
                return "In Stock";
            }
        }

        [NotMapped]
        public bool IsLowStock => CurrentQuantity <= LowStockThreshold;
    }
}