using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;

namespace DAL
{
    public class FacilitiesRepository : IFacilitiesRepository
    {
        private readonly string _connectionString;

        public FacilitiesRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chưa cấu hình DefaultConnection trong appsettings.json");
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        private const string Columns = "FacilityID, Name_F, Address_F";

        public async Task<IEnumerable<Facilites>> GetAllAsync()
        {
            const string sql = "SELECT " + Columns + " FROM Facilities";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Facilites>(sql);
        }

        public async Task<Facilites?> GetByIdAsync(string facilityId)
        {
            const string sql = "SELECT " + Columns + " FROM Facilities WHERE FacilityID = @FacilityID";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Facilites>(sql, new { FacilityID = facilityId });
        }

        public async Task<bool> CreateAsync(Facilites facility)
        {
            const string sql = @"
                INSERT INTO Facilities (FacilityID, Name_F, Address_F)
                VALUES (@FacilityID, @Name_F, @Address_F)";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, facility);
            return rows > 0;
        }

        public async Task<bool> UpdateAsync(Facilites facility)
        {
            const string sql = @"
                UPDATE Facilities
                SET Name_F = @Name_F, Address_F = @Address_F
                WHERE FacilityID = @FacilityID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, facility);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(string facilityId)
        {
            const string sql = "DELETE FROM Facilities WHERE FacilityID = @FacilityID";
            using var connection = CreateConnection();
            var rows = await connection.ExecuteAsync(sql, new { FacilityID = facilityId });
            return rows > 0;
        }
    }
}