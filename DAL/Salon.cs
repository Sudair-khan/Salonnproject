//using Entities;
//using Microsoft.Data.Sqlite;
//using System;
//using System.Threading.Tasks;

//namespace DAL
//{
//    public class SubCategoryDAL
//    {
//        public static async Task<bool> AddSubCategoryAsync(SubCategoryModel subCategory)
//        {
//            try
//            {
//                using var con = DBHelper.GetConnection();
//                await con.OpenAsync();

//                // Create table if not exists
//                string createTableQuery = @"
//                    CREATE TABLE IF NOT EXISTS SubCategory (
//                        SubCategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
//                        CategoryId INTEGER NOT NULL,
//                        ServiceName TEXT NOT NULL,
                        
//                        CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
//                    );
//                ";

//                using var createCmd = new SqliteCommand(createTableQuery, con);
//                await createCmd.ExecuteNonQueryAsync();

//                // Insert query
//                string insertQuery = @"
//                    INSERT INTO SubCategory
//                    (CategoryId, ServiceName, Gender, AgeGroup, Price, CreatedAt)
//                    VALUES
//                    (@CategoryId, @ServiceName, @Gender, @AgeGroup, @Price, @CreatedAt);
//                ";

//                using var cmd = new SqliteCommand(insertQuery, con);
//                cmd.Parameters.AddWithValue("@CategoryId", subCategory.CategoryId);
//                cmd.Parameters.AddWithValue("@ServiceName", subCategory.ServiceName ?? string.Empty);

//                cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);

//                int rows = await cmd.ExecuteNonQueryAsync();
//                return rows > 0;
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine("Error in AddSubCategoryAsync: " + ex.Message);
//                return false;
//            }
//        }
//    }
//}
