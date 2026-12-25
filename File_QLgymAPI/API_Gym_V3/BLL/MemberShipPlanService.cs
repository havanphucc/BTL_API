using DAL;
using Model;

namespace BLL
{
    public class MemberShipPlanService : IMemberShipPlanService
    {
        private readonly IMemberShipPlanRepository _planRepository;
        
        private static readonly string[] ValidDurationTypes = { "Ngày", "Tháng", "Năm" };

        public MemberShipPlanService(IMemberShipPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public async Task<IEnumerable<MemberShipPlans>> GetAllAsync()
            => await _planRepository.GetAllAsync();

        public async Task<MemberShipPlans?> GetByIdAsync(string planId)
            => await _planRepository.GetByIdAsync(planId);

        private static string? Validate(string planName, int duration, string durationType, decimal price)
        {
            if (string.IsNullOrWhiteSpace(planName))
                return "Tên gói không được để trống.";
            if (duration <= 0)
                return "Duration phải lớn hơn 0.";
            if (!ValidDurationTypes.Contains(durationType))
                return $"DurationType phải là một trong: {string.Join(", ", ValidDurationTypes)}.";
            if (price < 0)
                return "Giá gói không được âm.";
            return null;
        }

        public async Task<(bool Success, string? ErrorMessage, MemberShipPlans? Created)> CreateAsync(CreateMemberShipPlansDto dto)
        {
            var error = Validate(dto.PlanName, dto.Duration, dto.DurationType, dto.Plan_price);
            if (error != null) return (false, error, null);

            // PlanName có UNIQUE trong SQL -> check trùng trước
            if (await _planRepository.GetByPlanNameAsync(dto.PlanName) != null)
                return (false, "Tên gói đã tồn tại.", null);

            var plan = new MemberShipPlans
            {
                PlanID = "PL" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
                PlanName = dto.PlanName,
                Duration = dto.Duration,
                DurationType = dto.DurationType,
                Plan_price = dto.Plan_price
            };

            var created = await _planRepository.CreateAsync(plan);
            return created ? (true, null, plan) : (false, "Tạo gói thất bại.", null);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateAsync(string planId, UpdateMemberShipPlansDto dto)
        {
            var existing = await _planRepository.GetByIdAsync(planId);
            if (existing == null) return (false, "Không tìm thấy gói.");

            var error = Validate(dto.PlanName, dto.Duration, dto.DurationType, dto.Plan_price);
            if (error != null) return (false, error);

            var sameName = await _planRepository.GetByPlanNameAsync(dto.PlanName);
            if (sameName != null && sameName.PlanID != planId)
                return (false, "Tên gói đã tồn tại.");

            existing.PlanName = dto.PlanName;
            existing.Duration = dto.Duration;
            existing.DurationType = dto.DurationType;
            existing.Plan_price = dto.Plan_price;

            var updated = await _planRepository.UpdateAsync(existing);
            return updated ? (true, null) : (false, "Cập nhật gói thất bại.");
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteAsync(string planId)
        {
            var existing = await _planRepository.GetByIdAsync(planId);
            if (existing == null) return (false, "Không tìm thấy gói.");

            try
            {
                var deleted = await _planRepository.DeleteAsync(planId);
                return deleted ? (true, null) : (false, "Xoá gói thất bại.");
            }
            catch (Exception ex) when (DbErrorHelper.IsForeignKeyViolation(ex))
            {
                return (false, "Không thể xoá gói này vì đang có membership hoặc nhật ký sử dụng.");
            }
        }
    }
}