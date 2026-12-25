using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;

namespace DAL
{
    public class CheckinsRepository : ICheckinsRepository
    {
        private readonly string _connectionString;

        public CheckinsRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chưa cấu hình DefaultConnection trong appsettings.json");
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        private const string Columns = "CheckID, MemberID, SessionID, CheckInTime, CheckOutTime";

        public async Task<IEnumerable<Checkins>> GetAllAsync()
        {
            const string sql = "SELECT " + Columns + " FROM Checkins";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Checkins>(sql);
        }

        public async Task<Checkins?> GetByIdAsync(string checkId)
        {
            const string sql = "SELECT " + Columns + " FROM Checkins WHERE CheckID = @CheckID";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Checkins>(sql, new { CheckID = checkId });
        }

        public async Task<Checkins?> GetActiveByMemberIdAsync(string memberId)
        {
            const string sql = "SELECT " + Columns + @" FROM Checkins
                                WHERE MemberID = @MemberID AND CheckOutTime IS NULL";
            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Checkins>(sql, new { MemberID = memberId });
        }

        public async Task<bool> CreateAsync(Checkins checkin)
        {
            const string sql = @"
                INSERT INTO Checkins (CheckID, MemberID, SessionID, CheckInTime, CheckOutTime)
                VALUES (@CheckID, @MemberID, @SessionID, @CheckInTime, @CheckOutTime)";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, checkin);
            return rows > 0;
        }

        public async Task<bool> UpdateAsync(Checkins checkin)
        {
            // Chỉ ghi giờ check-out, các cột khác không được sửa
            const string sql = "UPDATE Checkins SET CheckOutTime = @CheckOutTime WHERE CheckID = @CheckID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, checkin);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(string checkId)
        {
            const string sql = "DELETE FROM Checkins WHERE CheckID = @CheckID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, new { CheckID = checkId });
            return rows > 0;
        }
    }
}