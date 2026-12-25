using BLL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API_TN.Controllers
{
    [ApiController]
    [Route("api/trainer/[controller]")] // => api/Facilities
    public class FacilitiesControllerT : ControllerBase
    {
        private readonly IFacilitiesService _facilitiesService;

        public FacilitiesControllerT(IFacilitiesService facilitiesService)
        {
            _facilitiesService = facilitiesService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _facilitiesService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var facility = await _facilitiesService.GetByIdAsync(id);
            return facility == null ? NotFound(new { message = "Không tìm thấy cơ sở." }) : Ok(facility);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateFacilitesDto dto)
        {
            var (success, error, created) = await _facilitiesService.CreateAsync(dto);
            if (!success) return BadRequest(new { message = error });
            return CreatedAtAction(nameof(GetById), new { id = created!.FacilityID }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateFacilitesDto dto)
        {
            if (await _facilitiesService.GetByIdAsync(id) == null)
                return NotFound(new { message = "Không tìm thấy cơ sở." });

            var (success, error) = await _facilitiesService.UpdateAsync(id, dto);
            return success ? NoContent() : BadRequest(new { message = error });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (await _facilitiesService.GetByIdAsync(id) == null)
                return NotFound(new { message = "Không tìm thấy cơ sở." });

            var (success, error) = await _facilitiesService.DeleteAsync(id);
            return success ? NoContent() : Conflict(new { message = error });
        }
    }
}