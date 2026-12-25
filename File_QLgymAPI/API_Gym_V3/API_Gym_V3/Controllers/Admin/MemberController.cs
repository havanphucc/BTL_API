using BLL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API_Gym_V3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MemberController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _memberService.GetAllMembersAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var member = await _memberService.GetByIdAsync(id);
            return member == null ? NotFound(new { message = "Không tìm thấy member." }) : Ok(member);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMemberDto dto)
        {
            var (success, error, createdMember) = await _memberService.CreateMemberAsync(dto);
            if (!success) return BadRequest(new { message = error });
            return CreatedAtAction(nameof(GetById), new { id = createdMember!.MemberID }, createdMember);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateMemberDto dto)
        {
            var (success, error) = await _memberService.UpdateMemberAsync(id, dto);
            return success ? NoContent() : BadRequest(new { message = error });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var existing = await _memberService.GetByIdAsync(id);
            if (existing == null)
                return NotFound(new { message = "Không tìm thấy member." });

            var (success, error) = await _memberService.DeleteMemberAsync(id);
            return success ? NoContent() : Conflict(new { message = error });
        }
    }
}
