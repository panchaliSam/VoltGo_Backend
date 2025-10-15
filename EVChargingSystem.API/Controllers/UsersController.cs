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
        /// Updates an existing user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="user">Updated user data</param>
        /// <returns>Success message</returns>
        [HttpPut("{id}")]
        [Authorize(Roles = "BACKOFFICE_OPERATOR")]
        public async Task<IActionResult> Update(string id, [FromBody] User user)
        {
            await _service.UpdateAsync(id, user);
            return Ok(new { message = "User updated successfully" });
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
}
