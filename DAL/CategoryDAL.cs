using Entities;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL
{
    public class CategoryDAL
    {
        public static async Task<bool> AddCategoryAsync(CategoryModel category)
        {
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();

                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS Category (
                        CategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
                        CategoryName TEXT NOT NULL,
                        CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                    );
                ";
                using var createCmd = new SqliteCommand(createTableQuery, con);
                await createCmd.ExecuteNonQueryAsync();

                string insertQuery = @"
                    INSERT INTO Category (CategoryName, CreatedAt)
                    VALUES (@CategoryName, @CreatedAt);
                ";
                using var cmd = new SqliteCommand(insertQuery, con);
                cmd.Parameters.AddWithValue("@CategoryName", category.CategoryName);
                cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);

                int rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in AddCategoryAsync: " + ex.Message);
                return false;
            }
        }

        public static async Task<bool> UpdateCategoryAsync(CategoryModel category)
        {
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();

                string updateQuery = @"
                    UPDATE Category
                    SET CategoryName = @CategoryName
                    WHERE CategoryId = @CategoryId;
                ";
                using var cmd = new SqliteCommand(updateQuery, con);
                cmd.Parameters.AddWithValue("@CategoryName", category.CategoryName);
                cmd.Parameters.AddWithValue("@CategoryId", category.CategoryId);

                int rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in UpdateCategoryAsync: " + ex.Message);
                return false;
            }
        }

        public static async Task<bool> DeleteCategoryAsync(int categoryId)
        {
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();

                string deleteQuery = @"
                    DELETE FROM Category
                    WHERE CategoryId = @CategoryId;
                ";
                using var cmd = new SqliteCommand(deleteQuery, con);
                cmd.Parameters.AddWithValue("@CategoryId", categoryId);

                int rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in DeleteCategoryAsync: " + ex.Message);
                return false;
            }
        }

        public static async Task<List<CategoryModel>> GetAllCategoriesAsync()
        {
            var categories = new List<CategoryModel>();

            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();

                string selectQuery = "SELECT CategoryId, CategoryName FROM Category ORDER BY CategoryName;";
                using var cmd = new SqliteCommand(selectQuery, con);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    categories.Add(new CategoryModel
                    {
                        CategoryId = reader.GetInt32(0),
                        CategoryName = reader.GetString(1)
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetAllCategoriesAsync: " + ex.Message);
            }

            return categories;
        }
    }
}
