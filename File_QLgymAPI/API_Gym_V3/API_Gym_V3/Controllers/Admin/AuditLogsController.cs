using BLL;
using Microsoft.AspNetCore.Mvc;

namespace API_Gym_V3.Controllers
{
    // Chỉ có GET. Log được sinh tự động khi đổi gói (MemberShipService),
    // và log là lịch sử bất biến nên không có POST / PUT / DELETE.
    [ApiController]
    [Route("api/[controller]")] // => api/AuditLogs
    public class AuditLogsController : ControllerBase
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogsController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _auditLogService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var log = await _auditLogService.GetByIdAsync(id);
            return log == null ? NotFound(new { message = "Không tìm thấy nhật ký." }) : Ok(log);
        }

        // GET api/AuditLogs/membership/{memberShipId}  -> lịch sử đổi gói của 1 membership
        [HttpGet("membership/{memberShipId}")]
        public async Task<IActionResult> GetByMemberShipId(string memberShipId)
            => Ok(await _auditLogService.GetByMemberShipIdAsync(memberShipId));
    }
}