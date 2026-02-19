using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InventoryManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SalesController : ControllerBase
    {
        private readonly ISalesService _salesService;

        public SalesController(ISalesService salesService)
        {
            _salesService = salesService;
        }
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                           ?? User.FindFirst("sub")?.Value
                           ?? User.FindFirst("id")?.Value;

            if (!int.TryParse(userIdClaim, out int userId) || userId <= 0)
                throw new UnauthorizedAccessException("Invalid user ID");

            return userId;
        }
        [HttpPost]
        public async Task<IActionResult> CreateSale([FromBody] CreateSaleDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                               ?? User.FindFirst("sub")?.Value
                               ?? User.FindFirst("id")?.Value;

                if (!int.TryParse(userIdClaim, out int userId) || userId <= 0)
                    return Unauthorized(new { message = "Invalid or missing user ID in token." });

                var sale = await _salesService.CreateSale(dto, userId);
                return CreatedAtAction(nameof(GetSaleById), new { id = sale.SaleID }, sale);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSaleById(int id)
        {
            try
            {
                var sale = await _salesService.GetSaleById(id);
                if (sale == null)
                    return NotFound(new { message = "Sale not found" });

                return Ok(sale);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        [HttpGet("my-sales")]
        public async Task<IActionResult> GetMySales(
            [FromQuery] DateTime? from = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            try
            {
                int userId = GetCurrentUserId();
                var startDate = from ?? DateTime.Today.AddDays(-30);

                var sales = await _salesService.GetSalesByCashierId(userId, startDate, page, pageSize);
                return Ok(sales);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetAllSales(int page = 1, int pageSize = 1000) 
        {
            try
            {
                var result = await _salesService.GetAllSales(page, pageSize);

                if (Request.Query.ContainsKey("simple") || page == 1 && pageSize >= 1000)
                    return Ok(result.Data); 

                return Ok(result); 
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        [HttpGet("date-range")]
        public async Task<IActionResult> GetSalesByDateRange(
     [FromQuery] DateTime startDate,
     [FromQuery] DateTime endDate,
     int page = 1,
     int pageSize = 20)
        {
            try
            {
                var endOfDay = endDate.Date.AddDays(1).AddTicks(-1); 

                var sales = await _salesService.GetSalesByDateRange(startDate, endOfDay, page, pageSize);

                return Ok(sales);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
