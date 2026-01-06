using DAL;
using Entities;
using Services.IServices;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services.Services
{
    public class SubCategoryService : ISubCategory
    {
        public async Task<bool> AddSubCategoryAsync(SubCategoryModel subCategory)
        {
            return await SubCategoryDAL.AddSubCategoryAsync(subCategory);
        }

        public async Task<List<SubCategoryModel>> GetSubCategoriesByCategoryIdAsync(int categoryId)
        {
            return await SubCategoryDAL.GetSubCategoriesByCategoryIdAsync(categoryId);
        }

        public async Task<List<SubCategoryModel>> GetAllSubCategoriesAsync()
        {
            return await SubCategoryDAL.GetAllSubCategoriesAsync();
        }

        public async Task<bool> UpdateSubCategoryAsync(SubCategoryModel subCategory)
        {
            return await SubCategoryDAL.UpdateSubCategoryAsync(subCategory);
        }

        public async Task<bool> DeleteSubCategoryAsync(int subCategoryId)
        {
            return await SubCategoryDAL.DeleteSubCategoryAsync(subCategoryId);
        }
    }
}
