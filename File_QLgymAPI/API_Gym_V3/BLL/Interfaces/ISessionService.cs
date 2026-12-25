using Model;

namespace BLL
{
    public interface ISessionService
    {
        Task<IEnumerable<Sessions>> GetAllAsync();
        Task<Sessions?> GetByIdAsync(string sessionId);
        Task<(bool Success, string? ErrorMessage, Sessions? Created)> CreateAsync(CreateSessionsDto dto);
        Task<(bool Success, string? ErrorMessage)> UpdateAsync(string sessionId, UpdateSessionsDto dto);
        Task<(bool Success, string? ErrorMessage)> DeleteAsync(string sessionId);
    }
}