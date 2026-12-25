using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace DAL
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync();
        Task<Trainer?> GetByIdAsync(string trainerId);
        Task<Trainer?> GetByUserIdAsync(string userId);
        Task<bool> CreateAsync(Trainer trainer);
        Task<bool> UpdateAsync(Trainer trainer);
        Task<bool> DeleteAsync(string trainerId);
    }
}
