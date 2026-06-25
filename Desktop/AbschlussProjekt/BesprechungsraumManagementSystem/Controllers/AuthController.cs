using BesprechungsraumManagementSystem.Models;
using BesprechungsraumManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace BesprechungsraumManagementSystem.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : Controller
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(Login request)
        {
            var result = await _authService.LoginAsync(request);

            if (!result.Success)
                return Unauthorized(new { message = result.Message });

            return Ok(result);
        }
    }
}
