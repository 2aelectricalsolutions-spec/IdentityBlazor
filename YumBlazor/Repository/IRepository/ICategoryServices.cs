using YumBlazor.Data.Models;

namespace YumBlazor.Repository.IRepository
{
    public interface ICategoryServices
    {
        Task<IEnumerable<Category>> GetCategories();
        Task<Category> GetCategoryById(int categoryId);
        Task AddCategory(Category category);
        Task UpdateCategory(Category category);
        Task DeleteCategory(int categoryId);
    }   
}
