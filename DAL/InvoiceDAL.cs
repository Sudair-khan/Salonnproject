using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Entities;

namespace DAL
{
    public class InvoiceDAL
    {
        public async Task InsertInvoiceAsync(Invoice invoice)
        {
            using var con = DBHelper.GetConnection();
            await con.OpenAsync();

            string query = @"
                INSERT INTO Invoices
                (pk_InvoiceId, fk_EmployeeId, fk_PaymentMethodId, TotalAmount, DateAndTime)
                VALUES
                (@InvoiceId, @EmployeeId, @PaymentMethodId, @TotalAmount, @DateAndTime)";

            using var cmd = new SqliteCommand(query, con);
            cmd.Parameters.AddWithValue("@InvoiceId", invoice.InvoiceId);
            cmd.Parameters.AddWithValue("@EmployeeId", invoice.EmployeeId);
            cmd.Parameters.AddWithValue("@PaymentMethodId", invoice.PaymentMethodId);
            cmd.Parameters.AddWithValue("@TotalAmount", invoice.TotalAmount);
            cmd.Parameters.AddWithValue("@DateAndTime", invoice.DateAndTime);

            await cmd.ExecuteNonQueryAsync();
        }
    }
}
