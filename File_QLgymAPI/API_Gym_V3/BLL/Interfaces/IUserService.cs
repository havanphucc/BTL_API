using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(string userId);
        Task<(bool Success, string? ErrorMessage, User? CreatedUser)> CreateUserAsync(CreateUserDto dto);
        Task<(bool Success, string? ErrorMessage)> UpdateUserAsync(string userId, UpdateUserDto dto);
        Task<(bool Success, string? ErrorMessage)> DeleteUserAsync(string userId);
    }
}
