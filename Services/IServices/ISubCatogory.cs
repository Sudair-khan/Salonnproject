using Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services.IServices
{
    public interface ISubCategory
    {
        // CREATE
        Task<bool> AddSubCategoryAsync(SubCategoryModel subCategory);

        // READ
        Task<List<SubCategoryModel>> GetSubCategoriesByCategoryIdAsync(int categoryId);

        // READ ALL
        Task<List<SubCategoryModel>> GetAllSubCategoriesAsync();

        // UPDATE
        Task<bool> UpdateSubCategoryAsync(SubCategoryModel subCategory);

        // DELETE
        Task<bool> DeleteSubCategoryAsync(int subCategoryId);
    }
}
