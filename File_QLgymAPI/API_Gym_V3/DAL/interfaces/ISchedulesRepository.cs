using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace DAL
{
    public interface ISchedulesRepository
    {
        Task<IEnumerable<Schedules>> GetAllAsync();
        Task<Schedules?> GetByIdAsync(string scheduleId);
        Task<IEnumerable<Schedules>> GetByTrainerIdAsync(string trainerId);    
        Task<IEnumerable<Schedules>> GetByFacilityIdAsync(string facilityId);
        Task<bool> CreateAsync(Schedules schedule);
        Task<bool> UpdateAsync(Schedules schedule);
        Task<bool> DeleteAsync(string scheduleId);
    }
}
