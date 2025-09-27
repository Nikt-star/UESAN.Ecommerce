using UESAN.Ecommerce.CORE.Core.Entities;

namespace UESAN.Ecommerce.CORE.Core.Interfaces
{
    public interface ICategoryRepository
    {
        Task DeleteCategory(int id);
        Task DeleteCategoryLogin(int id);
        Task<IEnumerable<Category>> GetAllCategories();
        IEnumerable<Category> GetCategories();
        Task<Category?> GetCategoryById(int id);
        Task<int> InsertCategory(Category category);
        Task UpdateCategory(Category category);
    }
}