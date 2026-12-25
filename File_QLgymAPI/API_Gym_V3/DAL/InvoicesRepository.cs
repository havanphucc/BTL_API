using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;

namespace DAL
{
    public class InvoicesRepository : IInvoicesRepository
    {
        private readonly string _connectionString;

        public InvoicesRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chưa cấu hình DefaultConnection trong appsettings.json");
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        private const string Columns =
            "InvoiceID, MemberID, MemberShipID, OriginalAmount, DiscountAmount, TotalAmount, Status_INV, CreatedDate";

        public async Task<IEnumerable<Invoice>> GetAllAsync()
        {
            const string sql = "SELECT " + Columns + " FROM Invoices";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Invoice>(sql);
        }

        public async Task<Invoice?> GetByIdAsync(string invoiceId)
        {
            const string sql = "SELECT " + Columns + " FROM Invoices WHERE InvoiceID = @InvoiceID";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Invoice>(sql, new { InvoiceID = invoiceId });
        }

        public async Task<IEnumerable<Invoice>> GetByMemberIdAsync(string memberId)
        {
            const string sql = "SELECT " + Columns + " FROM Invoices WHERE MemberID = @MemberID";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Invoice>(sql, new { MemberID = memberId });
        }

        public async Task<bool> CreateAsync(Invoice invoice)
        {
            const string sql = @"
                INSERT INTO Invoices (InvoiceID, MemberID, MemberShipID, OriginalAmount,
                                      DiscountAmount, TotalAmount, Status_INV, CreatedDate)
                VALUES (@InvoiceID, @MemberID, @MemberShipID, @OriginalAmount,
                        @DiscountAmount, @TotalAmount, @Status_INV, @CreatedDate)";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, invoice);
            return rows > 0;
        }

        public async Task<bool> UpdateStatusAsync(string invoiceId, string status)
        {
            const string sql = "UPDATE Invoices SET Status_INV = @Status WHERE InvoiceID = @InvoiceID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, new { Status = status, InvoiceID = invoiceId });
            return rows > 0;
        }
    }
}