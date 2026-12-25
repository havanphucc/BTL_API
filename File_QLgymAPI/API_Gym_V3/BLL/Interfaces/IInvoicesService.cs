using Model;

namespace BLL
{
    public interface IInvoicesService
    {
        Task<IEnumerable<Invoice>> GetAllAsync();
        Task<Invoice?> GetByIdAsync(string invoiceId);
        Task<IEnumerable<Invoice>> GetByMemberIdAsync(string memberId);
        Task<(bool Success, string? ErrorMessage, Invoice? Created)> CreateAsync(CreateInvoiceDto dto);
        Task<(bool Success, string? ErrorMessage)> CancelAsync(string invoiceId);
    }
}