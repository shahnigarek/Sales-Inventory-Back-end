using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementAPI.Models
{
    [Table("Sales")]
    public class Sale
    {
        [Key]
        public int SaleID { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.Now;

        [Required]
        public int UserID { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0;

        [Column(TypeName = "decimal(5,2)")]
        public decimal DiscountPercentage { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalProfit { get; set; }

        [StringLength(50)]
        public string PaymentMethod { get; set; } = "";

        [StringLength(100)]
        public string CustomerName { get; set; } = "";

        [StringLength(500)]
        public string? Notes { get; set; } 

        [ForeignKey("UserID")]
        public virtual User User { get; set; } = null!;

        public virtual ICollection<SalesDetail> SalesDetails { get; set; } = null!;
    }
}
