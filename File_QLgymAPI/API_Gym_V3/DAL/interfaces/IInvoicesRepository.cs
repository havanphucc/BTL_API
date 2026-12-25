using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace DAL
{
    public interface IInvoicesRepository
    {
        Task<IEnumerable<Invoice>> GetAllAsync();
        Task<Invoice?> GetByIdAsync(string invoiceId);
        Task<IEnumerable<Invoice>> GetByMemberIdAsync(string memberId);
        Task<bool> CreateAsync(Invoice invoice);
        Task<bool> UpdateStatusAsync(string invoiceId, string status);
    }
}
