using Model;

namespace BLL
{
    public interface IPaymentsService
    {
        Task<IEnumerable<Payment>> GetAllAsync();
        Task<Payment?> GetByIdAsync(string paymentId);
        Task<IEnumerable<Payment>> GetByInvoiceIdAsync(string invoiceId);
        Task<(bool Success, string? ErrorMessage, Payment? Created)> CreateAsync(CreatePaymentDto dto);
        Task<(bool Success, string? ErrorMessage)> DeleteAsync(string paymentId);
    }
}