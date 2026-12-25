using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace DAL
{
    public interface ISessionRepository
    {
        Task<IEnumerable<Sessions>> GetAllAsync();
        Task<Sessions?> GetByIdAsync(string sessionId);
        Task<IEnumerable<Sessions>> GetByScheduleIdAsync(string scheduleId);
        Task<bool> CreateAsync(Sessions session);
        Task<bool> UpdateAsync(Sessions session);
        Task<bool> DeleteAsync(string sessionId);
    }
}
