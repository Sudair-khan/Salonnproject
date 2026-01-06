using System.Collections.Generic;
using System.Threading.Tasks;
using Entities;

namespace Services.IServices
{
    public interface ICategory
    {
        Task<bool> AddCategoryAsync(CategoryModel category);          // Add new category
        Task<bool> UpdateCategoryAsync(CategoryModel category);       // Update existing category
        Task<bool> DeleteCategoryAsync(int categoryId);               // Delete category by ID
        Task<List<CategoryModel>> GetAllCategoriesAsync();            // Get all categories
    }
}
