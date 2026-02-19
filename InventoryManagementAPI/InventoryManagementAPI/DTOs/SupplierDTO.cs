using System.ComponentModel.DataAnnotations;

namespace InventoryManagementAPI.DTOs
{
    public class SupplierDTO
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; } = "";
        public string ContactPerson { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        [EmailAddress]
        public string? Email { get; set; }  
        public string Address { get; set; } = "";
        public bool IsActive { get; set; }
    }

    public class CreateSupplierDTO
    {
        [Required]
        public string SupplierName { get; set; } = "";
        public string? ContactPerson { get; set; }  
        public string? PhoneNumber { get; set; }  
        [EmailAddress]
        public string? Email { get; set; }  
        public string? Address { get; set; } 
    }
}