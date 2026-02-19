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
    [Authorize(Roles = "Admin,Manager")]
    public class RestockController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RestockController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateRestock([FromBody] CreateRestockDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.ProductID == dto.ProductID && p.IsActive);

                if (product == null)
                    return NotFound(new { message = "Product not found or inactive." });

                var supplier = await _context.Suppliers.FindAsync(dto.SupplierID);
                if (supplier == null)
                    return NotFound(new { message = "Supplier not found." });
              

                var userClaim = User.Claims.FirstOrDefault(c =>
                       c.Type == "UserID" ||
                       c.Type == "UserId" ||
                       c.Type == "userId" ||
                       c.Type == "id" ||
                       c.Type.Contains("nameidentifier"))?.Value;
                int? userId = int.TryParse(userClaim, out int parsedUserId) ? parsedUserId : (int?)null;

                var totalCost = dto.CostPriceAtRestock * dto.QuantityAdded;

                var restock = new RestockHistory
                {
                    ProductID = dto.ProductID,
                    SupplierID = dto.SupplierID,
                    QuantityAdded = dto.QuantityAdded,
                    CostPriceAtRestock = dto.CostPriceAtRestock,
                    TotalCost = totalCost,
                    Notes = dto.Notes ?? "",
                    RestockedBy = userId,
                    RestockDate = DateTime.UtcNow
                };

                _context.RestockHistories.Add(restock);
                product.CurrentQuantity += dto.QuantityAdded;
                product.LastModifiedDate = DateTime.Now;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                var created = await _context.RestockHistories
                    .Where(r => r.RestockID == restock.RestockID)
                    .Include(r => r.Product)
                    .Include(r => r.Supplier)
                    .Include(r => r.RestockedByUser)
                    .Select(r => new RestockHistoryDTO
                    {
                        RestockID = r.RestockID,
                        ProductID = r.ProductID,
                        ProductName = r.Product != null ? (r.Product.ProductName ?? "Unknown") : "Unknown",
                        SupplierID = r.SupplierID,
                        SupplierName = r.Supplier != null ? (r.Supplier.SupplierName ?? "Unknown") : "Unknown",
                        QuantityAdded = r.QuantityAdded,
                        CostPriceAtRestock = r.CostPriceAtRestock,
                        TotalCost = r.TotalCost,
                        RestockDate = r.RestockDate,
                        Notes = r.Notes ?? "",
                        RestockedBy = r.RestockedBy,
                        RestockedByName = r.RestockedByUser != null
                            ? (r.RestockedByUser.FullName ?? "Unknown").Trim()
                            : "Unknown"
                    })
                    .FirstOrDefaultAsync();

                return CreatedAtAction(nameof(GetRestockHistoryByProduct),
                    new { productId = dto.ProductID },
                    created);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRestockHistory(int page = 1, int pageSize = 20)
        {
            try
            {
                var totalCount = await _context.RestockHistories.CountAsync();

                var history = await _context.RestockHistories
                    .AsNoTracking()
                    .Include(r => r.Product)
                    .Include(r => r.Supplier)
                    .Include(r => r.RestockedByUser)
                    .OrderByDescending(r => r.RestockDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(r => new RestockHistoryDTO
                    {
                        RestockID = r.RestockID,
                        ProductID = r.ProductID,
                        ProductName = r.Product != null ? (r.Product.ProductName ?? "Unknown") : "Unknown",
                        SupplierID = r.SupplierID,
                        SupplierName = r.Supplier != null ? (r.Supplier.SupplierName ?? "Unknown") : "Unknown",
                        QuantityAdded = r.QuantityAdded,
                        CostPriceAtRestock = r.CostPriceAtRestock,
                        TotalCost = r.TotalCost,
                        RestockDate = r.RestockDate,
                        Notes = r.Notes ?? "",
                        RestockedBy = r.RestockedBy,
                        RestockedByName = r.RestockedByUser != null
                            ? (r.RestockedByUser.FullName ?? "Unknown").Trim()
                            : "Unknown"
                    })
                    .ToListAsync();

                return Ok(new
                {
                    total = totalCount,
                    page,
                    pageSize,
                    data = history
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetRestockHistoryByProduct(int productId, int page = 1, int pageSize = 20)
        {
            try
            {
                var totalCount = await _context.RestockHistories
                    .Where(r => r.ProductID == productId)
                    .CountAsync();

                var history = await _context.RestockHistories
                    .AsNoTracking()
                    .Include(r => r.Product)
                    .Include(r => r.Supplier)
                    .Include(r => r.RestockedByUser)
                    .Where(r => r.ProductID == productId)
                    .OrderByDescending(r => r.RestockDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(r => new RestockHistoryDTO
                    {
                        RestockID = r.RestockID,
                        ProductID = r.ProductID,
                        ProductName = r.Product != null ? (r.Product.ProductName ?? "Unknown") : "Unknown",
                        SupplierID = r.SupplierID,
                        SupplierName = r.Supplier != null ? (r.Supplier.SupplierName ?? "Unknown") : "Unknown",
                        QuantityAdded = r.QuantityAdded,
                        CostPriceAtRestock = r.CostPriceAtRestock,
                        TotalCost = r.TotalCost,
                        RestockDate = r.RestockDate,
                        Notes = r.Notes ?? "",
                        RestockedBy = r.RestockedBy,
                        RestockedByName = r.RestockedByUser != null
                            ? (r.RestockedByUser.FullName ?? "Unknown").Trim()
                            : "Unknown"
                    })
                    .ToListAsync();

                return Ok(new
                {
                    total = totalCount,
                    page,
                    pageSize,
                    data = history
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}