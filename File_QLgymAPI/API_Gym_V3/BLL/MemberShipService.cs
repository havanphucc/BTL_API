using DAL;
using Model;
using System.Security.AccessControl;

namespace BLL
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IMemberShipPlanRepository _planRepository;
        private readonly IUserRepository _userRepository;

        private static readonly string[] ValidStatuses = { "Active", "Expired", "Cancelled" };

        public MemberShipService(
            IMemberShipRepository memberShipRepository,
            IMemberRepository memberRepository,
            IMemberShipPlanRepository planRepository,
            IUserRepository userRepository)
        {
            _memberShipRepository = memberShipRepository;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<MemberShip>> GetAllAsync()
            => await _memberShipRepository.GetAllAsync();

        public async Task<MemberShip?> GetByIdAsync(string memberShipId)
            => await _memberShipRepository.GetByIdAsync(memberShipId);

        public async Task<IEnumerable<MemberShip>> GetByMemberIdAsync(string memberId)
            => await _memberShipRepository.GetByMemberIdAsync(memberId);

        public async Task<(bool Success, string? ErrorMessage, MemberShip? Created)> CreateAsync(CreateMemberShipDto dto)
        {
            if (dto.EndDate <= dto.StartDate)
                return (false, "EndDate phải sau StartDate.", null);

            var member = await _memberRepository.GetByIdAsync(dto.MemberID);
            if (member == null)
                return (false, "MemberID không tồn tại.", null);

            if (member.Status_M != "Active")
                return (false, "Member đang ở trạng thái không hoạt động.", null);

            var plan = await _planRepository.GetByIdAsync(dto.PlanID);
            if (plan == null)
                return (false, "PlanID không tồn tại.", null);

            var memberShip = new MemberShip
            {
                MemberShipID = "MS" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
                MemberID = dto.MemberID,
                PlanID = dto.PlanID,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Status_MS = "Active"
            };

            var created = await _memberShipRepository.CreateAsync(memberShip);
            return created ? (true, null, memberShip) : (false, "Tạo membership thất bại.", null);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateAsync(string memberShipId, UpdateMemberShipDto dto)
        {
            var existing = await _memberShipRepository.GetByIdAsync(memberShipId);
            if (existing == null) return (false, "Không tìm thấy membership.");

            if (!ValidStatuses.Contains(dto.Status_MS))
                return (false, $"Status_MS phải là một trong: {string.Join(", ", ValidStatuses)}.");

            if (dto.EndDate <= dto.StartDate)
                return (false, "EndDate phải sau StartDate.");

            var newPlan = await _planRepository.GetByIdAsync(dto.PlanID);
            if (newPlan == null) return (false, "PlanID không tồn tại.");

            var oldPlanId = existing.PlanID;
            bool planChanged = oldPlanId != dto.PlanID;

            existing.PlanID = dto.PlanID;
            existing.StartDate = dto.StartDate;
            existing.EndDate = dto.EndDate;
            existing.Status_MS = dto.Status_MS;

            if (!planChanged)
            {
                var updated = await _memberShipRepository.UpdateAsync(existing);
                return updated ? (true, null) : (false, "Cập nhật membership thất bại.");
            }

            if (string.IsNullOrWhiteSpace(dto.UserID))
                return (false, "Cần UserID của người thực hiện để ghi nhật ký đổi gói.");

            var user = await _userRepository.GetByIdAsync(dto.UserID);
            if (user == null)
                return (false, "UserID không tồn tại.");

            var auditLog = new AuditLog
            {
                AuditlogID = "AL" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
                UserID = dto.UserID,
                MemberShipID = memberShipId,
                OldPlanID = oldPlanId,
                NewPlanID = dto.PlanID,
                Action_AL = "Change plan",
                ChangeAt = DateTime.Now
            };

            var ok = await _memberShipRepository.UpdateWithAuditLogAsync(existing, auditLog);
            return ok ? (true, null) : (false, "Cập nhật membership thất bại.");
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteAsync(string memberShipId)
        {
            var existing = await _memberShipRepository.GetByIdAsync(memberShipId);
            if (existing == null) return (false, "Không tìm thấy membership.");

            try
            {
                var deleted = await _memberShipRepository.DeleteAsync(memberShipId);
                return deleted ? (true, null) : (false, "Xoá membership thất bại.");
            }
            catch (Exception ex) when (DbErrorHelper.IsForeignKeyViolation(ex))
            {
                return (false, "Không thể xoá membership này vì đang có hoá đơn hoặc nhật ký liên quan.");
            }
        }
    }
}