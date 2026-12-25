using Model;
using System.Security.AccessControl;

namespace DAL
{
    public interface IAuditLogRepository
    {
        Task<IEnumerable<AuditLog>> GetAllAsync();
        Task<AuditLog?> GetByIdAsync(string auditLogId);
        Task<IEnumerable<AuditLog>> GetByMemberShipIdAsync(string memberShipId);
        Task<bool> CreateAsync(AuditLog auditLog);
    }
}