using Microsoft.Data.SqlClient;
using Model;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace DAL
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chưa cấu hình DefaultConnection trong appsettings.json");
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            const string sql = "SELECT UserID, Username, PasswordHash, RoleUser FROM Users";
            using var connection = CreateConnection();
            return await connection.QueryAsync<User>(sql);
        }

        public async Task<User?> GetByIdAsync(string userId)
        {
            const string sql = "SELECT UserID, Username, PasswordHash, RoleUser FROM Users WHERE UserID = @UserId";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<User>(sql, new { UserId = userId });
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            const string sql = "SELECT UserID, Username, PasswordHash, RoleUser FROM Users WHERE Username = @Username";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<User>(sql, new { Username = username });
        }

        public async Task<bool> CreateAsync(User user)
        {
            const string sql = @"
                INSERT INTO Users (UserID, Username, PasswordHash, RoleUser)
                VALUES (@UserID, @Username, @PasswordHash, @RoleUser)";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, user);
            return rows > 0;
        }

        public async Task<bool> UpdateAsync(User user)
        {
            const string sql = @"
                UPDATE Users SET Username = @Username, RoleUser = @RoleUser
                WHERE UserID = @UserID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, user);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(string userId)
        {
            const string sql = "DELETE FROM Users WHERE UserID = @UserId";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, new { UserId = userId });
            return rows > 0;
        }
    }
}

