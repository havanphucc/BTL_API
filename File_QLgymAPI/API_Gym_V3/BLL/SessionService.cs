using DAL;
using Model;

namespace BLL
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ISchedulesRepository _scheduleRepository;

        public SessionService(ISessionRepository sessionRepository, ISchedulesRepository scheduleRepository)
        {
            _sessionRepository = sessionRepository;
            _scheduleRepository = scheduleRepository;
        }

        public async Task<IEnumerable<Sessions>> GetAllAsync()
            => await _sessionRepository.GetAllAsync();

        public async Task<Sessions?> GetByIdAsync(string sessionId)
            => await _sessionRepository.GetByIdAsync(sessionId);

        public async Task<(bool Success, string? ErrorMessage, Sessions? Created)> CreateAsync(CreateSessionsDto dto)
        {

            var schedule = await _scheduleRepository.GetByIdAsync(dto.ScheduleID);
            if (schedule == null)
                return (false, "ScheduleID không tồn tại.", null);

            if (schedule.Status_SCH == "Cancelled")
                return (false, "Lịch hẹn này đã bị huỷ, không thể tạo buổi tập.", null);


            var existingSessions = await _sessionRepository.GetByScheduleIdAsync(dto.ScheduleID);
            if (existingSessions.Any())
                return (false, "Lịch hẹn này đã có buổi tập rồi.", null);

            var session = new Sessions
            {
                SessionID = "SE" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
                ScheduleID = dto.ScheduleID,
                Notes_S = dto.Notes_S
            };

            var created = await _sessionRepository.CreateAsync(session);
            return created ? (true, null, session) : (false, "Tạo buổi tập thất bại.", null);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateAsync(string sessionId, UpdateSessionsDto dto)
        {
            var existing = await _sessionRepository.GetByIdAsync(sessionId);
            if (existing == null) return (false, "Không tìm thấy buổi tập.");

            existing.Notes_S = dto.Notes_S; // chỉ cho sửa ghi chú

            var updated = await _sessionRepository.UpdateAsync(existing);
            return updated ? (true, null) : (false, "Cập nhật buổi tập thất bại.");
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteAsync(string sessionId)
        {
            var existing = await _sessionRepository.GetByIdAsync(sessionId);
            if (existing == null) return (false, "Không tìm thấy buổi tập.");

            try
            {
                var deleted = await _sessionRepository.DeleteAsync(sessionId);
                return deleted ? (true, null) : (false, "Xoá buổi tập thất bại.");
            }
            catch (Exception ex) when (DbErrorHelper.IsForeignKeyViolation(ex))
            {
                return (false, "Không thể xoá buổi tập này vì đã có lượt check-in liên quan.");
            }
        }
    }
}