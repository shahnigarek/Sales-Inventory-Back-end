using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementAPI.Models
{
    [Table("RestockHistory")]
    public class RestockHistory
    {
        [Key]
        public int RestockID { get; set; }

        [Required]
        public int ProductID { get; set; }

        [Required]
        public int SupplierID { get; set; }

        [Required]
        public int QuantityAdded { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CostPriceAtRestock { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCost { get; set; }

        public DateTime RestockDate { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string? Notes { get; set; }

        public int? RestockedBy { get; set; }

        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; } = null!;

        [ForeignKey("SupplierID")]
        public virtual Supplier Supplier { get; set; } = null!;

        [ForeignKey("RestockedBy")]
        public virtual User? RestockedByUser { get; set; }
    }
}