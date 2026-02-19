using System.ComponentModel.DataAnnotations;

namespace InventoryManagementAPI.DTOs
{
    public class LoginDTO
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class LoginResponseDTO
    {
        public int UserID { get; set; }
        public string Username { get; set; } = "";
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string UserRole { get; set; } = "";
        public string Token { get; set; } = "";
    }

    public class UserDTO
    {
        public int UserID { get; set; }
        public string Username { get; set; } = "";
        public string? FullName { get; set; } 
        [EmailAddress]
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string UserRole { get; set; } = "";
        public DateTime CreatedDate { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateUserDTO
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string? FullName { get; set; } 
        [EmailAddress]
        public string? Email { get; set; } 
        public string? PhoneNumber { get; set; }
        public string UserRole { get; set; } = "";
    }

    public class UpdateUserDTO
    {
        public string? FullName { get; set; } 
        [EmailAddress]
        public string? Email { get; set; } 
        public string? PhoneNumber { get; set; } 
        public string UserRole { get; set; } = "";
    }
}
