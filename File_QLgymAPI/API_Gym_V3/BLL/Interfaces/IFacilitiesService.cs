using Model;

namespace BLL
{
    public interface IFacilitiesService
    {
        Task<IEnumerable<Facilites>> GetAllAsync();
        Task<Facilites?> GetByIdAsync(string facilityId);
        Task<(bool Success, string? ErrorMessage, Facilites? Created)> CreateAsync(CreateFacilitesDto dto);
        Task<(bool Success, string? ErrorMessage)> UpdateAsync(string facilityId, UpdateFacilitesDto dto);
        Task<(bool Success, string? ErrorMessage)> DeleteAsync(string facilityId);
    }
}