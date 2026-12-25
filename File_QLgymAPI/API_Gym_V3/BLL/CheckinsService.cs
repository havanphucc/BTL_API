using DAL;
using Model;

namespace BLL
{
    public class CheckinsService : ICheckinsService
    {
        private readonly ICheckinsRepository _checkinsRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly ISchedulesRepository _scheduleRepository;

        public CheckinsService(
            ICheckinsRepository checkinsRepository,
            IMemberRepository memberRepository,
            ISessionRepository sessionRepository,
            ISchedulesRepository scheduleRepository)
        {
            _checkinsRepository = checkinsRepository;
            _memberRepository = memberRepository;
            _sessionRepository = sessionRepository;
            _scheduleRepository = scheduleRepository;
        }

        public async Task<IEnumerable<Checkins>> GetAllAsync()
            => await _checkinsRepository.GetAllAsync();

        public async Task<Checkins?> GetByIdAsync(string checkId)
            => await _checkinsRepository.GetByIdAsync(checkId);

        public async Task<(bool Success, string? ErrorMessage, Checkins? Created)> CheckInAsync(CreateCheckinsDto dto)
        {
            var member = await _memberRepository.GetByIdAsync(dto.MemberID);
            if (member == null) return (false, "MemberID không tồn tại.", null);
            if (member.Status_M != "Active") return (false, "Member đang ở trạng thái không hoạt động.", null);

            var session = await _sessionRepository.GetByIdAsync(dto.SessionID);
            if (session == null) return (false, "SessionID không tồn tại.", null);


            var schedule = await _scheduleRepository.GetByIdAsync(session.ScheduleID);
            if (schedule == null || schedule.MemberID != dto.MemberID)
                return (false, "Buổi tập này không thuộc về member đã chọn.", null);

            if (schedule.Status_SCH == "Cancelled")
                return (false, "Lịch hẹn của buổi tập này đã bị huỷ.", null);


            var active = await _checkinsRepository.GetActiveByMemberIdAsync(dto.MemberID);
            if (active != null)
                return (false, "Member đang check-in và chưa check-out.", null);

            var checkin = new Checkins
            {
                CheckID = "CI" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
                MemberID = dto.MemberID,
                SessionID = dto.SessionID,
                CheckInTime = DateTime.Now

            };

            var created = await _checkinsRepository.CreateAsync(checkin);
            return created ? (true, null, checkin) : (false, "Check-in thất bại.", null);
        }

        public async Task<(bool Success, string? ErrorMessage)> CheckOutAsync(string checkId)
        {
            var existing = await _checkinsRepository.GetByIdAsync(checkId);
            if (existing == null) return (false, "Không tìm thấy lượt check-in.");

            if (existing.CheckOutTime != null)
                return (false, "Lượt check-in này đã check-out rồi.");

            existing.CheckOutTime = DateTime.Now;

            var updated = await _checkinsRepository.UpdateAsync(existing);
            return updated ? (true, null) : (false, "Check-out thất bại.");
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteAsync(string checkId)
        {
            var existing = await _checkinsRepository.GetByIdAsync(checkId);
            if (existing == null) return (false, "Không tìm thấy lượt check-in.");

            var deleted = await _checkinsRepository.DeleteAsync(checkId);
            return deleted ? (true, null) : (false, "Xoá lượt check-in thất bại.");
        }
    }
}