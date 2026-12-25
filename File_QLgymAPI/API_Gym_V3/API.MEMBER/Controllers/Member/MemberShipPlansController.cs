using BLL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API_MB.Controllers
{
    [ApiController]
    [Route("api/member/[controller]")] // => api/MemberShipPlans
    public class MemberShipPlansControllerM : ControllerBase
    {
        private readonly IMemberShipPlanService _planService;

        public MemberShipPlansControllerM(IMemberShipPlanService planService)
        {
            _planService = planService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _planService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var plan = await _planService.GetByIdAsync(id);
            return plan == null ? NotFound(new { message = "Không tìm thấy gói." }) : Ok(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMemberShipPlansDto dto)
        {
            var (success, error, created) = await _planService.CreateAsync(dto);
            if (!success) return BadRequest(new { message = error });
            return CreatedAtAction(nameof(GetById), new { id = created!.PlanID }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateMemberShipPlansDto dto)
        {
            if (await _planService.GetByIdAsync(id) == null)
                return NotFound(new { message = "Không tìm thấy gói." });

            var (success, error) = await _planService.UpdateAsync(id, dto);
            return success ? NoContent() : BadRequest(new { message = error });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (await _planService.GetByIdAsync(id) == null)
                return NotFound(new { message = "Không tìm thấy gói." });

            var (success, error) = await _planService.DeleteAsync(id);
            return success ? NoContent() : Conflict(new { message = error });
        }
    }
}