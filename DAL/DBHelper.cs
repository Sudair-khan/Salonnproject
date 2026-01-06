using Microsoft.Data.Sqlite;

public static class DBHelper
{
    private static readonly string _dbPath =
        Path.Combine(Directory.GetCurrentDirectory(), "Data", "SalonDb.db");


    private static readonly string _connectionString = $"Data Source={_dbPath}";

    // Static constructor to ensure directory exists
    static DBHelper()
    {
        string? directory = Path.GetDirectoryName(_dbPath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    public static SqliteConnection GetConnection()
    {
        var con = new SqliteConnection(_connectionString);
        return con;
    }
}