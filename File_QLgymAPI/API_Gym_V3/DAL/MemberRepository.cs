using Model;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MemberRepository : IMemberRepository
    {
        private readonly string _connectionString;
        public MemberRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chưa cấu hình DefaultConnection trong appsettings.json");
        }
        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        public async Task<IEnumerable<Member>> GetAllAsync()
        {
            const string sql = @"SELECT MemberID,UserID,Name_M,Phone_M,Email_M,Status_M FROM Members";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Member>(sql);
        }

        public async Task<Member?> GetByIdAsync(string memberId)
        {
            const string sql = @"SELECT MemberID,UserID,Name_M,Phone_M,Email_M,Status_M FROM Members WHERE MemberID = @MemberId";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Member>(sql, new { MemberId = memberId });
        }
        public async Task<Member?> GetByUserIdAsync(string userId)
        {
            const string sql = @"SELECT MemberID,UserID,Name_M,Phone_M,Email_M,Status_M FROM Members WHERE UserID = @UserId";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Member>(sql, new { UserId = userId });
        }
        public async Task<bool> CreateAsync(Member member)
        {
            const string sql = @"INSERT INTO Members (MemberID,UserID,Name_M,Phone_M,Email_M,Status_M)
                                  VALUES (@MemberID,@UserID,@Name_M,@Phone_M,@Email_M,@Status_M)";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, member);
            return rows > 0;
        }

        public async Task<bool> UpdateAsync(Member member)
        {
            const string sql = @"UPDATE Members SET Name_M = @Name_M, Phone_M = @Phone_M, Email_M = @Email_M, Status_M = @Status_M WHERE MemberID = @MemberID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, member);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(string memberId)
        {
            const string sql = @"DELETE FROM Members WHERE MemberID = @MemberID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, new { MemberID = memberId });
            return rows > 0;
        }
    }
}