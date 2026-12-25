using BLL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API_MB.Controllers
{
    [ApiController]
    [Route("api/member/[controller]")] // => api/Invoices
    public class InvoicesControllerM : ControllerBase
    {
        private readonly IInvoicesService _invoicesService;

        public InvoicesControllerM(IInvoicesService invoicesService)
        {
            _invoicesService = invoicesService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _invoicesService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var invoice = await _invoicesService.GetByIdAsync(id);
            return invoice == null ? NotFound(new { message = "Không tìm thấy hoá đơn." }) : Ok(invoice);
        }

        // GET api/Invoices/member/{memberId}  -> hoá đơn của 1 member
        [HttpGet("member/{memberId}")]
        public async Task<IActionResult> GetByMemberId(string memberId)
            => Ok(await _invoicesService.GetByMemberIdAsync(memberId));

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateInvoiceDto dto)
        {
            var (success, error, created) = await _invoicesService.CreateAsync(dto);
            if (!success) return BadRequest(new { message = error });
            return CreatedAtAction(nameof(GetById), new { id = created!.InvoiceID }, created);
        }

        // POST api/Invoices/{id}/cancel  -> huỷ hoá đơn (hoá đơn không có Update/Delete)
        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(string id)
        {
            if (await _invoicesService.GetByIdAsync(id) == null)
                return NotFound(new { message = "Không tìm thấy hoá đơn." });

            var (success, error) = await _invoicesService.CancelAsync(id);
            return success ? NoContent() : BadRequest(new { message = error });
        }
    }
}