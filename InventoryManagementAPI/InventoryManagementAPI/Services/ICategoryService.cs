using InventoryManagementAPI.DTOs;

namespace InventoryManagementAPI.Services
{
    public interface ICategoryService
    {
        Task<List<CategoryDTO>> GetAllCategories();
        Task<CategoryDTO?> GetCategoryById(int id);
        Task<CategoryDTO> CreateCategory(CreateCategoryDTO dto);
        Task<CategoryDTO?> UpdateCategory(int id, CreateCategoryDTO dto);
        Task<bool> DeleteCategory(int id);
    }
}
