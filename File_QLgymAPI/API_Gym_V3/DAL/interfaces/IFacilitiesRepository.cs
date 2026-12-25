using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace DAL
{
    public interface  IFacilitiesRepository
    {
        Task<IEnumerable<Facilites>> GetAllAsync();
        Task<Facilites?> GetByIdAsync(string facilityId);
        Task<bool> CreateAsync(Facilites facility);
        Task<bool> UpdateAsync(Facilites facility);
        Task<bool> DeleteAsync(string facilityId);
    }
}
