using BLL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API_TN.Controllers
{
    [ApiController]
    [Route("api/trainer/[controller]")] // => api/Trainers
    public class TrainersControllerT : ControllerBase
    {
        private readonly ITrainerService _trainerService;

        public TrainersControllerT(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _trainerService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var trainer = await _trainerService.GetByIdAsync(id);
            return trainer == null ? NotFound(new { message = "Không tìm thấy trainer." }) : Ok(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTrainerDto dto)
        {
            var (success, error, created) = await _trainerService.CreateAsync(dto);
            if (!success) return BadRequest(new { message = error });
            return CreatedAtAction(nameof(GetById), new { id = created!.TrainerID }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateTrainerDto dto)
        {
            if (await _trainerService.GetByIdAsync(id) == null)
                return NotFound(new { message = "Không tìm thấy trainer." });

            var (success, error) = await _trainerService.UpdateAsync(id, dto);
            return success ? NoContent() : BadRequest(new { message = error });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (await _trainerService.GetByIdAsync(id) == null)
                return NotFound(new { message = "Không tìm thấy trainer." });

            var (success, error) = await _trainerService.DeleteAsync(id);
            return success ? NoContent() : Conflict(new { message = error });
        }
    }
}