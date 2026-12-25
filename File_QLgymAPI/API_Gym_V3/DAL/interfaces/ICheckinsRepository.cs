using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace DAL
{
    public interface ICheckinsRepository
    {
        Task<IEnumerable<Checkins>> GetAllAsync();
        Task<Checkins?> GetByIdAsync(string checkId);
        Task<Checkins?> GetActiveByMemberIdAsync(string memberId);
        Task<bool> CreateAsync(Checkins checkin);
        Task<bool> UpdateAsync(Checkins checkin);
        Task<bool> DeleteAsync(string checkId);
    }
}
