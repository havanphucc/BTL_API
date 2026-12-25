using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;

namespace DAL
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly string _connectionString;

        public TrainerRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chưa cấu hình DefaultConnection trong appsettings.json");
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        private const string Columns = "TrainerID, UserID, Name_T, Gender_T, Phone_T, Email_T, Expertise AS Expertise_T";

        public async Task<IEnumerable<Trainer>> GetAllAsync()
        {
            const string sql = "SELECT " + Columns + " FROM Trainers";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Trainer>(sql);
        }

        public async Task<Trainer?> GetByIdAsync(string trainerId)
        {
            const string sql = "SELECT " + Columns + " FROM Trainers WHERE TrainerID = @TrainerID";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Trainer>(sql, new { TrainerID = trainerId });
        }

        public async Task<Trainer?> GetByUserIdAsync(string userId)
        {
            const string sql = "SELECT " + Columns + " FROM Trainers WHERE UserID = @UserID";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Trainer>(sql, new { UserID = userId });
        }

        public async Task<bool> CreateAsync(Trainer trainer)
        {
            const string sql = @"
                INSERT INTO Trainers (TrainerID, UserID, Name_T, Gender_T, Phone_T, Email_T, Expertise)
                VALUES (@TrainerID, @UserID, @Name_T, @Gender_T, @Phone_T, @Email_T, @Expertise_T)";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, trainer);
            return rows > 0;
        }

        public async Task<bool> UpdateAsync(Trainer trainer)
        {
            const string sql = @"
                UPDATE Trainers
                SET Name_T = @Name_T, Gender_T = @Gender_T, Phone_T = @Phone_T,
                    Email_T = @Email_T, Expertise = @Expertise_T
                WHERE TrainerID = @TrainerID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, trainer);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(string trainerId)
        {
            const string sql = "DELETE FROM Trainers WHERE TrainerID = @TrainerID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, new { TrainerID = trainerId });
            return rows > 0;
        }
    }
}