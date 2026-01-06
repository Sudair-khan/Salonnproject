using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace DAL
{
    public class InvoiceServiceDAL
    {
        public async Task InsertInvoiceServicesAsync(string invoiceId, List<int> serviceIds)
        {
            using var con = DBHelper.GetConnection();
            await con.OpenAsync();

            foreach (var serviceId in serviceIds)
            {
                string query = @"
                    INSERT INTO InvoiceServices (fk_InvoiceId, fk_ServiceId)
                    VALUES (@InvoiceId, @ServiceId)";

                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);
                cmd.Parameters.AddWithValue("@ServiceId", serviceId);

                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}
