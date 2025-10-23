// ============================================================================
// File: UsersController.cs
// Description: API controller for user management operations (Back Office only)
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.API.Controllers
{
    /// <summary>
    /// Controller for managing users (Back Office access only)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;

        /// <summary>
        /// Initializes a new instance of the UsersController class
        /// </summary>
        /// <param name="service">User service for user operations</param>
        public UsersController(IUserService service)
        {
            _service = service;
        }

        /// <summary>
        /// Retrieves all users from the system
        /// </summary>
        /// <returns>Collection of all users</returns>
        [HttpGet]
        [Authorize(Roles = "BACKOFFICE_OPERATOR")]
        public async Task<IActionResult> GetAll()
        {
            var users = await _service.GetAllAsync();
            return Ok(users);
        }

        /// <summary>
        /// Retrieves a specific user by ID
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User object if found</returns>
        [HttpGet("{id}")]
        [Authorize(Roles = "BACKOFFICE_OPERATOR")]
        public async Task<IActionResult> GetById(string id)
        {
            var user = await _service.GetByIdAsync(id);
            return user == null
                ? NotFound(new { message = "User not found" })
                : Ok(user);
        }

        /// <summary>
        /// Updates an existing user (partial update supported)
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="updateRequest">Fields to update (only provided fields will be updated)</param>
        /// <returns>Success message</returns>
        [HttpPatch("{id}")]
        [Authorize(Roles = "BACKOFFICE_OPERATOR")]
        public async Task<IActionResult> Update(string id, [FromBody] UserUpdateRequest updateRequest)
        {
            try
            {
                // Get existing user
                var existingUser = await _service.GetByIdAsync(id);
                if (existingUser == null)
                {
                    return NotFound(new { message = "User not found" });
                }

                // Update only provided fields
                
                if (!string.IsNullOrEmpty(updateRequest.Email))
                    existingUser.Email = updateRequest.Email;
                
                if (!string.IsNullOrEmpty(updateRequest.Phone))
                    existingUser.Phone = updateRequest.Phone;
                
                if (!string.IsNullOrEmpty(updateRequest.NIC))
                    existingUser.NIC = updateRequest.NIC;
                
                if (updateRequest.Role.HasValue)
                    existingUser.Role = updateRequest.Role.Value;
                
                if (updateRequest.IsActive.HasValue)
                    existingUser.IsActive = updateRequest.IsActive.Value;

                await _service.UpdateAsync(id, existingUser);
                return Ok(new { message = "User updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Deletes a user from the system
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>Success message</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = "BACKOFFICE_OPERATOR")]
        public async Task<IActionResult> Delete(string id)
        {
            await _service.DeleteAsync(id);
            return Ok(new { message = "User deleted successfully" });
        }
    }

    /// <summary>
    /// Request model for partial user updates
    /// </summary>
    public class UserUpdateRequest
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? NIC { get; set; }
        public EVChargingSystem.Domain.Enums.RoleType? Role { get; set; }
        public bool? IsActive { get; set; }
    }
}
