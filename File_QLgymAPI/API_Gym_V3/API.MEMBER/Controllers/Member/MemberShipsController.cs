using BLL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API_MB.Controllers
{
    [ApiController]
    [Route("api/member/[controller]")] // => api/MemberShips
    public class MemberShipsControllerM : ControllerBase
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipsControllerM(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _memberShipService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var memberShip = await _memberShipService.GetByIdAsync(id);
            return memberShip == null ? NotFound(new { message = "Không tìm thấy membership." }) : Ok(memberShip);
        }

        // GET api/MemberShips/member/{memberId}  -> các gói của 1 member
        [HttpGet("member/{memberId}")]
        public async Task<IActionResult> GetByMemberId(string memberId)
            => Ok(await _memberShipService.GetByMemberIdAsync(memberId));

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMemberShipDto dto)
        {
            var (success, error, created) = await _memberShipService.CreateAsync(dto);
            if (!success) return BadRequest(new { message = error });
            return CreatedAtAction(nameof(GetById), new { id = created!.MemberShipID }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateMemberShipDto dto)
        {
            if (await _memberShipService.GetByIdAsync(id) == null)
                return NotFound(new { message = "Không tìm thấy membership." });

            var (success, error) = await _memberShipService.UpdateAsync(id, dto);
            return success ? NoContent() : BadRequest(new { message = error });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (await _memberShipService.GetByIdAsync(id) == null)
                return NotFound(new { message = "Không tìm thấy membership." });

            var (success, error) = await _memberShipService.DeleteAsync(id);
            return success ? NoContent() : Conflict(new { message = error });
        }
    }
}