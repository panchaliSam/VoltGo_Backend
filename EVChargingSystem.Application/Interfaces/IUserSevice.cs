// ============================================================================
// File: IUserSevice.cs
// Description: Interface defining user management service operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Application.DTOs;
using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    /// <summary>
    /// Service interface for user management operations including authentication and CRUD
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Authenticates a user with email and password
        /// </summary>
        /// <param name="email">User's email address</param>
        /// <param name="password">User's password</param>
        /// <returns>User object if authentication successful, null otherwise</returns>
        Task<User?> AuthenticateAsync(string email, string password);
        
        /// <summary>
        /// Registers a new user in the system
        /// </summary>
        /// <param name="user">User object containing registration details</param>
        Task RegisterAsync(User user);
        
        /// <summary>
        /// Retrieves all users from the system
        /// </summary>
        /// <returns>Collection of all users</returns>
        Task<IEnumerable<User>> GetAllAsync();
        
        /// <summary>
        /// Gets a user by their unique identifier
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User object if found, null otherwise</returns>
        Task<User?> GetByIdAsync(string id);
        
        /// <summary>
        /// Gets a user by their email address
        /// </summary>
        /// <param name="email">User's email address</param>
        /// <returns>User object if found, null otherwise</returns>
        Task<User?> GetByEmailAsync(string email);
        
        /// <summary>
        /// Gets an EV owner by their National Identity Card number
        /// </summary>
        /// <param name="nic">National Identity Card number</param>
        /// <returns>User object if found, null otherwise</returns>
        Task<User?> GetByNICAsync(string nic);
        
        /// <summary>
        /// Updates an existing user's information
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="user">Updated user object</param>
        Task UpdateAsync(string id, User user);
        
        /// <summary>
        /// Deletes a user from the system
        /// </summary>
        /// <param name="id">User ID</param>
        Task DeleteAsync(string id);
        
        /// <summary>
        /// Deactivates a user account
        /// </summary>
        /// <param name="id">User ID</param>
        Task DeactivateAsync(string id);
        
        Task UpdateProfileAsync(string userId, UpdateProfileRequest request);
    }
}

