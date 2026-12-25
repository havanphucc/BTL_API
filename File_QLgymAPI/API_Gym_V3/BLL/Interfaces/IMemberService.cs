using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public interface IMemberService
    {
        Task<IEnumerable<Member>> GetAllMembersAsync();
        Task<Member?> GetByIdAsync(string Id);
        Task<(bool Success, string ? ErrorMessage, Member? CreateMember)> CreateMemberAsync(CreateMemberDto dto);
        Task<(bool Success, string ? ErrorMessage)> UpdateMemberAsync(string Id, UpdateMemberDto dto);
        Task<(bool Success, string ? ErrorMessage)> DeleteMemberAsync(string Id);
    }
}
