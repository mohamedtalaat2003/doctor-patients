using Microsoft.AspNetCore.Mvc;
using Task.DTOs;
using Task.Interfaces;

namespace Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IRegisterService _registerService;
        private readonly ILoginService _loginService;

        public AuthController(IRegisterService registerService, ILoginService loginService)
        {
            _registerService = registerService;
            _loginService = loginService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RequestRegisterDto model)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _registerService.Register(model);

            if (!response.Succeeded)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] RequestLoginDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _loginService.Login(model);

            if (response is null)
                return Unauthorized(new { message = "Invalid email or password" });

            return Ok(response);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RequestRefreshTokenDto model)
        {
            var response = await _loginService.Refresh(model);

            if (response is null)
                return Unauthorized(new { message = "Invalid refresh token" });

            return Ok(response);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RequestRefreshTokenDto model)
        {
            var isLoggedOut = await _loginService.Logout(model);

            if (!isLoggedOut)
                return Unauthorized(new { message = "Invalid refresh token" });

            return Ok(new { message = "Logged out" });
        }
    }
}
