using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;

namespace DAL
{
    public class SchedulesRepository : ISchedulesRepository
    {
        private readonly string _connectionString;

        public SchedulesRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chưa cấu hình DefaultConnection trong appsettings.json");
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        private const string Columns = "ScheduleID, MemberID, TrainerID, FacilityID, StartTime, EndTime, Status_SCH";

        public async Task<IEnumerable<Schedules>> GetAllAsync()
        {
            const string sql = "SELECT " + Columns + " FROM Schedules";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Schedules>(sql);
        }

        public async Task<Schedules?> GetByIdAsync(string scheduleId)
        {
            const string sql = "SELECT " + Columns + " FROM Schedules WHERE ScheduleID = @ScheduleID";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Schedules>(sql, new { ScheduleID = scheduleId });
        }

        public async Task<IEnumerable<Schedules>> GetByTrainerIdAsync(string trainerId)
        {
            const string sql = "SELECT " + Columns + " FROM Schedules WHERE TrainerID = @TrainerID";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Schedules>(sql, new { TrainerID = trainerId });
        }

        public async Task<IEnumerable<Schedules>> GetByFacilityIdAsync(string facilityId)
        {
            const string sql = "SELECT " + Columns + " FROM Schedules WHERE FacilityID = @FacilityID";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Schedules>(sql, new { FacilityID = facilityId });
        }

        public async Task<bool> CreateAsync(Schedules schedule)
        {
            const string sql = @"
                INSERT INTO Schedules (ScheduleID, MemberID, TrainerID, FacilityID, StartTime, EndTime, Status_SCH)
                VALUES (@ScheduleID, @MemberID, @TrainerID, @FacilityID, @StartTime, @EndTime, @Status_SCH)";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, schedule);
            return rows > 0;
        }

        public async Task<bool> UpdateAsync(Schedules schedule)
        {
            const string sql = @"
                UPDATE Schedules
                SET FacilityID = @FacilityID, StartTime = @StartTime,
                    EndTime = @EndTime, Status_SCH = @Status_SCH
                WHERE ScheduleID = @ScheduleID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, schedule);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(string scheduleId)
        {
            const string sql = "DELETE FROM Schedules WHERE ScheduleID = @ScheduleID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, new { ScheduleID = scheduleId });
            return rows > 0;
        }
    }
}