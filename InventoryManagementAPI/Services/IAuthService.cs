using InventoryManagementAPI.Models;
using InventoryManagementAPI.DTOs;


namespace InventoryManagementAPI.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDTO> Login(LoginDTO loginDto);
        Task<UserDTO> Register(CreateUserDTO createUserDto);
        string GenerateJwtToken(User user);
    }

}
