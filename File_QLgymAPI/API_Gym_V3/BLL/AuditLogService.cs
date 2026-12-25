using DAL;
using Model;
using System.Security.AccessControl;

namespace BLL
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IAuditLogRepository _auditLogRepository;

        public AuditLogService(IAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
        }

        public async Task<IEnumerable<AuditLog>> GetAllAsync()
            => await _auditLogRepository.GetAllAsync();

        public async Task<AuditLog?> GetByIdAsync(string auditLogId)
            => await _auditLogRepository.GetByIdAsync(auditLogId);

        public async Task<IEnumerable<AuditLog>> GetByMemberShipIdAsync(string memberShipId)
            => await _auditLogRepository.GetByMemberShipIdAsync(memberShipId);
    }
}