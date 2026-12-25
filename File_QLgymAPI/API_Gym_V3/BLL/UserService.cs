using System.Security.Cryptography;
using DAL;
using Model;
using System.Text;

namespace BLL
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private static readonly string[] ValidRoles = { "Admin", "Member", "Trainer" };

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
            => await _userRepository.GetAllAsync();

        public async Task<User?> GetUserByIdAsync(string userId)
            => await _userRepository.GetByIdAsync(userId);

        public async Task<(bool Success, string? ErrorMessage, User? CreatedUser)> CreateUserAsync(CreateUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username))
                return (false, "Username không được để trống.", null);

            if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 6)
                return (false, "Password phải có ít nhất 6 ký tự.", null);

            if (!ValidRoles.Contains(dto.RoleUser))
                return (false, $"RoleUser phải là một trong: {string.Join(", ", ValidRoles)}.", null);

            var existing = await _userRepository.GetByUsernameAsync(dto.Username);
            if (existing != null)
                return (false, "Username đã tồn tại.", null);

            var newUser = new User
            {
                UserID = "U" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
                Username = dto.Username,
                PasswordHash = HashPassword(dto.Password),
                RoleUser = dto.RoleUser,
            };

            var created = await _userRepository.CreateAsync(newUser);
            return created ? (true, null, newUser) : (false, "Tạo user thất bại.", null);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateUserAsync(string userId, UpdateUserDto dto)
        {
            var existing = await _userRepository.GetByIdAsync(userId);
            if (existing == null) return (false, "Không tìm thấy user.");

            if (string.IsNullOrWhiteSpace(dto.Username))
                return (false, "Username không được để trống.");

            if (!ValidRoles.Contains(dto.RoleUser))
                return (false, $"RoleUser phải là một trong: {string.Join(", ", ValidRoles)}.");

            existing.Username = dto.Username;
            existing.PasswordHash = dto.Password;
            existing.RoleUser = dto.RoleUser;

            var updated = await _userRepository.UpdateAsync(existing);
            return updated ? (true, null) : (false, "Cập nhật thất bại.");
        }


        public async Task<(bool Success, string? ErrorMessage)> DeleteUserAsync(string userId)
        {
            var existing = await _userRepository.GetByIdAsync(userId);
            if (existing == null) return (false, "Không tìm thấy user.");
            var deleted = await _userRepository.DeleteAsync(userId);
            return deleted ? (true, null) : (false, "Xoá thất bại.");
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }
    }
}
