using DAL;
using Model;

namespace BLL
{
    public class PaymentsService : IPaymentsService
    {
        private readonly IPaymentsRepository _paymentsRepository;
        private readonly IInvoicesRepository _invoicesRepository;

        private static readonly string[] ValidMethods = { "Cash", "Transfer", "CreditCard" };

        public PaymentsService(IPaymentsRepository paymentsRepository, IInvoicesRepository invoicesRepository)
        {
            _paymentsRepository = paymentsRepository;
            _invoicesRepository = invoicesRepository;
        }

        public async Task<IEnumerable<Payment>> GetAllAsync()
            => await _paymentsRepository.GetAllAsync();

        public async Task<Payment?> GetByIdAsync(string paymentId)
            => await _paymentsRepository.GetByIdAsync(paymentId);

        public async Task<IEnumerable<Payment>> GetByInvoiceIdAsync(string invoiceId)
            => await _paymentsRepository.GetByInvoiceIdAsync(invoiceId);

        public async Task<(bool Success, string? ErrorMessage, Payment? Created)> CreateAsync(CreatePaymentDto dto)
        {
            if (dto.Amount <= 0)
                return (false, "Số tiền thanh toán phải lớn hơn 0.", null);

            if (!ValidMethods.Contains(dto.PaymentMethod))
                return (false, $"PaymentMethod phải là một trong: {string.Join(", ", ValidMethods)}.", null);

            var invoice = await _invoicesRepository.GetByIdAsync(dto.InvoiceID);
            if (invoice == null)
                return (false, "InvoiceID không tồn tại.", null);

            if (invoice.Status_INV == "Cancelled")
                return (false, "Hoá đơn đã bị huỷ, không thể thanh toán.", null);

            if (invoice.Status_INV == "Paid")
                return (false, "Hoá đơn đã thanh toán đủ rồi.", null);

            var previousPayments = await _paymentsRepository.GetByInvoiceIdAsync(dto.InvoiceID);
            var alreadyPaid = previousPayments.Sum(p => p.Amount);
            var remaining = invoice.TotalAmount - alreadyPaid;

            if (dto.Amount > remaining)
                return (false, $"Số tiền vượt quá số còn phải trả ({remaining}).", null);

            var payment = new Payment
            {
                PaymentID = "PAY" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
                InvoiceID = dto.InvoiceID,
                PaymentDate = DateTime.Now,
                Amount = dto.Amount,
                PaymentMethod = dto.PaymentMethod
            };

            string? newInvoiceStatus = dto.Amount == remaining ? "Paid" : null;

            var created = await _paymentsRepository.CreateAndSetInvoiceStatusAsync(payment, newInvoiceStatus);
            return created ? (true, null, payment) : (false, "Ghi nhận thanh toán thất bại.", null);
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteAsync(string paymentId)
        {
            var payment = await _paymentsRepository.GetByIdAsync(paymentId);
            if (payment == null) return (false, "Không tìm thấy khoản thanh toán.");

            var invoice = await _invoicesRepository.GetByIdAsync(payment.InvoiceID);
            string? newInvoiceStatus = invoice?.Status_INV == "Paid" ? "Unpaid" : null;

            var deleted = await _paymentsRepository.DeleteAndSetInvoiceStatusAsync(
                paymentId, payment.InvoiceID, newInvoiceStatus);
            return deleted ? (true, null) : (false, "Xoá khoản thanh toán thất bại.");
        }
    }
}