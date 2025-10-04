using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Infrastructure.Security;
using Microsoft.AspNetCore.Http;

namespace EVChargingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly JwtTokenGenerator _jwt;

        public UsersController(IUserService service, JwtTokenGenerator jwt)
        {
            _service = service;
            _jwt = jwt;
        }

        [HttpPost("register")]
        [Authorize(Roles = "Backoffice")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            try
            {
                await _service.RegisterAsync(user);
                return Ok(new { message = "User registered successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] User login)
        {
            var user = await _service.AuthenticateAsync(login.UserEmail, login.PasswordHash);
            if (user == null)
            {
                return new ObjectResult(new { message = "Invalid credentials" })
                {
                    StatusCode = StatusCodes.Status401Unauthorized
                };
            }

            var token = _jwt.GenerateToken(user.UserEmail, user.Role);
            return Ok(new { token, role = user.Role });
        }

        [HttpGet]
        [Authorize(Roles = "Backoffice")]
        public async Task<IActionResult> GetAll()
        {
            var users = await _service.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Backoffice")]
        public async Task<IActionResult> GetById(string id)
        {
            var user = await _service.GetByIdAsync(id);
            return user == null
                ? NotFound(new { message = "User not found" })
                : Ok(user);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Backoffice")]
        public async Task<IActionResult> Update(string id, [FromBody] User user)
        {
            await _service.UpdateAsync(id, user);
            return Ok(new { message = "User updated successfully" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Backoffice")]
        public async Task<IActionResult> Delete(string id)
        {
            await _service.DeleteAsync(id);
            return Ok(new { message = "User deleted successfully" });
        }
    }
}
