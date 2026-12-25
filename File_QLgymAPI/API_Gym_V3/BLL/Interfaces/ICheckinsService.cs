using Model;

namespace BLL
{
    public interface ICheckinsService
    {
        Task<IEnumerable<Checkins>> GetAllAsync();
        Task<Checkins?> GetByIdAsync(string checkId);
        Task<(bool Success, string? ErrorMessage, Checkins? Created)> CheckInAsync(CreateCheckinsDto dto);
        Task<(bool Success, string? ErrorMessage)> CheckOutAsync(string checkId);
        Task<(bool Success, string? ErrorMessage)> DeleteAsync(string checkId);
    }
}