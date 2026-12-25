using Model;

namespace DAL
{
    public interface IPaymentsRepository
    {
        Task<IEnumerable<Payment>> GetAllAsync();
        Task<Payment?> GetByIdAsync(string paymentId);
        Task<IEnumerable<Payment>> GetByInvoiceIdAsync(string invoiceId);
        Task<bool> CreateAsync(Payment payment);
        Task<bool> CreateAndSetInvoiceStatusAsync(Payment payment, string? newInvoiceStatus);
        Task<bool> DeleteAndSetInvoiceStatusAsync(string paymentId, string invoiceId, string? newInvoiceStatus);
        Task<bool> DeleteAsync(string paymentId);
    }
}