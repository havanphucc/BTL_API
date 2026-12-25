using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;

namespace DAL
{
    public class MemberShipPlanRepository : IMemberShipPlanRepository
    {
        private readonly string _connectionString;

        public MemberShipPlanRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chưa cấu hình DefaultConnection trong appsettings.json");
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        private const string Columns = "PlanID, PlanName, Duration, DurationType, Plan_price";

        public async Task<IEnumerable<MemberShipPlans>> GetAllAsync()
        {
            const string sql = "SELECT " + Columns + " FROM MemberShipPlans";
            using var connection = CreateConnection();
            return await connection.QueryAsync<MemberShipPlans>(sql);
        }

        public async Task<MemberShipPlans?> GetByIdAsync(string planId)
        {
            const string sql = "SELECT " + Columns + " FROM MemberShipPlans WHERE PlanID = @PlanID";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<MemberShipPlans>(sql, new { PlanID = planId });
        }

        public async Task<MemberShipPlans?> GetByPlanNameAsync(string planName)
        {
            const string sql = "SELECT " + Columns + " FROM MemberShipPlans WHERE PlanName = @PlanName";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<MemberShipPlans>(sql, new { PlanName = planName });
        }

        public async Task<bool> CreateAsync(MemberShipPlans plan)
        {
            const string sql = @"
                INSERT INTO MemberShipPlans (PlanID, PlanName, Duration, DurationType, Plan_price)
                VALUES (@PlanID, @PlanName, @Duration, @DurationType, @Plan_price)";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, plan);
            return rows > 0;
        }

        public async Task<bool> UpdateAsync(MemberShipPlans plan)
        {
            const string sql = @"
                UPDATE MemberShipPlans
                SET PlanName = @PlanName, Duration = @Duration,
                    DurationType = @DurationType, Plan_price = @Plan_price
                WHERE PlanID = @PlanID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, plan);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(string planId)
        {
            const string sql = "DELETE FROM MemberShipPlans WHERE PlanID = @PlanID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, new { PlanID = planId });
            return rows > 0;
        }
    }
}
