using API.AUTH.Dtos;
using API.AUTH.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.AUTH.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // => api/Auth
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST api/Auth/login  -> đăng nhập, trả về token
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var (success, error, result) = await _authService.LoginAsync(dto);
            if (!success) return Unauthorized(new { message = error });
            return Ok(result);
        }

        // GET api/Auth/me  -> xem thông tin trong token (để kiểm tra token có hợp lệ không)
        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            return Ok(new
            {
                userId = User.FindFirst("sub")?.Value,
                username = User.FindFirst("username")?.Value,
                role = User.FindFirst("role")?.Value
            });
        }
    }
}