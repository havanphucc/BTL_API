using Model;

namespace BLL
{
    public interface IMemberShipPlanService
    {
        Task<IEnumerable<MemberShipPlans>> GetAllAsync();
        Task<MemberShipPlans?> GetByIdAsync(string planId);
        Task<(bool Success, string? ErrorMessage, MemberShipPlans? Created)> CreateAsync(CreateMemberShipPlansDto dto);
        Task<(bool Success, string? ErrorMessage)> UpdateAsync(string planId, UpdateMemberShipPlansDto dto);
        Task<(bool Success, string? ErrorMessage)> DeleteAsync(string planId);
    }
}