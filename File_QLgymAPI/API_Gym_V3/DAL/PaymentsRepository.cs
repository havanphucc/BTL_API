using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;

namespace DAL
{
    public class PaymentsRepository : IPaymentsRepository
    {
        private readonly string _connectionString;

        public PaymentsRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chưa cấu hình DefaultConnection trong appsettings.json");
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);


        private const string Columns =
            "PaymentID, InvoiceID, Payment_Date AS PaymentDate, Amount, Payment_Methods AS PaymentMethod";

        public async Task<IEnumerable<Payment>> GetAllAsync()
        {
            const string sql = "SELECT " + Columns + " FROM Payments";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Payment>(sql);
        }

        public async Task<Payment?> GetByIdAsync(string paymentId)
        {
            const string sql = "SELECT " + Columns + " FROM Payments WHERE PaymentID = @PaymentID";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Payment>(sql, new { PaymentID = paymentId });
        }

        public async Task<IEnumerable<Payment>> GetByInvoiceIdAsync(string invoiceId)
        {
            const string sql = "SELECT " + Columns + " FROM Payments WHERE InvoiceID = @InvoiceID";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Payment>(sql, new { InvoiceID = invoiceId });
        }

        public async Task<bool> CreateAsync(Payment payment)
        {
            const string sql = @"
                INSERT INTO Payments (PaymentID, InvoiceID, Payment_Date, Amount, Payment_Methods)
                VALUES (@PaymentID, @InvoiceID, @PaymentDate, @Amount, @PaymentMethod)";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, payment);
            return rows > 0;
        }

        public async Task<bool> CreateAndSetInvoiceStatusAsync(Payment payment, string? newInvoiceStatus)
        {
            const string insertSql = @"
                INSERT INTO Payments (PaymentID, InvoiceID, Payment_Date, Amount, Payment_Methods)
                VALUES (@PaymentID, @InvoiceID, @PaymentDate, @Amount, @PaymentMethod)";
            const string updateInvoiceSql = "UPDATE Invoices SET Status_INV = @Status WHERE InvoiceID = @InvoiceID";

            using var connection = CreateConnection();
            await connection.OpenAsync();
            using var transaction = await connection.BeginTransactionAsync();
            try
            {
                await connection.ExecuteAsync(insertSql, payment, transaction);

                if (newInvoiceStatus != null)
                {
                    await connection.ExecuteAsync(updateInvoiceSql,
                        new { Status = newInvoiceStatus, payment.InvoiceID }, transaction);
                }

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteAndSetInvoiceStatusAsync(string paymentId, string invoiceId, string? newInvoiceStatus)
        {
            const string deleteSql = "DELETE FROM Payments WHERE PaymentID = @PaymentID";
            const string updateInvoiceSql = "UPDATE Invoices SET Status_INV = @Status WHERE InvoiceID = @InvoiceID";

            using var connection = CreateConnection();
            await connection.OpenAsync();
            using var transaction = await connection.BeginTransactionAsync();
            try
            {
                var rows = await connection.ExecuteAsync(deleteSql, new { PaymentID = paymentId }, transaction);
                if (rows == 0)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                if (newInvoiceStatus != null)
                {
                    await connection.ExecuteAsync(updateInvoiceSql,
                        new { Status = newInvoiceStatus, InvoiceID = invoiceId }, transaction);
                }

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteAsync(string paymentId)
        {
            const string sql = "DELETE FROM Payments WHERE PaymentID = @PaymentID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, new { PaymentID = paymentId });
            return rows > 0;
        }
    }
}