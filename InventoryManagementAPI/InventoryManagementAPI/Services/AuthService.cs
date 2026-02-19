using BCrypt.Net;
using InventoryManagementAPI.Data;
using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace InventoryManagementAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly string[] _allowedRoles = new[] { "Admin", "Manager", "Cashier" };

        public AuthService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task<LoginResponseDTO> Login(LoginDTO loginDto)
        {
            if (loginDto == null) throw new ArgumentNullException(nameof(loginDto));

            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Username == loginDto.Username.Trim() &&
                    u.IsActive);

            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password.Trim(), user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid username or password.");

            user.LastLoginDate = DateTime.Now;
            await _context.SaveChangesAsync();

            return new LoginResponseDTO
            {
                UserID = user.UserID,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                UserRole = user.UserRole,
                Token = GenerateJwtToken(user)
            };
        }
        [HttpPost("register")]
        [AllowAnonymous]  
        public async Task<UserDTO> Register(CreateUserDTO dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var role = dto.UserRole?.Trim();
            if (string.IsNullOrWhiteSpace(role) ||
                !_allowedRoles.Contains(role, StringComparer.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Invalid role. Must be Admin, Manager, or Cashier.");
            }

            dto.UserRole = System.Globalization.CultureInfo.CurrentCulture.TextInfo
                .ToTitleCase(role.ToLower());

            var exists = await _context.Users
                .AnyAsync(u => u.Username == dto.Username.Trim());

            if (exists)
                throw new InvalidOperationException("Username already exists.");

            var user = new User
            {
                Username = dto.Username.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                FullName = dto.FullName?.Trim(),
                Email = dto.Email?.Trim(),
                PhoneNumber = dto.PhoneNumber?.Trim(),
                UserRole = dto.UserRole,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new UserDTO
            {
                UserID = user.UserID,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                UserRole = user.UserRole,
                CreatedDate = user.CreatedDate,
                IsActive = user.IsActive
            };
        }

        public string GenerateJwtToken(User user)
        {
            var jwt = _configuration.GetSection("JwtSettings");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["SecretKey"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.UserRole),
                new Claim("FullName", user.FullName ?? ""),
                new Claim("Email", user.Email ?? "")
            };

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    double.TryParse(jwt["ExpirationMinutes"], out var m) ? m : 60),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}