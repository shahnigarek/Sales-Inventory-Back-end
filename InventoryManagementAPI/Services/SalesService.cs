using InventoryManagementAPI.Data;
using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementAPI.Services
{
    public class SalesService : ISalesService
    {
        private readonly ApplicationDbContext _context;

        public SalesService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<SaleResponseDTO> CreateSale(CreateSaleDTO dto, int userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var sale = new Sale
                {
                    UserID = userId,
                    PaymentMethod = dto.PaymentMethod,
                    CustomerName = dto.CustomerName,
                    Notes = dto.Notes,
                    SalesDetails = new List<SalesDetail>()
                };

                decimal subTotal = 0, totalTax = 0, totalProfit = 0;

                foreach (var item in dto.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductID);
                    if (product == null || product.CurrentQuantity < item.Quantity)
                        throw new Exception($"Insufficient stock for product ID {item.ProductID}");

                    decimal lineSubTotal = product.SellingPrice * item.Quantity;
                    decimal lineDiscount = item.DiscountAmount > 0 ? item.DiscountAmount : (lineSubTotal * item.DiscountPercentage / 100);
                    decimal afterDiscount = lineSubTotal - lineDiscount;
                    decimal lineTax = afterDiscount * (product.TaxRate / 100);
                    decimal lineTotal = afterDiscount + lineTax;
                    decimal lineCost = product.CostPrice * item.Quantity;
                    decimal lineProfit = afterDiscount - lineCost;
                    decimal marginPercentage = product.SellingPrice > 0 ? Math.Round((product.SellingPrice - product.CostPrice) / product.SellingPrice * 100, 2) : 0;

                    var saleDetail = new SalesDetail
                    {
                        Sale = sale,
                        ProductID = product.ProductID,
                        ProductName = product.ProductName,
                        Quantity = item.Quantity,
                        CostPrice = product.CostPrice,
                        SellingPrice = product.SellingPrice,
                        TaxRate = product.TaxRate,
                        DiscountAmount = item.DiscountAmount,
                        DiscountPercentage = item.DiscountPercentage,
                        SubTotal = lineSubTotal,
                        DiscountTotal = lineDiscount,
                        TaxAmount = lineTax,
                        LineTotal = lineTotal,
                        LineProfit = lineProfit,
                        MarginPercentage = marginPercentage
                    };

                    sale.SalesDetails.Add(saleDetail);

                    product.CurrentQuantity -= item.Quantity;
                    product.LastModifiedDate = DateTime.Now;

                    subTotal += lineSubTotal;
                    totalTax += lineTax;
                    totalProfit += lineProfit;
                }

                decimal saleDiscount = dto.DiscountAmount > 0 ? dto.DiscountAmount : subTotal * dto.DiscountPercentage / 100;
                sale.SubTotal = subTotal;
                sale.DiscountAmount = saleDiscount;
                sale.DiscountPercentage = dto.DiscountPercentage;
                sale.TaxAmount = totalTax;
                sale.TotalAmount = subTotal - saleDiscount + totalTax;
                sale.TotalProfit = totalProfit - saleDiscount;

                _context.Sales.Add(sale);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                var cashierName = (await _context.Users.FindAsync(userId))?.FullName ?? "";

                return new SaleResponseDTO
                {
                    SaleID = sale.SaleID,
                    SaleDate = sale.SaleDate,
                    CashierName = cashierName,
                    SubTotal = sale.SubTotal,
                    DiscountAmount = sale.DiscountAmount,
                    DiscountPercentage = sale.DiscountPercentage,
                    TaxAmount = sale.TaxAmount,
                    TotalAmount = sale.TotalAmount,
                    TotalProfit = sale.TotalProfit,
                    PaymentMethod = sale.PaymentMethod,
                    CustomerName = sale.CustomerName,
                    Notes = sale.Notes,
                    Items = sale.SalesDetails.Select(sd => new SaleDetailDTO
                    {
                        SaleDetailID = sd.SaleDetailID,
                        ProductID = sd.ProductID,
                        ProductName = sd.ProductName,
                        Quantity = sd.Quantity,
                        CostPrice = sd.CostPrice,
                        SellingPrice = sd.SellingPrice,
                        TaxRate = sd.TaxRate,
                        DiscountAmount = sd.DiscountAmount,
                        DiscountPercentage = sd.DiscountPercentage,
                        SubTotal = sd.SubTotal,
                        DiscountTotal = sd.DiscountTotal,
                        TaxAmount = sd.TaxAmount,
                        LineTotal = sd.LineTotal,
                        LineProfit = sd.LineProfit,
                        MarginPercentage = sd.MarginPercentage
                    }).ToList()
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<SaleResponseDTO?> GetSaleById(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.User)
                .Include(s => s.SalesDetails)
                .FirstOrDefaultAsync(s => s.SaleID == id);

            if (sale == null) return null;

            return MapSaleToDTO(sale);
        }

        public async Task<PaginatedResult<SaleResponseDTO>> GetAllSales(int page = 1, int pageSize = 20)
        {
            var query = _context.Sales
                .Include(s => s.User)
                .Include(s => s.SalesDetails)
                .OrderByDescending(s => s.SaleDate)
                .AsNoTracking();

            var total = await query.CountAsync();
            var sales = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PaginatedResult<SaleResponseDTO>
            {
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Data = sales.Select(MapSaleToDTO).ToList()
            };
        }

        public async Task<PaginatedResult<SaleResponseDTO>> GetSalesByDateRange(
       DateTime startDate,
       DateTime endDate,
       int page = 1,
       int pageSize = 20)
        {
            var endOfDay = endDate.Date.AddDays(1).AddTicks(-1); 

            var query = _context.Sales
                .Include(s => s.User)
                .Include(s => s.SalesDetails)
                .ThenInclude(sd => sd.Product)
                .Where(s => s.SaleDate >= startDate && s.SaleDate <= endOfDay)  
                .OrderByDescending(s => s.SaleDate)
                .AsNoTracking();

            var total = await query.CountAsync();

            var sales = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedResult<SaleResponseDTO>
            {
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Data = sales.Select(MapSaleToDTO).ToList()
            };
        }
        private SaleResponseDTO MapSaleToDTO(Sale sale)
        {
            return new SaleResponseDTO
            {
                SaleID = sale.SaleID,
                SaleDate = sale.SaleDate,
                CashierName = sale.User?.FullName ?? "",
                SubTotal = sale.SubTotal,
                DiscountAmount = sale.DiscountAmount,
                DiscountPercentage = sale.DiscountPercentage,
                TaxAmount = sale.TaxAmount,
                TotalAmount = sale.TotalAmount,
                TotalProfit = sale.TotalProfit,
                PaymentMethod = sale.PaymentMethod,
                CustomerName = sale.CustomerName,
                Notes = sale.Notes,
                Items = sale.SalesDetails.Select(sd => new SaleDetailDTO
                {
                    SaleDetailID = sd.SaleDetailID,
                    ProductID = sd.ProductID,
                    ProductName = sd.ProductName,
                    Quantity = sd.Quantity,
                    CostPrice = sd.CostPrice,
                    SellingPrice = sd.SellingPrice,
                    TaxRate = sd.TaxRate,
                    DiscountAmount = sd.DiscountAmount,
                    DiscountPercentage = sd.DiscountPercentage,
                    SubTotal = sd.SubTotal,
                    DiscountTotal = sd.DiscountTotal,
                    TaxAmount = sd.TaxAmount,
                    LineTotal = sd.LineTotal,
                    LineProfit = sd.LineProfit,
                    MarginPercentage = sd.MarginPercentage
                }).ToList()
            };
        }

        public async Task<PaginatedResult<SaleResponseDTO>> GetSalesByCashierId(
            int cashierId, DateTime? from, int page, int pageSize)
        {
            var query = _context.Sales
                .Include(s => s.SalesDetails)
                .ThenInclude(sd => sd.Product)
                .Include(s => s.User)
                .Where(s => s.UserID == cashierId);

            if (from.HasValue)
                query = query.Where(s => s.SaleDate >= from.Value);

            var total = await query.CountAsync();

            var sales = await query
                .OrderByDescending(s => s.SaleDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new SaleResponseDTO
                {
                    SaleID = s.SaleID,
                    SaleDate = s.SaleDate,
                    CashierName = s.User.FullName ?? s.User.Username,
                    SubTotal = s.SubTotal,
                    DiscountAmount = s.DiscountAmount,
                    DiscountPercentage = s.DiscountPercentage,
                    TaxAmount = s.TaxAmount,
                    TotalAmount = s.TotalAmount,
                    TotalProfit = s.TotalProfit,
                    PaymentMethod = s.PaymentMethod,
                    CustomerName = s.CustomerName,
                    Notes = s.Notes,
                    Items = s.SalesDetails.Select(d => new SaleDetailDTO
                    {
                        SaleDetailID = d.SaleDetailID,
                        ProductID = d.ProductID,
                        ProductName = d.ProductName,
                        Quantity = d.Quantity,
                        CostPrice = d.CostPrice,
                        SellingPrice = d.SellingPrice,
                        TaxRate = d.TaxRate,
                        DiscountAmount = d.DiscountAmount,
                        DiscountPercentage = d.DiscountPercentage,
                        SubTotal = d.SubTotal,
                        DiscountTotal = d.DiscountTotal,
                        TaxAmount = d.TaxAmount,
                        LineTotal = d.LineTotal,
                        LineProfit = d.LineProfit,
                        MarginPercentage = d.MarginPercentage
                    }).ToList()
                })
                .ToListAsync();

            return new PaginatedResult<SaleResponseDTO>
            {
                Data = sales,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }

    }

}
