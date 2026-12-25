using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;

namespace DAL
{
    public class SessionRepository : ISessionRepository
    {
        private readonly string _connectionString;

        public SessionRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chưa cấu hình DefaultConnection trong appsettings.json");
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        private const string Columns = "SessionID, ScheduleID, Notes_S";

        public async Task<IEnumerable<Sessions>> GetAllAsync()
        {
            const string sql = "SELECT " + Columns + " FROM Sessions_S";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Sessions>(sql);
        }

        public async Task<Sessions?> GetByIdAsync(string sessionId)
        {
            const string sql = "SELECT " + Columns + " FROM Sessions_S WHERE SessionID = @SessionID";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Sessions>(sql, new { SessionID = sessionId });
        }

        public async Task<IEnumerable<Sessions>> GetByScheduleIdAsync(string scheduleId)
        {
            const string sql = "SELECT " + Columns + " FROM Sessions_S WHERE ScheduleID = @ScheduleID";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Sessions>(sql, new { ScheduleID = scheduleId });
        }

        public async Task<bool> CreateAsync(Sessions session)
        {
            const string sql = @"
                INSERT INTO Sessions_S (SessionID, ScheduleID, Notes_S)
                VALUES (@SessionID, @ScheduleID, @Notes_S)";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, session);
            return rows > 0;
        }

        public async Task<bool> UpdateAsync(Sessions session)
        {
            const string sql = "UPDATE Sessions_S SET Notes_S = @Notes_S WHERE SessionID = @SessionID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, session);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(string sessionId)
        {
            const string sql = "DELETE FROM Sessions_S WHERE SessionID = @SessionID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, new { SessionID = sessionId });
            return rows > 0;
        }
    }
}