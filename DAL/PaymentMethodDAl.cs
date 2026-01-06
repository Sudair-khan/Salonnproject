using Entities;
using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL
{
    public static class PaymentMethodDAL
    {
        private static readonly object _dbLock = new object();
        private static bool _tableCreated = false;


        


        public static async Task<bool> AddPaymentMethodAsync(PaymentMethodModel method)
        {
            using var con = DBHelper.GetConnection();
            await con.OpenAsync();

            //await EnsureTableAsync(con);

            string query = @"
                INSERT INTO PaymentMethods (PaymentMethodName)
                VALUES (@PaymentMethodName );";

            lock (_dbLock)
            {
                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@PaymentMethodName", method.PaymentMethodName);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static async Task<List<PaymentMethodModel>> GetAllPaymentMethodsAsync()
        {
            var list = new List<PaymentMethodModel>();

            using var con = DBHelper.GetConnection();
            await con.OpenAsync();

            // await EnsureTableAsync(con);

            string query = "SELECT * FROM PaymentMethods;";
            using var cmd = new SqliteCommand(query, con);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new PaymentMethodModel
                {
                    Pk_PaymentMethodId= reader.GetInt32(0),
                    PaymentMethodName = reader.GetString(1)
                });
            }

            return list;
        }
    }
}
