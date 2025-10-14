// ============================================================================
// File: AuthController.cs
// Description: API controller for authentication and user profile management
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Infrastructure.Security;
using EVChargingSystem.API.Models;
using System.Security.Claims;

namespace EVChargingSystem.API.Controllers
{
    /// <summary>
    /// Controller for handling user authentication and profile operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly JwtTokenGenerator _jwt;

        /// <summary>
        /// Initializes a new instance of the AuthController class
        /// </summary>
        /// <param name="userService">User service for user operations</param>
        /// <param name="jwt">JWT token generator for authentication</param>
        public AuthController(IUserService userService, JwtTokenGenerator jwt)
        {
            _userService = userService;
            _jwt = jwt;
        }

        /// <summary>
        /// Registers a new user in the system
        /// </summary>
        /// <param name="user">User registration data</param>
        /// <returns>Success or error message</returns>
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

        /// <summary>
        /// Authenticates a user and returns a JWT token
        /// </summary>
        /// <param name="login">User login credentials</param>
        /// <returns>JWT token and user information if successful</returns>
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

                var token = _jwt.GenerateToken(user.Id, user.Role, user.NIC);
                var response = new { 
                    token, 
                    role = user.Role
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves the authenticated user's profile information
        /// </summary>
        /// <returns>User profile data</returns>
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

        /// <summary>
        /// Updates the authenticated user's profile information
        /// </summary>
        /// <param name="userData">Updated user data</param>
        /// <returns>Success or error message</returns>
        [HttpPut("profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromBody] User userData)
        {
            try
            {
                // 1) Extract the user id from JWT (matches your JwtTokenGenerator)
                var userId = User.FindFirst("UserId")?.Value
                             ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                             ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

                if (string.IsNullOrWhiteSpace(userId))
                    return Unauthorized(new { message = "Invalid token: UserId claim is missing." });

                // 2) (Optional) Prevent changing immutable/sensitive fields via this endpoint
                //    You can map to a DTO instead. Here we null-out things we don't want updated.
                userData.Id = userId;              // enforce target id
                userData.PasswordHash = "";        // never accept from client
                userData.Password = "";            // ignore password here (use a separate endpoint)
                userData.Role = null;              // do not allow role changes here
                userData.NIC = null;               // if you don't want NIC to be editable here

                // 3) Update
                await _userService.UpdateAsync(userId, userData);

                // 4) Return a clean response (no secrets)
                return Ok(new
                {
                    message = "Profile updated successfully",
                    user = new
                    {
                        id = userId,
                        email = userData.Email,
                        phone = userData.Phone,
                        isActive = userData.IsActive,
                        fullName = userData.FullName,
                        address = userData.Address,
                        updatedAt = DateTime.UtcNow
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        /// <summary>
        /// Deactivates the authenticated user's account
        /// </summary>
        /// <returns>Success or error message</returns>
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

