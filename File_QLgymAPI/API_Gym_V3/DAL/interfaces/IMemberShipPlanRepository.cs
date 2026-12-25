using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace DAL
{
    public interface IMemberShipPlanRepository
    {
        Task<IEnumerable<MemberShipPlans>> GetAllAsync();
        Task<MemberShipPlans?> GetByIdAsync(string planId);
        Task<MemberShipPlans?> GetByPlanNameAsync(string planName);
        Task<bool> CreateAsync(MemberShipPlans plan);
        Task<bool> UpdateAsync(MemberShipPlans plan);
        Task<bool> DeleteAsync(string planId);
    }
}
