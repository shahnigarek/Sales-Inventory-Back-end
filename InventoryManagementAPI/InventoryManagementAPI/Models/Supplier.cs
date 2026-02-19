using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementAPI.Models
{
    [Table("Suppliers")]
    public class Supplier
    {
        [Key]
        public int SupplierID { get; set; }

        [Required]
        [StringLength(200)]
        public string? SupplierName { get; set; }  

        [StringLength(100)]
        public string? ContactPerson { get; set; }  

        [StringLength(20)]
        public string? PhoneNumber { get; set; } 

        [StringLength(100)]
        [EmailAddress]
        public string? Email { get; set; } 

        [StringLength(500)]
        public string? Address { get; set; }  

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();  

        public virtual ICollection<RestockHistory> RestockHistories { get; set; } = new List<RestockHistory>();  
    }
}