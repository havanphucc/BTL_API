using BLL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API_MB.Controllers
{
    [ApiController]
    [Route("api/member/[controller]")] // => api/Payments
    public class PaymentsControllerM : ControllerBase
    {
        private readonly IPaymentsService _paymentsService;

        public PaymentsControllerM(IPaymentsService paymentsService)
        {
            _paymentsService = paymentsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _paymentsService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var payment = await _paymentsService.GetByIdAsync(id);
            return payment == null ? NotFound(new { message = "Không tìm thấy khoản thanh toán." }) : Ok(payment);
        }

        // GET api/Payments/invoice/{invoiceId}  -> các lần thanh toán của 1 hoá đơn
        [HttpGet("invoice/{invoiceId}")]
        public async Task<IActionResult> GetByInvoiceId(string invoiceId)
            => Ok(await _paymentsService.GetByInvoiceIdAsync(invoiceId));

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePaymentDto dto)
        {
            var (success, error, created) = await _paymentsService.CreateAsync(dto);
            if (!success) return BadRequest(new { message = error });
            return CreatedAtAction(nameof(GetById), new { id = created!.PaymentID }, created);
        }

        // Không có PUT: khoản thanh toán đã ghi nhận thì không được sửa.
        // Ghi nhầm thì xoá (huỷ) rồi tạo lại.
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (await _paymentsService.GetByIdAsync(id) == null)
                return NotFound(new { message = "Không tìm thấy khoản thanh toán." });

            var (success, error) = await _paymentsService.DeleteAsync(id);
            return success ? NoContent() : BadRequest(new { message = error });
        }
    }
}