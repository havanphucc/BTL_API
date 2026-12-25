using BLL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API_MB.Controllers
{
    [ApiController]
    [Route("api/member/[controller]")] // => api/Checkins
    public class CheckinsControllerM : ControllerBase
    {
        private readonly ICheckinsService _checkinsService;

        public CheckinsControllerM(ICheckinsService checkinsService)
        {
            _checkinsService = checkinsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _checkinsService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var checkin = await _checkinsService.GetByIdAsync(id);
            return checkin == null ? NotFound(new { message = "Không tìm thấy lượt check-in." }) : Ok(checkin);
        }

        // POST api/Checkins  -> Check-in (giờ vào do server tự ghi)
        [HttpPost]
        public async Task<IActionResult> CheckIn([FromBody] CreateCheckinsDto dto)
        {
            var (success, error, created) = await _checkinsService.CheckInAsync(dto);
            if (!success) return BadRequest(new { message = error });
            return CreatedAtAction(nameof(GetById), new { id = created!.CheckID }, created);
        }

        // POST api/Checkins/{id}/checkout  -> Check-out (không cần body, giờ ra do server tự ghi)
        [HttpPost("{id}/checkout")]
        public async Task<IActionResult> CheckOut(string id)
        {
            if (await _checkinsService.GetByIdAsync(id) == null)
                return NotFound(new { message = "Không tìm thấy lượt check-in." });

            var (success, error) = await _checkinsService.CheckOutAsync(id);
            return success ? NoContent() : BadRequest(new { message = error });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (await _checkinsService.GetByIdAsync(id) == null)
                return NotFound(new { message = "Không tìm thấy lượt check-in." });

            var (success, error) = await _checkinsService.DeleteAsync(id);
            return success ? NoContent() : BadRequest(new { message = error });
        }
    }
}