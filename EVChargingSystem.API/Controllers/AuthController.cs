using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Infrastructure.Security;
using EVChargingSystem.API.Models;
using System.Security.Claims;

namespace EVChargingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly JwtTokenGenerator _jwt;

        public AuthController(IUserService userService, JwtTokenGenerator jwt)
        {
            _userService = userService;
            _jwt = jwt;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            try
            {
                var existingUser = await _userService.GetByEmailAsync(user.Email);
                if (existingUser != null)
                {
                    return BadRequest(new { message = "User with this email already exists" });
                }

                if (user.Role == "EVOwner" && !string.IsNullOrEmpty(user.NIC))
                {
                    var existingByNIC = await _userService.GetByNICAsync(user.NIC);
                    if (existingByNIC != null)
                    {
                        return BadRequest(new { message = "EV Owner with this NIC already exists" });
                    }
                }

                await _userService.RegisterAsync(user);
                return Ok(new { message = "User registered successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] UserLoginRequest login)
        {
            try
            {
                var user = await _userService.AuthenticateAsync(login.Email, login.Password);
                if (user == null || !user.IsActive)
                {
                    return Unauthorized(new { message = "Invalid credentials or account inactive" });
                }

                user.LastLoginAt = DateTime.UtcNow;
                await _userService.UpdateAsync(user.Id, user);

                var token = _jwt.GenerateToken(user.Id, user.Role);
                var response = new { 
                    token, 
                    role = user.Role,
                    user = new { 
                        user.Id, 
                        user.Email, 
                        user.Phone, 
                        user.Role,
                        user.IsActive,
                        user.NIC,
                        user.FullName,
                        user.Address
                    }
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.Name)?.Value;
                var role = User.FindFirst(ClaimTypes.Role)?.Value;
                
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                var user = await _userService.GetByIdAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "User not found" });
                }
                
                return Ok(user);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromBody] User userData)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.Name)?.Value;
                
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                await _userService.UpdateAsync(userId, userData);
                return Ok(new { message = "Profile updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("deactivate")]
        [Authorize]
        public async Task<IActionResult> DeactivateAccount()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.Name)?.Value;
                
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                await _userService.DeactivateAsync(userId);
                return Ok(new { message = "Account deactivated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

}

