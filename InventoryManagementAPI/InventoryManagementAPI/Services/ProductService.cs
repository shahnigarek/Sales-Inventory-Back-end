using InventoryManagementAPI.Data;
using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementAPI.Services
{
        public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductDTO>> GetAllProducts()
        {
            return await _context.Products
                .Where(p => p.IsActive)
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Select(p => new ProductDTO
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    ProductCode = p.ProductCode,
                    SellingPrice = p.SellingPrice,
                    CostPrice = p.CostPrice,
                    TaxRate = p.TaxRate,
                    CurrentQuantity = p.CurrentQuantity,
                    LowStockThreshold = p.LowStockThreshold,
                    CategoryID = p.CategoryID,
                    CategoryName = p.Category.CategoryName,
                    SupplierID = p.SupplierID,
                    SupplierName = p.Supplier.SupplierName
                })
                .ToListAsync();
        }


        public async Task<ProductDTO> GetProductById(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductID == id && p.IsActive);

            if (product == null)
                throw new KeyNotFoundException($"Product with ID {id} not found");

            return MapToDTO(product);
        }

        public async Task<ProductDTO> GetProductByCode(string code)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductCode == code && p.IsActive);

            if (product == null)
                throw new KeyNotFoundException($"Product with code '{code}' not found");

            return MapToDTO(product);
        }




        public async Task<List<ProductDTO>> SearchProducts(string searchTerm)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.IsActive &&
                    (p.ProductName.Contains(searchTerm) ||
                     p.ProductCode.Contains(searchTerm) ||
     (p.Category != null && p.Category.CategoryName.Contains(searchTerm))))
                .Select(p => MapToDTO(p))
                .ToListAsync();
        }

        public async Task<List<ProductDTO>> GetLowStockProducts()
        {
            return await _context.Products
                .Where(p => p.CurrentQuantity <= p.LowStockThreshold && p.IsActive)
                .Select(p => new ProductDTO
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    ProductCode = p.ProductCode,
                    CurrentQuantity = p.CurrentQuantity,
                    LowStockThreshold = p.LowStockThreshold,
                    CategoryName = p.Category.CategoryName
                })
                .ToListAsync();
        }


        public async Task<ProductDTO> CreateProduct(CreateProductDTO dto)
        {
            if (!await _context.Categories.AnyAsync(c => c.CategoryID == dto.CategoryID && c.IsActive))
                throw new ArgumentException("Invalid Category ID");

            if (!await _context.Suppliers.AnyAsync(s => s.SupplierID == dto.SupplierID && s.IsActive))
                throw new ArgumentException("Invalid Supplier ID");

            if (await _context.Products.AnyAsync(p => p.ProductCode == dto.ProductCode && p.IsActive))
                throw new ArgumentException("Product code already exists");
            if (string.IsNullOrWhiteSpace(dto.ProductName))
                throw new ArgumentException("Product Name is required");

            var product = new Product
            {
                ProductName = dto.ProductName,
                ProductCode = dto.ProductCode,
                CategoryID = dto.CategoryID,
                SupplierID = dto.SupplierID,
                CostPrice = dto.CostPrice,
                SellingPrice = dto.SellingPrice,
                TaxRate = dto.TaxRate,
                CurrentQuantity = dto.CurrentQuantity,
                LowStockThreshold = dto.LowStockThreshold,
                Description = dto.Description
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return await GetProductById(product.ProductID);
        }


        public async Task<ProductDTO> UpdateProduct(int id, UpdateProductDTO dto)
        {
            if (!await _context.Categories.AnyAsync(c => c.CategoryID == dto.CategoryID && c.IsActive))
                throw new ArgumentException("Invalid Category ID");

            if (!await _context.Suppliers.AnyAsync(s => s.SupplierID == dto.SupplierID && s.IsActive))
                throw new ArgumentException("Invalid Supplier ID");
            if (await _context.Products.AnyAsync(p => p.ProductCode == dto.ProductCode && p.ProductID != id && p.IsActive))
                throw new ArgumentException("Another product with the same code already exists");
            if (string.IsNullOrWhiteSpace(dto.ProductName))
                throw new ArgumentException("Product Name is required");
            
            if (string.IsNullOrWhiteSpace(dto.ProductCode))
                throw new ArgumentException("Product Code is required");
            var product = await _context.Products.FindAsync(id);
            if (product == null || !product.IsActive)
                return null;

            product.ProductName = dto.ProductName;
            product.CategoryID = dto.CategoryID;
            product.SupplierID = dto.SupplierID;
            product.CostPrice = dto.CostPrice;
            product.SellingPrice = dto.SellingPrice;
            product.TaxRate = dto.TaxRate;
            product.LowStockThreshold = dto.LowStockThreshold;
            product.Description = dto.Description;
            product.LastModifiedDate = DateTime.Now;


            await _context.SaveChangesAsync();
            return await GetProductById(id);
        }

        public async Task<bool> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null || !product.IsActive)
                return false;

            product.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }


        private ProductDTO MapToDTO(Product product)
        {
            var profitPerUnit = product.SellingPrice - product.CostPrice;
            var marginPercentage = product.SellingPrice != 0 ? (profitPerUnit / product.SellingPrice) * 100 : 0;
            var isLowStock = product.CurrentQuantity <= product.LowStockThreshold;
            var stockStatus = product.CurrentQuantity == 0 ? "Out of Stock" :
                              isLowStock ? "Low Stock" : "In Stock";

            return new ProductDTO
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                ProductCode = product.ProductCode,
                CategoryID = product.CategoryID,
                CategoryName = product.Category?.CategoryName ?? "",
                SupplierID = product.SupplierID,
                SupplierName = product.Supplier?.SupplierName ?? "",
                CostPrice = product.CostPrice,
                SellingPrice = product.SellingPrice,
                TaxRate = product.TaxRate,
                CurrentQuantity = product.CurrentQuantity,
                LowStockThreshold = product.LowStockThreshold,
                Description = product.Description,
                ProfitPerUnit = profitPerUnit,
                MarginPercentage = marginPercentage,
                StockStatus = stockStatus,
                IsLowStock = isLowStock,
                IsActive = product.IsActive
            };
        }

    }
}
