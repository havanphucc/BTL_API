using Model;
using DAL;
using System.Security.Cryptography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IUserRepository _userRepository;
        private static readonly string[] ValidStatuses = { "Active", "Inactive" };

        public MemberService(IMemberRepository memberRepository, IUserRepository userRepository)
        {
            _memberRepository = memberRepository;
            _userRepository = userRepository;
        }
        public async Task<IEnumerable<Member>> GetAllMembersAsync()
            => await _memberRepository.GetAllAsync();

        public async Task<Member?> GetByIdAsync(string memberId)
            => await _memberRepository.GetByIdAsync(memberId);

        public async Task<(bool Success, string? ErrorMessage, Member? CreateMember)> CreateMemberAsync(CreateMemberDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name_M))
                return (false, "Tên không được để trống.", null);

            if (string.IsNullOrWhiteSpace(dto.Email_M))
                return (false, "Email không được để trống.", null);

            var user = await _userRepository.GetByIdAsync(dto.UserID);
            if (user == null)
                return (false, "UserID không tồn tại.", null);

            var existingMember = await _memberRepository.GetByUserIdAsync(dto.UserID);
            if (existingMember != null)
                return (false, "UserID này đã được gắn với 1 Member khác.", null);

            var newMember = new Member
            {
                MemberID = "M" +Guid.NewGuid().ToString("N")[..6].ToUpper(),
                UserID = dto.UserID,
                Name_M = dto.Name_M,
                Phone_M = dto.Phone_M,
                Email_M = dto.Email_M,
                Status_M = "Active"
            };

            var created = await _memberRepository.CreateAsync(newMember);
            return created ? (true, null, newMember) : (false, "tạo member thất bại", null);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateMemberAsync(string memberId, UpdateMemberDto dto)
        {
            var existing = await _memberRepository.GetByIdAsync(memberId);
            if (existing == null) return (false, "Không tìm thấy member.");

            if (string.IsNullOrWhiteSpace(dto.Name_M))
                return (false, "Tên không được để trống.");

            if (!ValidStatuses.Contains(dto.Status_M))
                return (false, $"Status_M phải là một trong: {string.Join(", ", ValidStatuses)}.");

            existing.Name_M = dto.Name_M;
            existing.Phone_M = dto.Phone_M;
            existing.Email_M = dto.Email_M;
            existing.Status_M = dto.Status_M;
            var updated = await _memberRepository.UpdateAsync(existing);
            return updated ? (true, null) : (false, "Cập nhật member thất bại.");
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteMemberAsync(string memberId)
        {
            var existing = await _memberRepository.GetByIdAsync(memberId);
            if (existing == null) return (false, "Không tìm thấy member.");

            try
            {
                var deleted = await _memberRepository.DeleteAsync(memberId);
                return deleted ? (true, null) : (false, "Xóa member thất bại.");
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            // 547 = mã lỗi FK constraint của SQL Server
            {
                return (false, "Không thể xoá Member này vì đang có dữ liệu liên quan (gói tập, lịch hẹn, hoá đơn...).");
            }
        }
    }
}
