using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;
using System.Security.AccessControl;

namespace DAL
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly string _connectionString;

        public MemberShipRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chưa cấu hình DefaultConnection trong appsettings.json");
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        private const string Columns = "MemberShipID, MemberID, PlanID, StartDate, EndDate, Status_MS";

        public async Task<IEnumerable<MemberShip>> GetAllAsync()
        {
            const string sql = "SELECT " + Columns + " FROM MemberShips";
            using var connection = CreateConnection();
            return await connection.QueryAsync<MemberShip>(sql);
        }

        public async Task<MemberShip?> GetByIdAsync(string memberShipId)
        {
            const string sql = "SELECT " + Columns + " FROM MemberShips WHERE MemberShipID = @MemberShipID";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<MemberShip>(sql, new { MemberShipID = memberShipId });
        }

        public async Task<IEnumerable<MemberShip>> GetByMemberIdAsync(string memberId)
        {
            const string sql = "SELECT " + Columns + " FROM MemberShips WHERE MemberID = @MemberID";
            using var connection = CreateConnection();
            return await connection.QueryAsync<MemberShip>(sql, new { MemberID = memberId });
        }

        public async Task<bool> CreateAsync(MemberShip memberShip)
        {
            const string sql = @"
                INSERT INTO MemberShips (MemberShipID, MemberID, PlanID, StartDate, EndDate, Status_MS)
                VALUES (@MemberShipID, @MemberID, @PlanID, @StartDate, @EndDate, @Status_MS)";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, memberShip);
            return rows > 0;
        }

        public async Task<bool> UpdateAsync(MemberShip memberShip)
        {
            const string sql = @"
                UPDATE MemberShips
                SET PlanID = @PlanID, StartDate = @StartDate,
                    EndDate = @EndDate, Status_MS = @Status_MS
                WHERE MemberShipID = @MemberShipID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, memberShip);
            return rows > 0;
        }

        public async Task<bool> UpdateWithAuditLogAsync(MemberShip memberShip, AuditLog auditLog)
        {
            const string updateSql = @"
                UPDATE MemberShips
                SET PlanID = @PlanID, StartDate = @StartDate,
                    EndDate = @EndDate, Status_MS = @Status_MS
                WHERE MemberShipID = @MemberShipID";

            const string insertLogSql = @"
                INSERT INTO Auditlogs (AuditlogID, UserID, MemberShipID, OldPlanID, NewPlanID, Action_AL, ChangeAt)
                VALUES (@AuditLogID, @UserID, @MemberShipID, @OldPlanID, @NewPlanID, @Action_AL, @ChangeAt)";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            using var transaction = await connection.BeginTransactionAsync();
            try
            {
                var rows = await connection.ExecuteAsync(updateSql, memberShip, transaction);
                if (rows == 0)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                await connection.ExecuteAsync(insertLogSql, auditLog, transaction);
                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteAsync(string memberShipId)
        {
            const string sql = "DELETE FROM MemberShips WHERE MemberShipID = @MemberShipID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, new { MemberShipID = memberShipId });
            return rows > 0;
        }
    }
}