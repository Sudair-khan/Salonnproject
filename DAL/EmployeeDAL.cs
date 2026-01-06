using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Channels;
using System.Threading.Tasks;
using Entities;
using Microsoft.Data.Sqlite;

namespace DAL
{
    public static class EmployeeDAL
    {
        private static bool _tableCreated = false;





        private static async Task EnsureTableCreatedAsync(SqliteConnection con)
        {
            if (_tableCreated) return;

            string createTableQuery = @"
                CREATE TABLE IF NOT EXISTS Employee (
                    EmployeeId INTEGER PRIMARY KEY AUTOINCREMENT,
                    SalonId INTEGER NOT NULL,
                    FirstName TEXT NOT NULL,
                    LastName TEXT,
                    Speciality TEXT,
                    PhoneNumber TEXT,
                    DateOfJoining TEXT,
                    ExperienceYears INTEGER DEFAULT 0,
                    CurrentAddress TEXT,
                    PermanentAddress TEXT,
                    CNIC TEXT,
                    IsOwner INTEGER DEFAULT 0,
                    ActiveStatus INTEGER DEFAULT 1
                );";

            using var cmd = new SqliteCommand(createTableQuery, con);
            await cmd.ExecuteNonQueryAsync();

            _tableCreated = true;
        }

        public static async Task<bool> AddEmployeeAsync(EmployeeModel employee)
        {
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableCreatedAsync(con);

                string insertQuery = @"
                    INSERT INTO Employee
                    (SalonId, FirstName, LastName, Speciality, PhoneNumber, DateOfJoining,
                     ExperienceYears, CurrentAddress, PermanentAddress, CNIC, IsOwner, ActiveStatus)
                    VALUES
                    (@SalonId, @FirstName, @LastName, @Speciality, @PhoneNumber, @DateOfJoining,
                     @ExperienceYears, @CurrentAddress, @PermanentAddress, @CNIC, @IsOwner, @ActiveStatus);
                ";

                using var cmd = new SqliteCommand(insertQuery, con);

                cmd.Parameters.AddWithValue("@SalonId", employee.SalonId);
                cmd.Parameters.AddWithValue("@FirstName", employee.FirstName);
                cmd.Parameters.AddWithValue("@LastName", (object?)employee.LastName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Speciality", (object?)employee.Speciality ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PhoneNumber", (object?)employee.PhoneNumber ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@DateOfJoining",
                    (object?)employee.DateOfJoining?.ToString("yyyy-MM-dd") ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@ExperienceYears", employee.ExperienceYears);
                cmd.Parameters.AddWithValue("@CurrentAddress", (object?)employee.CurrentAddress ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PermanentAddress", (object?)employee.PermanentAddress ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CNIC", (object?)employee.CNIC ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsOwner", employee.IsOwner ? 1 : 0);
                cmd.Parameters.AddWithValue("@ActiveStatus", employee.ActiveStatus ? 1 : 0);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("AddEmployeeAsync Error: " + ex.Message);
                return false;
            }
        }

        public static async Task<List<EmployeeModel>> GetAllEmployeesAsync()
        {
            var employees = new List<EmployeeModel>();

            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableCreatedAsync(con);

                string query = "SELECT * FROM Employee ORDER BY EmployeeId DESC;";

                using var cmd = new SqliteCommand(query, con);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    employees.Add(new EmployeeModel
                    {
                        EmployeeId = reader.GetInt32(0),
                        SalonId = reader.GetInt32(1),
                        FirstName = reader.GetString(2),
                        LastName = reader.IsDBNull(3) ? null : reader.GetString(3),
                        Speciality = reader.IsDBNull(4) ? null : reader.GetString(4),
                        PhoneNumber = reader.IsDBNull(5) ? null : reader.GetString(5),
                        DateOfJoining = reader.IsDBNull(6) ? null : DateTime.Parse(reader.GetString(6)),
                        ExperienceYears = reader.IsDBNull(7) ? 0 : reader.GetInt32(7),
                        CurrentAddress = reader.IsDBNull(8) ? null : reader.GetString(8),
                        PermanentAddress = reader.IsDBNull(9) ? null : reader.GetString(9),
                        CNIC = reader.IsDBNull(10) ? null : reader.GetString(10),
                        IsOwner = reader.GetInt32(11) == 1,
                        ActiveStatus = reader.GetInt32(12) == 1
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetAllEmployeesAsync Error: " + ex.Message);
            }

            return employees;
        }


        public static async Task<EmployeeModel?> GetEmployeeByIdAsync(int employeeId)
        {
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableCreatedAsync(con);

                string query = "SELECT * FROM Employee WHERE EmployeeId = @EmployeeId;";

                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new EmployeeModel
                    {
                        EmployeeId = reader.GetInt32(0),
                        SalonId = reader.GetInt32(1),
                        FirstName = reader.GetString(2),
                        LastName = reader.IsDBNull(3) ? null : reader.GetString(3),
                        Speciality = reader.IsDBNull(4) ? null : reader.GetString(4),
                        PhoneNumber = reader.IsDBNull(5) ? null : reader.GetString(5),
                        DateOfJoining = reader.IsDBNull(6) ? null : DateTime.Parse(reader.GetString(6)),
                        ExperienceYears = reader.IsDBNull(7) ? 0 : reader.GetInt32(7),
                        CurrentAddress = reader.IsDBNull(8) ? null : reader.GetString(8),
                        PermanentAddress = reader.IsDBNull(9) ? null : reader.GetString(9),
                        CNIC = reader.IsDBNull(10) ? null : reader.GetString(10),
                        IsOwner = reader.GetInt32(11) == 1,
                        ActiveStatus = reader.GetInt32(12) == 1
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetEmployeeByIdAsync Error: " + ex.Message);
            }

            return null;
        }

        // ---------------------------
        // UPDATE EMPLOYEE
        // ---------------------------
        public static async Task<bool> UpdateEmployeeAsync(EmployeeModel employee)
        {
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableCreatedAsync(con);

                string query = @"
                    UPDATE Employee SET
                        SalonId = @SalonId,
                        FirstName = @FirstName,
                        LastName = @LastName,
                        Speciality = @Speciality,
                        PhoneNumber = @PhoneNumber,
                        DateOfJoining = @DateOfJoining,
                        ExperienceYears = @ExperienceYears,
                        CurrentAddress = @CurrentAddress,
                        PermanentAddress = @PermanentAddress,
                        CNIC = @CNIC,
                        IsOwner = @IsOwner,
                        ActiveStatus = @ActiveStatus
                    WHERE EmployeeId = @EmployeeId;
                ";

                using var cmd = new SqliteCommand(query, con);

                cmd.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
                cmd.Parameters.AddWithValue("@SalonId", employee.SalonId);
                cmd.Parameters.AddWithValue("@FirstName", employee.FirstName);
                cmd.Parameters.AddWithValue("@LastName", (object?)employee.LastName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Speciality", (object?)employee.Speciality ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PhoneNumber", (object?)employee.PhoneNumber ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@DateOfJoining",
                    (object?)employee.DateOfJoining?.ToString("yyyy-MM-dd") ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@ExperienceYears", employee.ExperienceYears);
                cmd.Parameters.AddWithValue("@CurrentAddress", (object?)employee.CurrentAddress ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PermanentAddress", (object?)employee.PermanentAddress ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CNIC", (object?)employee.CNIC ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsOwner", employee.IsOwner ? 1 : 0);
                cmd.Parameters.AddWithValue("@ActiveStatus", employee.ActiveStatus ? 1 : 0);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("UpdateEmployeeAsync Error: " + ex.Message);
                return false;
            }
        }


        public static async Task<bool> DeleteEmployeeAsync(int employeeId)
        {
            try
            {
                using var con = DBHelper.GetConnection();
                await con.OpenAsync();
                await EnsureTableCreatedAsync(con);

                string query = "DELETE FROM Employee WHERE EmployeeId = @EmployeeId;";

                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("DeleteEmployeeAsync Error: " + ex.Message);
                return false;
            }
        }
    }
}











