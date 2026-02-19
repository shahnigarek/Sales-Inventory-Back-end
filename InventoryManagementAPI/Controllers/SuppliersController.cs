using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using InventoryManagementAPI.Data;
using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Models;

namespace InventoryManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SuppliersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SuppliersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSuppliers()
        {
            try
            {
                var suppliers = await _context.Suppliers
                    .Where(s => s.IsActive)
                    .Select(s => new SupplierDTO
                    {
                        SupplierID = s.SupplierID,
                        SupplierName = s.SupplierName ?? "Unknown Supplier",
                        ContactPerson = s.ContactPerson ?? "",
                        PhoneNumber = s.PhoneNumber ?? "",
                        Email = s.Email ?? "",
                        Address = s.Address ?? "",
                        IsActive = s.IsActive
                    })
                    .ToListAsync();

                return Ok(suppliers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error loading suppliers",
                    detail = ex.Message
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSupplierById(int id)
        {
            try
            {
                var supplier = await _context.Suppliers
                    .Where(s => s.SupplierID == id && s.IsActive)
                    .Select(s => new SupplierDTO
                    {
                        SupplierID = s.SupplierID,
                        SupplierName = s.SupplierName ?? "Unknown Supplier",
                        ContactPerson = s.ContactPerson ?? "",
                        PhoneNumber = s.PhoneNumber ?? "",
                        Email = s.Email ?? "",
                        Address = s.Address ?? "",
                        IsActive = s.IsActive
                    })
                    .FirstOrDefaultAsync();

                if (supplier == null)
                    return NotFound(new { message = "Supplier not found" });

                return Ok(supplier);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> CreateSupplier([FromBody] CreateSupplierDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var supplier = new Supplier
                {
                    SupplierName = dto.SupplierName,
                    ContactPerson = dto.ContactPerson ?? "",
                    PhoneNumber = dto.PhoneNumber ?? "",
                    Email = dto.Email ?? "",
                    Address = dto.Address ?? ""
                };

                _context.Suppliers.Add(supplier);
                await _context.SaveChangesAsync();

                var result = await _context.Suppliers
                    .Where(s => s.SupplierID == supplier.SupplierID)
                    .Select(s => new SupplierDTO
                    {
                        SupplierID = s.SupplierID,
                        SupplierName = s.SupplierName ?? "Unknown Supplier",
                        ContactPerson = s.ContactPerson ?? "",
                        PhoneNumber = s.PhoneNumber ?? "",
                        Email = s.Email ?? "",
                        Address = s.Address ?? "",
                        IsActive = s.IsActive
                    })
                    .FirstOrDefaultAsync();

                return CreatedAtAction(nameof(GetSupplierById), new { id = supplier.SupplierID }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> UpdateSupplier(int id, [FromBody] CreateSupplierDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.SupplierName))
                return BadRequest(new { message = "SupplierName is required." });

            try
            {
                var supplier = await _context.Suppliers.FindAsync(id);
                if (supplier == null || !supplier.IsActive)
                    return NotFound(new { message = "Supplier not found" });

                supplier.SupplierName = dto.SupplierName;
                supplier.ContactPerson = dto.ContactPerson ?? "";
                supplier.PhoneNumber = dto.PhoneNumber ?? "";
                supplier.Email = dto.Email ?? "";
                supplier.Address = dto.Address ?? "";

                await _context.SaveChangesAsync();

                var result = await _context.Suppliers
                    .Where(s => s.SupplierID == id)
                    .Select(s => new SupplierDTO
                    {
                        SupplierID = s.SupplierID,
                        SupplierName = s.SupplierName ?? "Unknown Supplier",
                        ContactPerson = s.ContactPerson ?? "",
                        PhoneNumber = s.PhoneNumber ?? "",
                        Email = s.Email ?? "",
                        Address = s.Address ?? "",
                        IsActive = s.IsActive
                    })
                    .FirstOrDefaultAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            try
            {
                var supplier = await _context.Suppliers.FindAsync(id);
                if (supplier == null)
                    return NotFound(new { message = "Supplier not found" });

                supplier.IsActive = false;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Supplier deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}