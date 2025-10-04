using Microsoft.AspNetCore.Mvc;
using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using BCrypt.Net;

namespace EVChargingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SetupController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public SetupController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpPost("create-first-admin")]
        public async Task<IActionResult> CreateFirstAdmin([FromBody] CreateAdminRequest request)
        {
            try
            {
                // Check if any admin users already exist
                var existingAdmins = await _userRepository.GetAllAsync();
                if (existingAdmins.Any(u => u.Role == "Backoffice"))
                {
                    return BadRequest(new { message = "Admin user already exists. Use regular login." });
                }

                // Create the first admin user
                var adminUser = new User
                {
                    UserEmail = request.UserEmail,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                    Role = "Backoffice",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                await _userRepository.CreateAsync(adminUser);

                return Ok(new { 
                    message = "First admin user created successfully",
                    userEmail = adminUser.UserEmail,
                    role = adminUser.Role
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("check-admin-exists")]
        public async Task<IActionResult> CheckAdminExists()
        {
            try
            {
                var users = await _userRepository.GetAllAsync();
                var adminExists = users.Any(u => u.Role == "Backoffice");
                
                return Ok(new { 
                    adminExists,
                    message = adminExists ? "Admin user exists" : "No admin user found"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class CreateAdminRequest
    {
        public string UserEmail { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
