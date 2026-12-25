using DAL;
using Model;

namespace BLL
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IUserRepository _userRepository;

        public TrainerService(ITrainerRepository trainerRepository, IUserRepository userRepository)
        {
            _trainerRepository = trainerRepository;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync()
            => await _trainerRepository.GetAllAsync();

        public async Task<Trainer?> GetByIdAsync(string trainerId)
            => await _trainerRepository.GetByIdAsync(trainerId);

        private static string? Validate(string name, string gender, string phone, string email, string expertise)
        {
            if (string.IsNullOrWhiteSpace(name)) return "Tên không được để trống.";
            if (string.IsNullOrWhiteSpace(gender)) return "Giới tính không được để trống.";
            if (string.IsNullOrWhiteSpace(phone)) return "Số điện thoại không được để trống.";
            if (string.IsNullOrWhiteSpace(email)) return "Email không được để trống.";
            if (string.IsNullOrWhiteSpace(expertise)) return "Chuyên môn không được để trống.";
            return null;
        }

        public async Task<(bool Success, string? ErrorMessage, Trainer? Created)> CreateAsync(CreateTrainerDto dto)
        {
            var error = Validate(dto.Name_T, dto.Gender_T, dto.Phone_T, dto.Email_T, dto.Expertise_T);
            if (error != null) return (false, error, null);

            var user = await _userRepository.GetByIdAsync(dto.UserID);
            if (user == null)
                return (false, "UserID không tồn tại.", null);

            if (user.RoleUser != "Trainer")
                return (false, "Tài khoản này không có vai trò Trainer.", null);

            if (await _trainerRepository.GetByUserIdAsync(dto.UserID) != null)
                return (false, "UserID này đã được gắn với 1 Trainer khác.", null);

            var trainer = new Trainer
            {
                TrainerID = "T" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
                UserID = dto.UserID,
                Name_T = dto.Name_T,
                Gender_T = dto.Gender_T,
                Phone_T = dto.Phone_T,
                Email_T = dto.Email_T,
                Expertise_T = dto.Expertise_T
            };

            var created = await _trainerRepository.CreateAsync(trainer);
            return created ? (true, null, trainer) : (false, "Tạo trainer thất bại.", null);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateAsync(string trainerId, UpdateTrainerDto dto)
        {
            var existing = await _trainerRepository.GetByIdAsync(trainerId);
            if (existing == null) return (false, "Không tìm thấy trainer.");

            var error = Validate(dto.Name_T, dto.Gender_T, dto.Phone_T, dto.Email_T, dto.Expertise_T);
            if (error != null) return (false, error);

            existing.Name_T = dto.Name_T;
            existing.Gender_T = dto.Gender_T;
            existing.Phone_T = dto.Phone_T;
            existing.Email_T = dto.Email_T;
            existing.Expertise_T = dto.Expertise_T;

            var updated = await _trainerRepository.UpdateAsync(existing);
            return updated ? (true, null) : (false, "Cập nhật trainer thất bại.");
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteAsync(string trainerId)
        {
            var existing = await _trainerRepository.GetByIdAsync(trainerId);
            if (existing == null) return (false, "Không tìm thấy trainer.");

            try
            {
                var deleted = await _trainerRepository.DeleteAsync(trainerId);
                return deleted ? (true, null) : (false, "Xoá trainer thất bại.");
            }
            catch (Exception ex) when (DbErrorHelper.IsForeignKeyViolation(ex))
            {
                return (false, "Không thể xoá trainer này vì đang có lịch hẹn liên quan.");
            }
        }
    }
}