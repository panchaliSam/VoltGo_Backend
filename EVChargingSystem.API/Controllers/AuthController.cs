using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Infrastructure.Security;
using System.Security.Claims;

namespace EVChargingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IEVOwnerService _ownerService;
        private readonly JwtTokenGenerator _jwt;

        public AuthController(IEVOwnerService ownerService, JwtTokenGenerator jwt)
        {
            _ownerService = ownerService;
            _jwt = jwt;
        }

        [HttpPost("ev-owner/register")]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterEVOwner([FromBody] EVOwner owner)
        {
            try
            {
                // Check if owner already exists
                var existingOwner = await _ownerService.GetByNicAsync(owner.NIC);
                if (existingOwner != null)
                {
                    return BadRequest(new { message = "EV Owner with this NIC already exists" });
                }

                await _ownerService.CreateAsync(owner);
                return Ok(new { message = "EV Owner registered successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("ev-owner/login")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginEVOwner([FromBody] LoginRequest request)
        {
            try
            {
                var owner = await _ownerService.GetByNicAsync(request.NIC);
                if (owner == null || !owner.IsActive)
                {
                    return Unauthorized(new { message = "Invalid credentials or account inactive" });
                }

                // Update last login
                owner.LastLoginAt = DateTime.UtcNow;
                await _ownerService.UpdateAsync(owner.NIC, owner);

                var token = _jwt.GenerateToken(owner.NIC, "EVOwner");
                return Ok(new { 
                    token, 
                    role = "EVOwner",
                    owner = new { owner.NIC, owner.Name, owner.Email, owner.PhoneNumber }
                });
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
                var nic = User.FindFirst(ClaimTypes.Name)?.Value;
                if (string.IsNullOrEmpty(nic))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                var owner = await _ownerService.GetByNicAsync(nic);
                if (owner == null)
                {
                    return NotFound(new { message = "EV Owner not found" });
                }

                return Ok(owner);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromBody] EVOwner owner)
        {
            try
            {
                var nic = User.FindFirst(ClaimTypes.Name)?.Value;
                if (string.IsNullOrEmpty(nic))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                // Ensure the NIC matches the authenticated user
                owner.NIC = nic;
                await _ownerService.UpdateAsync(nic, owner);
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
                var nic = User.FindFirst(ClaimTypes.Name)?.Value;
                if (string.IsNullOrEmpty(nic))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                await _ownerService.DeactivateAsync(nic);
                return Ok(new { message = "Account deactivated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class LoginRequest
    {
        public string NIC { get; set; } = string.Empty;
    }
}
