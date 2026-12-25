using BLL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API_TN.Controllers
{
    [ApiController]
    [Route("api/trainer/[controller]")] // => api/Sessions
    public class SessionsControllerT : ControllerBase
    {
        private readonly ISessionService _sessionService;

        public SessionsControllerT(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _sessionService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var session = await _sessionService.GetByIdAsync(id);
            return session == null ? NotFound(new { message = "Không tìm thấy buổi tập." }) : Ok(session);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSessionsDto dto)
        {
            var (success, error, created) = await _sessionService.CreateAsync(dto);
            if (!success) return BadRequest(new { message = error });
            return CreatedAtAction(nameof(GetById), new { id = created!.SessionID }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateSessionsDto dto)
        {
            if (await _sessionService.GetByIdAsync(id) == null)
                return NotFound(new { message = "Không tìm thấy buổi tập." });

            var (success, error) = await _sessionService.UpdateAsync(id, dto);
            return success ? NoContent() : BadRequest(new { message = error });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (await _sessionService.GetByIdAsync(id) == null)
                return NotFound(new { message = "Không tìm thấy buổi tập." });

            var (success, error) = await _sessionService.DeleteAsync(id);
            return success ? NoContent() : Conflict(new { message = error });
        }
    }
}