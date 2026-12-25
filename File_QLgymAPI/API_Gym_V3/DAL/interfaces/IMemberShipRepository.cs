using Model;
using System.Security.AccessControl;

namespace DAL
{
    public interface IMemberShipRepository
    {
        Task<IEnumerable<MemberShip>> GetAllAsync();
        Task<MemberShip?> GetByIdAsync(string memberShipId);
        Task<IEnumerable<MemberShip>> GetByMemberIdAsync(string memberId);
        Task<bool> CreateAsync(MemberShip memberShip);
        Task<bool> UpdateAsync(MemberShip memberShip);
        Task<bool> UpdateWithAuditLogAsync(MemberShip memberShip, AuditLog auditLog);
        Task<bool> DeleteAsync(string memberShipId);
    }
}