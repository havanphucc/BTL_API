using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;
using System.Security.AccessControl;

namespace DAL
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly string _connectionString;

        public AuditLogRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chưa cấu hình DefaultConnection trong appsettings.json");
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        private const string Columns =
            "AuditlogID, UserID, MemberShipID, OldPlanID, NewPlanID, Action_AL, ChangeAt";

        public async Task<IEnumerable<AuditLog>> GetAllAsync()
        {
            const string sql = "SELECT " + Columns + " FROM Auditlogs ORDER BY ChangeAt DESC";
            using var connection = CreateConnection();
            return await connection.QueryAsync<AuditLog>(sql);
        }

        public async Task<AuditLog?> GetByIdAsync(string auditLogId)
        {
            const string sql = "SELECT " + Columns + " FROM Auditlogs WHERE AuditlogID = @AuditlogID";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<AuditLog>(sql, new { AuditlogID = auditLogId });
        }

        public async Task<IEnumerable<AuditLog>> GetByMemberShipIdAsync(string memberShipId)
        {
            const string sql = "SELECT " + Columns +
                               " FROM Auditlogs WHERE MemberShipID = @MemberShipID ORDER BY ChangeAt DESC";
            using var connection = CreateConnection();
            return await connection.QueryAsync<AuditLog>(sql, new { MemberShipID = memberShipId });
        }

        public async Task<bool> CreateAsync(AuditLog auditLog)
        {
            const string sql = @"
                INSERT INTO Auditlogs (AuditlogID, UserID, MemberShipID, OldPlanID, NewPlanID, Action_AL, ChangeAt)
                VALUES (@AuditLogID, @UserID, @MemberShipID, @OldPlanID, @NewPlanID, @Action_AL, @ChangeAt)";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, auditLog);
            return rows > 0;
        }
    }
}