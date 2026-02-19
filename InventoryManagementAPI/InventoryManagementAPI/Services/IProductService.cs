using InventoryManagementAPI.DTOs;

namespace InventoryManagementAPI.Services
{
    public interface IProductService
    {
        Task<List<ProductDTO>> GetAllProducts();
        Task<ProductDTO> GetProductById(int id);
        Task<ProductDTO> GetProductByCode(string code);
        Task<List<ProductDTO>> SearchProducts(string searchTerm);
        Task<List<ProductDTO>> GetLowStockProducts();
        Task<ProductDTO> CreateProduct(CreateProductDTO dto);
        Task<ProductDTO> UpdateProduct(int id, UpdateProductDTO dto);
        Task<bool> DeleteProduct(int id);
    }

}