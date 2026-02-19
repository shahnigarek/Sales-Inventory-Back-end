using InventoryManagementAPI.DTOs;

namespace InventoryManagementAPI.Services
{
    public interface ISalesService
    {
        Task<SaleResponseDTO> CreateSale(CreateSaleDTO dto, int userId);
        Task<SaleResponseDTO?> GetSaleById(int id);
        Task<PaginatedResult<SaleResponseDTO>> GetAllSales(int page = 1, int pageSize = 20);
        Task<PaginatedResult<SaleResponseDTO>> GetSalesByDateRange(DateTime startDate, DateTime endDate, int page = 1, int pageSize = 20);
        Task<PaginatedResult<SaleResponseDTO>> GetSalesByCashierId(int cashierId, DateTime? from = null, int page = 1, int pageSize = 50);
    }

    public class PaginatedResult<T>
    {
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public List<T> Data { get; set; } = new();
    }
}
