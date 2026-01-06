using Entities;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL
{
    public static class SubCategoryDAL
    {
        private static async Task EnsureTableAsync(SqliteConnection con)
        {
            string query = @"
                CREATE TABLE IF NOT EXISTS SubCategory (
                    SubCategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
                    CategoryId INTEGER NOT NULL,
                    ServiceName TEXT
                );";

            using var cmd = new SqliteCommand(query, con);
            await cmd.ExecuteNonQueryAsync();
        }

        // CREATE
        public static async Task<bool> AddSubCategoryAsync(SubCategoryModel subCategory)
        {
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableAsync(con);

                string query = "INSERT INTO SubCategory (CategoryId, ServiceName) VALUES (@CategoryId, @ServiceName);";
                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@CategoryId", subCategory.CategoryId);
                cmd.Parameters.AddWithValue("@ServiceName", subCategory.ServiceName ?? string.Empty);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("AddSubCategoryAsync: " + ex.Message);
                return false;
            }
        }

        // READ BY CATEGORY
        public static async Task<List<SubCategoryModel>> GetSubCategoriesByCategoryIdAsync(int categoryId)
        {
            var list = new List<SubCategoryModel>();
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableAsync(con);

                string query = "SELECT SubCategoryId, CategoryId, ServiceName FROM SubCategory WHERE CategoryId=@CategoryId;";
                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@CategoryId", categoryId);

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new SubCategoryModel
                    {
                        SubCategoryId = reader.GetInt32(0),
                        CategoryId = reader.GetInt32(1),
                        ServiceName = reader.IsDBNull(2) ? null : reader.GetString(2)
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetSubCategoriesByCategoryIdAsync: " + ex.Message);
            }
            return list;
        }

        // READ ALL
        public static async Task<List<SubCategoryModel>> GetAllSubCategoriesAsync()
        {
            var list = new List<SubCategoryModel>();
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableAsync(con);

                string query = "SELECT SubCategoryId, CategoryId, ServiceName FROM SubCategory;";
                using var cmd = new SqliteCommand(query, con);

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new SubCategoryModel
                    {
                        SubCategoryId = reader.GetInt32(0),
                        CategoryId = reader.GetInt32(1),
                        ServiceName = reader.IsDBNull(2) ? null : reader.GetString(2)
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetAllSubCategoriesAsync: " + ex.Message);
            }
            return list;
        }

        // UPDATE
        public static async Task<bool> UpdateSubCategoryAsync(SubCategoryModel subCategory)
        {
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableAsync(con);

                string query = @"
                    UPDATE SubCategory 
                    SET CategoryId=@CategoryId, ServiceName=@ServiceName 
                    WHERE SubCategoryId=@SubCategoryId;";
                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@CategoryId", subCategory.CategoryId);
                cmd.Parameters.AddWithValue("@ServiceName", subCategory.ServiceName ?? string.Empty);
                cmd.Parameters.AddWithValue("@SubCategoryId", subCategory.SubCategoryId);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("UpdateSubCategoryAsync: " + ex.Message);
                return false;
            }
        }

        // DELETE
        public static async Task<bool> DeleteSubCategoryAsync(int subCategoryId)
        {
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableAsync(con);

                string query = "DELETE FROM SubCategory WHERE SubCategoryId=@SubCategoryId;";
                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@SubCategoryId", subCategoryId);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("DeleteSubCategoryAsync: " + ex.Message);
                return false;
            }
        }
    }
}
