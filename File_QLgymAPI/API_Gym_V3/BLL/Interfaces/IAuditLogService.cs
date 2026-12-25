using Model;
using System.Security.AccessControl;

namespace BLL
{
    // Chỉ ĐỌC. Việc ghi log được MemberShipService làm nội bộ khi đổi gói,
    // nên không có Create/Update/Delete public ở đây.
    public interface IAuditLogService
    {
        Task<IEnumerable<AuditLog>> GetAllAsync();
        Task<AuditLog?> GetByIdAsync(string auditLogId);
        Task<IEnumerable<AuditLog>> GetByMemberShipIdAsync(string memberShipId);
    }
}