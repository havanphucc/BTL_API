
using DAL;
using Model;

namespace BLL
{
    public class SchedulesService : ISchedulesService
    {
        private readonly ISchedulesRepository _scheduleRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly IFacilitiesRepository _facilitiesRepository;

        private static readonly string[] ValidStatuses = { "Scheduled", "Completed", "Cancelled" };

        private const bool FacilityIsExclusive = false;

        public SchedulesService(
            ISchedulesRepository scheduleRepository,
            IMemberRepository memberRepository,
            ITrainerRepository trainerRepository,
            IFacilitiesRepository facilitiesRepository)
        {
            _scheduleRepository = scheduleRepository;
            _memberRepository = memberRepository;
            _trainerRepository = trainerRepository;
            _facilitiesRepository = facilitiesRepository;
        }

        public async Task<IEnumerable<Schedules>> GetAllAsync()
            => await _scheduleRepository.GetAllAsync();

        public async Task<Schedules?> GetByIdAsync(string scheduleId)
            => await _scheduleRepository.GetByIdAsync(scheduleId);

        private static bool Overlaps(DateTime s1, DateTime e1, DateTime s2, DateTime e2)
            => s1 < e2 && e1 > s2;


        private async Task<string?> CheckConflictAsync(
            string trainerId, string facilityId, DateTime start, DateTime end, string? excludeScheduleId)
        {
            var trainerSchedules = await _scheduleRepository.GetByTrainerIdAsync(trainerId);
            bool trainerBusy = trainerSchedules.Any(s =>
                s.ScheduleID != excludeScheduleId &&
                s.Status_SCH != "Cancelled" &&
                Overlaps(start, end, s.StartTime, s.EndTime));
            if (trainerBusy)
                return "Trainer đã có lịch trùng khung giờ này.";

            if (FacilityIsExclusive)
            {
                var facilitySchedules = await _scheduleRepository.GetByFacilityIdAsync(facilityId);
                bool facilityBusy = facilitySchedules.Any(s =>
                    s.ScheduleID != excludeScheduleId &&
                    s.Status_SCH != "Cancelled" &&
                    Overlaps(start, end, s.StartTime, s.EndTime));
                if (facilityBusy)
                    return "Cơ sở/phòng đã có lịch trùng khung giờ này.";
            }

            return null;
        }

        public async Task<(bool Success, string? ErrorMessage, Schedules? Created)> CreateAsync(CreateSchedulesDto dto)
        {
            if (dto.EndTime <= dto.StartTime)
                return (false, "EndTime phải sau StartTime.", null);

            // Check 3 khoá ngoại
            var member = await _memberRepository.GetByIdAsync(dto.MemberID);
            if (member == null) return (false, "MemberID không tồn tại.", null);
            if (member.Status_M != "Active") return (false, "Member đang ở trạng thái không hoạt động.", null);

            if (await _trainerRepository.GetByIdAsync(dto.TrainerID) == null)
                return (false, "TrainerID không tồn tại.", null);

            if (await _facilitiesRepository.GetByIdAsync(dto.FacilityID) == null)
                return (false, "FacilityID không tồn tại.", null);

            // Check trùng lịch
            var conflict = await CheckConflictAsync(dto.TrainerID, dto.FacilityID, dto.StartTime, dto.EndTime, null);
            if (conflict != null) return (false, conflict, null);

            var schedule = new Schedules
            {
                ScheduleID = "SC" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
                MemberID = dto.MemberID,
                TrainerID = dto.TrainerID,
                FacilityID = dto.FacilityID,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Status_SCH = "Scheduled"
            };

            var created = await _scheduleRepository.CreateAsync(schedule);
            return created ? (true, null, schedule) : (false, "Tạo lịch hẹn thất bại.", null);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateAsync(string scheduleId, UpdateSchedulesDto dto)
        {
            var existing = await _scheduleRepository.GetByIdAsync(scheduleId);
            if (existing == null) return (false, "Không tìm thấy lịch hẹn.");

            if (!ValidStatuses.Contains(dto.Status_SCH))
                return (false, $"Status_SCH phải là một trong: {string.Join(", ", ValidStatuses)}.");

            if (dto.EndTime <= dto.StartTime)
                return (false, "EndTime phải sau StartTime.");

            if (await _facilitiesRepository.GetByIdAsync(dto.FacilityID) == null)
                return (false, "FacilityID không tồn tại.");


            if (dto.Status_SCH != "Cancelled")
            {
                var conflict = await CheckConflictAsync(
                    existing.TrainerID, dto.FacilityID, dto.StartTime, dto.EndTime, scheduleId);
                if (conflict != null) return (false, conflict);
            }

            existing.FacilityID = dto.FacilityID;
            existing.StartTime = dto.StartTime;
            existing.EndTime = dto.EndTime;
            existing.Status_SCH = dto.Status_SCH;

            var updated = await _scheduleRepository.UpdateAsync(existing);
            return updated ? (true, null) : (false, "Cập nhật lịch hẹn thất bại.");
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteAsync(string scheduleId)
        {
            var existing = await _scheduleRepository.GetByIdAsync(scheduleId);
            if (existing == null) return (false, "Không tìm thấy lịch hẹn.");

            try
            {
                var deleted = await _scheduleRepository.DeleteAsync(scheduleId);
                return deleted ? (true, null) : (false, "Xoá lịch hẹn thất bại.");
            }
            catch (Exception ex) when (DbErrorHelper.IsForeignKeyViolation(ex))
            {
                return (false, "Không thể xoá lịch hẹn này vì đã có buổi tập (Session) liên quan.");
            }
        }
    }
}