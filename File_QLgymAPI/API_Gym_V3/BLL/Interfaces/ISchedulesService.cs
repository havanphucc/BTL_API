using Model;

namespace BLL
{
    public interface ISchedulesService
    {
        Task<IEnumerable<Schedules>> GetAllAsync();
        Task<Schedules?> GetByIdAsync(string scheduleId);
        Task<(bool Success, string? ErrorMessage, Schedules? Created)> CreateAsync(CreateSchedulesDto dto);
        Task<(bool Success, string? ErrorMessage)> UpdateAsync(string scheduleId, UpdateSchedulesDto dto);
        Task<(bool Success, string? ErrorMessage)> DeleteAsync(string scheduleId);
    }
}