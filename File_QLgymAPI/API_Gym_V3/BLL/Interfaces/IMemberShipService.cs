using Model;

namespace BLL
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShip>> GetAllAsync();
        Task<MemberShip?> GetByIdAsync(string memberShipId);
        Task<IEnumerable<MemberShip>> GetByMemberIdAsync(string memberId);
        Task<(bool Success, string? ErrorMessage, MemberShip? Created)> CreateAsync(CreateMemberShipDto dto);
        Task<(bool Success, string? ErrorMessage)> UpdateAsync(string memberShipId, UpdateMemberShipDto dto);
        Task<(bool Success, string? ErrorMessage)> DeleteAsync(string memberShipId);
    }
}