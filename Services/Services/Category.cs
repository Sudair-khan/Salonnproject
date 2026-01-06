using DAL;
using Entities;
using Services.IServices;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services.Services
{
    public class CategoryService : ICategory
    {
        public async Task<bool> AddCategoryAsync(CategoryModel category)
        {
            return await CategoryDAL.AddCategoryAsync(category);
        }

        public async Task<bool> UpdateCategoryAsync(CategoryModel category)
        {
            return await CategoryDAL.UpdateCategoryAsync(category);
        }

        public async Task<bool> DeleteCategoryAsync(int categoryId)
        {
            return await CategoryDAL.DeleteCategoryAsync(categoryId);
        }

        public async Task<List<CategoryModel>> GetAllCategoriesAsync()
        {
            return await CategoryDAL.GetAllCategoriesAsync();
        }
    }
}
