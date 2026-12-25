using Model;

namespace BLL
{
    public interface ITrainerService
    {
        Task<IEnumerable<Trainer>> GetAllAsync();
        Task<Trainer?> GetByIdAsync(string trainerId);
        Task<(bool Success, string? ErrorMessage, Trainer? Created)> CreateAsync(CreateTrainerDto dto);
        Task<(bool Success, string? ErrorMessage)> UpdateAsync(string trainerId, UpdateTrainerDto dto);
        Task<(bool Success, string? ErrorMessage)> DeleteAsync(string trainerId);
    }
}