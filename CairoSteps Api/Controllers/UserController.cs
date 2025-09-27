using CairoSteps_Api.Model.DTO;
using CairoSteps_Api.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace CairoSteps_Api.Controllers
{
    [Route("api/UserAuth")]
    [ApiController]
    [ApiVersionNeutral]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository userRepository;

        public UserController(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegesterRequestDto dto)
        {
            var user = await userRepository.RegisterAsync(dto);
            if (user != null)
            {
                return Ok(user);
            }
            return BadRequest("Some things is worng!");
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
            var token = await userRepository.LoginAsync(dto);
            if (token != null)
            {
                return Ok(token);
            }
            return BadRequest("Something is wrong!");
        }
    }
}
