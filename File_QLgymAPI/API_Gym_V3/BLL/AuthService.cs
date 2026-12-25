using API.AUTH.Dtos;
using DAL;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Model;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace API.AUTH.Services
{
    public interface IAuthService
    {
        Task<(bool Success, string? ErrorMessage, LoginResultDto? Result)> LoginAsync(LoginDto dto);
    }

    /// <summary>
    /// Đăng nhập: kiểm tra tài khoản trong bảng Users, đúng thì cấp token (JWT).
    /// Class này nằm trong project API.AUTH, dùng lại IUserRepository có sẵn của DAL,
    /// nên KHÔNG phải sửa Model, BLL hay DAL.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public AuthService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<(bool Success, string? ErrorMessage, LoginResultDto? Result)> LoginAsync(LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                return (false, "Vui lòng nhập tên đăng nhập và mật khẩu.", null);

            var user = await _userRepository.GetByUsernameAsync(dto.Username);

            // Sai tên đăng nhập và sai mật khẩu dùng chung 1 thông báo,
            // để người ngoài không dò được tài khoản nào có tồn tại.
            if (user == null || user.PasswordHash != HashPassword(dto.Password))
                return (false, "Tên đăng nhập hoặc mật khẩu không đúng.", null);

            var minutes = int.TryParse(_configuration["Jwt:ExpireMinutes"], out var m) ? m : 60;
            var expiresAt = DateTime.UtcNow.AddMinutes(minutes);

            return (true, null, new LoginResultDto
            {
                Token = CreateToken(user, expiresAt),
                ExpiresAt = expiresAt,
                UserID = user.UserID,
                Username = user.Username,
                Role = user.RoleUser
            });
        }

        private string CreateToken(User user, DateTime expiresAtUtc)
        {
            var key = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("Thiếu Jwt:Key trong appsettings.json");

            // Chỉ ghi 3 thông tin vào token: ai (sub), tên đăng nhập, vai trò
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserID),
                new Claim("username", user.Username),
                new Claim("role", user.RoleUser)
            };

            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expiresAtUtc,
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // PHẢI giống hệt cách UserService băm mật khẩu khi tạo user (SHA256 -> chuỗi hex),
        // nếu không đăng nhập sẽ luôn báo sai mật khẩu.
        private static string HashPassword(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }
    }
}