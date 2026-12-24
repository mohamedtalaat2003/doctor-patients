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

        public AuthController(IRegisterService registerService)
        {
            _registerService = registerService;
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
    }
}
