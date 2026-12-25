using BLL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API_TN.Controllers
{
    [ApiController]
    [Route("api/trainer/[controller]")] // => api/Schedules
    public class SchedulesControllerT : ControllerBase
    {
        private readonly ISchedulesService _schedulesService;

        public SchedulesControllerT(ISchedulesService schedulesService)
        {
            _schedulesService = schedulesService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _schedulesService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var schedule = await _schedulesService.GetByIdAsync(id);
            return schedule == null ? NotFound(new { message = "Không tìm thấy lịch hẹn." }) : Ok(schedule);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSchedulesDto dto)
        {
            var (success, error, created) = await _schedulesService.CreateAsync(dto);
            if (!success) return BadRequest(new { message = error });
            return CreatedAtAction(nameof(GetById), new { id = created!.ScheduleID }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateSchedulesDto dto)
        {
            if (await _schedulesService.GetByIdAsync(id) == null)
                return NotFound(new { message = "Không tìm thấy lịch hẹn." });

            var (success, error) = await _schedulesService.UpdateAsync(id, dto);
            return success ? NoContent() : BadRequest(new { message = error });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (await _schedulesService.GetByIdAsync(id) == null)
                return NotFound(new { message = "Không tìm thấy lịch hẹn." });

            var (success, error) = await _schedulesService.DeleteAsync(id);
            return success ? NoContent() : Conflict(new { message = error });
        }
    }
}