using Entities;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL
{
    public static class SalonRateListDAL
    {
        // Ensure table exists
        private static async Task EnsureTableAsync(SqliteConnection con)
        {
            string query = @"
                CREATE TABLE IF NOT EXISTS SalonRateList (
                    SalonRateId INTEGER PRIMARY KEY AUTOINCREMENT,
                    SalonId INTEGER NOT NULL,
                    CategoryId INTEGER NOT NULL,
                    SubCategoryId INTEGER NOT NULL,
                    GenderType TEXT,
                    AgeGroup TEXT,
                    CustomPrice REAL NOT NULL,
                    IsActive INTEGER DEFAULT 1,
                    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                );";

            using var cmd = new SqliteCommand(query, con);
            await cmd.ExecuteNonQueryAsync();
        }

        // -------------------------------
        // ADD SALON RATE
        // -------------------------------
        public static async Task<bool> AddSalonRateAsync(SalonRateListModel rate)
        {
            if (rate == null) throw new ArgumentNullException(nameof(rate));

            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableAsync(con);

                string query = @"
                    INSERT INTO SalonRateList
                    (SalonId, CategoryId, SubCategoryId, GenderType, AgeGroup, CustomPrice, IsActive)
                    VALUES
                    (@SalonId, @CategoryId, @SubCategoryId, @GenderType, @AgeGroup, @CustomPrice, @IsActive);
                ";

                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@SalonId", 1);
                cmd.Parameters.AddWithValue("@CategoryId", rate.CategoryId);
                cmd.Parameters.AddWithValue("@SubCategoryId", rate.SubCategoryId);
                cmd.Parameters.AddWithValue("@GenderType", (object?)rate.GenderType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AgeGroup", (object?)rate.AgeGroup ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CustomPrice", rate.CustomPrice);
                cmd.Parameters.AddWithValue("@IsActive", rate.IsActive ? 1 : 0);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("AddSalonRateAsync: " + ex.Message);
                return false;
            }
        }

        // -------------------------------
        // GET ALL RATES
        // -------------------------------
        public static async Task<List<SalonRateListModel>> GetAllRatesAsync()
        {
            var list = new List<SalonRateListModel>();
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableAsync(con);

                string query = "SELECT * FROM SalonRateList ORDER BY SalonRateId DESC;";
                using var cmd = new SqliteCommand(query, con);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    list.Add(new SalonRateListModel
                    {
                        SalonRateId = reader.GetInt32(0),
                        SalonId = reader.GetInt32(1),
                        CategoryId = reader.GetInt32(2),
                        SubCategoryId = reader.GetInt32(3),
                        GenderType = reader.IsDBNull(4) ? null : reader.GetString(4),
                        AgeGroup = reader.IsDBNull(5) ? null : reader.GetString(5),
                        CustomPrice = reader.GetDecimal(6),
                        IsActive = reader.GetInt32(7) == 1
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetAllRatesAsync: " + ex.Message);
            }

            return list;
        }

        // -------------------------------
        // GET RATES BY SALON ID
        // -------------------------------
        public static async Task<List<SalonRateListModel>> GetSalonRatesBySalonIdAsync(int salonId)
        {
            var list = new List<SalonRateListModel>();
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableAsync(con);

                string query = "SELECT * FROM SalonRateList WHERE SalonId = @SalonId ORDER BY SalonRateId DESC;";
                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@SalonId", salonId);

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new SalonRateListModel
                    {
                        SalonRateId = reader.GetInt32(0),
                        SalonId = reader.GetInt32(1),
                        CategoryId = reader.GetInt32(2),
                        SubCategoryId = reader.GetInt32(3),
                        GenderType = reader.IsDBNull(4) ? null : reader.GetString(4),
                        AgeGroup = reader.IsDBNull(5) ? null : reader.GetString(5),
                        CustomPrice = reader.GetDecimal(6),
                        IsActive = reader.GetInt32(7) == 1
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetSalonRatesBySalonIdAsync: " + ex.Message);
            }

            return list;
        }

        // -------------------------------
        // GET RATE BY ID
        // -------------------------------
        public static async Task<SalonRateListModel?> GetSalonRateByIdAsync(int id)
        {
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableAsync(con);

                string query = "SELECT * FROM SalonRateList WHERE SalonRateId = @Id;";
                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new SalonRateListModel
                    {
                        SalonRateId = reader.GetInt32(0),
                        SalonId = reader.GetInt32(1),
                        CategoryId = reader.GetInt32(2),
                        SubCategoryId = reader.GetInt32(3),
                        GenderType = reader.IsDBNull(4) ? null : reader.GetString(4),
                        AgeGroup = reader.IsDBNull(5) ? null : reader.GetString(5),
                        CustomPrice = reader.GetDecimal(6),
                        IsActive = reader.GetInt32(7) == 1
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetSalonRateByIdAsync: " + ex.Message);
            }

            return null;
        }

        // -------------------------------
        // UPDATE RATE
        // -------------------------------
        public static async Task<bool> UpdateSalonRateAsync(SalonRateListModel rate)
        {
            if (rate == null) throw new ArgumentNullException(nameof(rate));

            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableAsync(con);

                string query = @"
                    UPDATE SalonRateList SET
                        SalonId = @SalonId,
                        CategoryId = @CategoryId,
                        SubCategoryId = @SubCategoryId,
                        GenderType = @GenderType,
                        AgeGroup = @AgeGroup,
                        CustomPrice = @CustomPrice,
                        IsActive = @IsActive
                    WHERE SalonRateId = @SalonRateId;
                ";

                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@SalonRateId", rate.SalonRateId);
                cmd.Parameters.AddWithValue("@SalonId", rate.SalonId);
                cmd.Parameters.AddWithValue("@CategoryId", rate.CategoryId);
                cmd.Parameters.AddWithValue("@SubCategoryId", rate.SubCategoryId);
                cmd.Parameters.AddWithValue("@GenderType", (object?)rate.GenderType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AgeGroup", (object?)rate.AgeGroup ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CustomPrice", rate.CustomPrice);
                cmd.Parameters.AddWithValue("@IsActive", rate.IsActive ? 1 : 0);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("UpdateSalonRateAsync: " + ex.Message);
                return false;
            }
        }

        // -------------------------------
        // DELETE RATE
        // -------------------------------
        public static async Task<bool> DeleteSalonRateAsync(int id)
        {
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableAsync(con);

                string query = "DELETE FROM SalonRateList WHERE SalonRateId = @Id;";
                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("DeleteSalonRateAsync: " + ex.Message);
                return false;
            }
        }
    }
}
