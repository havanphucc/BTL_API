using DAL;
using Model;

namespace BLL
{
    public class InvoicesService : IInvoicesService
    {
        private readonly IInvoicesRepository _invoicesRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public InvoicesService(
            IInvoicesRepository invoicesRepository,
            IMemberRepository memberRepository,
            IMemberShipRepository memberShipRepository)
        {
            _invoicesRepository = invoicesRepository;
            _memberRepository = memberRepository;
            _memberShipRepository = memberShipRepository;
        }

        public async Task<IEnumerable<Invoice>> GetAllAsync()
            => await _invoicesRepository.GetAllAsync();

        public async Task<Invoice?> GetByIdAsync(string invoiceId)
            => await _invoicesRepository.GetByIdAsync(invoiceId);

        public async Task<IEnumerable<Invoice>> GetByMemberIdAsync(string memberId)
            => await _invoicesRepository.GetByMemberIdAsync(memberId);

        public async Task<(bool Success, string? ErrorMessage, Invoice? Created)> CreateAsync(CreateInvoiceDto dto)
        {
            if (dto.OriginalAmount <= 0)
                return (false, "OriginalAmount phải lớn hơn 0.", null);

            if (dto.DiscountAmount < 0 || dto.DiscountAmount > dto.OriginalAmount)
                return (false, "DiscountAmount phải từ 0 đến OriginalAmount.", null);

            if (await _memberRepository.GetByIdAsync(dto.MemberID) == null)
                return (false, "MemberID không tồn tại.", null);

            var memberShip = await _memberShipRepository.GetByIdAsync(dto.MemberShipID);
            if (memberShip == null)
                return (false, "MemberShipID không tồn tại.", null);

            if (memberShip.MemberID != dto.MemberID)
                return (false, "MemberShip này không thuộc về member đã chọn.", null);

            var invoice = new Invoice
            {
                InvoiceID = "INV" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
                MemberID = dto.MemberID,
                MemberShipID = dto.MemberShipID,
                OriginalAmount = dto.OriginalAmount,
                DiscountAmount = dto.DiscountAmount,
                TotalAmount = dto.OriginalAmount - dto.DiscountAmount, 
                Status_INV = "Unpaid",                                 
                CreatedDate = DateTime.Now
            };

            var created = await _invoicesRepository.CreateAsync(invoice);
            return created ? (true, null, invoice) : (false, "Tạo hoá đơn thất bại.", null);
        }

        public async Task<(bool Success, string? ErrorMessage)> CancelAsync(string invoiceId)
        {
            var existing = await _invoicesRepository.GetByIdAsync(invoiceId);
            if (existing == null) return (false, "Không tìm thấy hoá đơn.");

            if (existing.Status_INV == "Cancelled")
                return (false, "Hoá đơn này đã bị huỷ rồi.");

            if (existing.Status_INV == "Paid")
                return (false, "Hoá đơn đã thanh toán, không thể huỷ.");

            var updated = await _invoicesRepository.UpdateStatusAsync(invoiceId, "Cancelled");
            return updated ? (true, null) : (false, "Huỷ hoá đơn thất bại.");
        }
    }
}