using Entities;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL
{
    public static class SalonDAL
    {
        private static bool _tableCreated = false;

        // ---------------------------
        // GET CONNECTION
        // ---------------------------
        private static SqliteConnection GetConnection()
        {
            return new SqliteConnection("Data Source=SalonDB.db");
        }

        // ---------------------------
        // CREATE TABLE IF NOT EXISTS
        // ---------------------------
        private static async Task EnsureTableCreatedAsync(SqliteConnection con)
        {
            if (_tableCreated) return;

            string createTableQuery = @"
                CREATE TABLE IF NOT EXISTS Salon (
                    SalonId INTEGER PRIMARY KEY AUTOINCREMENT,
                    SalonName TEXT NOT NULL,
                    SalonType TEXT,
                    City TEXT,
                    Area TEXT,
                    Location TEXT,
                    PhoneNumber TEXT,
                    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                );";

            using var cmd = new SqliteCommand(createTableQuery, con);
            await cmd.ExecuteNonQueryAsync();

            _tableCreated = true;
        }

        // ---------------------------
        // CREATE (Add Salon)
        // ---------------------------
        public static async Task<bool> AddSalonAsync(SalonModel salon)
        {
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableCreatedAsync(con);

                string query = @"
                    INSERT INTO Salon 
                    (SalonName, SalonType, City, Area, Location, PhoneNumber, CreatedAt)
                    VALUES (@SalonName, @SalonType, @City, @Area, @Location, @PhoneNumber, @CreatedAt);
                ";

                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@SalonName", salon.SalonName);
                cmd.Parameters.AddWithValue("@SalonType", salon.SalonType ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@City", salon.City ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Area", salon.Area ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Location", salon.Location ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PhoneNumber", salon.PhoneNumber ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("AddSalonAsync Error: " + ex.Message);
                return false;
            }
        }

        // ---------------------------
        // READ ALL
        // ---------------------------
        public static async Task<List<SalonModel>> GetAllSalonsAsync()
        {
            var salons = new List<SalonModel>();

            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableCreatedAsync(con);

                string query = "SELECT * FROM Salon ORDER BY SalonId DESC;";

                using var cmd = new SqliteCommand(query, con);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    salons.Add(new SalonModel
                    {
                        SalonId = reader.GetInt32(0),
                        SalonName = reader.GetString(1),
                        SalonType = reader.IsDBNull(2) ? null : reader.GetString(2),
                        City = reader.IsDBNull(3) ? null : reader.GetString(3),
                        Area = reader.IsDBNull(4) ? null : reader.GetString(4),
                        Location = reader.IsDBNull(5) ? null : reader.GetString(5),
                        PhoneNumber = reader.IsDBNull(6) ? null : reader.GetString(6),
                        CreatedAt = reader.IsDBNull(7) ? DateTime.Now : reader.GetDateTime(7)
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetAllSalonsAsync Error: " + ex.Message);
            }

            return salons;
        }

        // ---------------------------
        // READ BY ID
        // ---------------------------
        public static async Task<SalonModel?> GetSalonByIdAsync(int salonId)
        {
            try
            {
                using var con = GetConnection();
                await con.OpenAsync();
                await EnsureTableCreatedAsync(con);

                string query = "SELECT * FROM Salon WHERE SalonId = @SalonId;";

                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@SalonId", salonId);

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new SalonModel
                    {
                        SalonId = reader.GetInt32(0),
                        SalonName = reader.GetString(1),
                        SalonType = reader.IsDBNull(2) ? null : reader.GetString(2),
                        City = reader.IsDBNull(3) ? null : reader.GetString(3),
                        Area = reader.IsDBNull(4) ? null : reader.GetString(4),
                        Location = reader.IsDBNull(5) ? null : reader.GetString(5),
                        PhoneNumber = reader.IsDBNull(6) ? null : reader.GetString(6),
                        CreatedAt = reader.IsDBNull(7) ? DateTime.Now : reader.GetDateTime(7)
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetSalonByIdAsync Error: " + ex.Message);
            }

            return null;
        }

        // ---------------------------
        // UPDATE
        // ---------------------------
        public static async Task<bool> UpdateSalonAsync(SalonModel salon)
        {
            try
            {
                using var con = GetConnection();
                await con.OpenAsync();
                await EnsureTableCreatedAsync(con);

                string query = @"
                    UPDATE Salon SET
                        SalonName = @SalonName,
                        SalonType = @SalonType,
                        City = @City,
                        Area = @Area,
                        Location = @Location,
                        PhoneNumber = @PhoneNumber
                    WHERE SalonId = @SalonId;
                ";

                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@SalonId", salon.SalonId);
                cmd.Parameters.AddWithValue("@SalonName", salon.SalonName);
                cmd.Parameters.AddWithValue("@SalonType", salon.SalonType ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@City", salon.City ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Area", salon.Area ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Location", salon.Location ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PhoneNumber", salon.PhoneNumber ?? (object)DBNull.Value);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("UpdateSalonAsync Error: " + ex.Message);
                return false;
            }
        }

        // ---------------------------
        // DELETE
        // ---------------------------
        public static async Task<bool> DeleteSalonAsync(int salonId)
        {
            try
            {
                using var con = GetConnection();
                await con.OpenAsync();
                await EnsureTableCreatedAsync(con);

                string query = "DELETE FROM Salon WHERE SalonId = @SalonId;";

                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@SalonId", salonId);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("DeleteSalonAsync Error: " + ex.Message);
                return false;
            }
        }
    }
}
