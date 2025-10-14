// ============================================================================
// File: IUserRepository.cs
// Description: Repository interface for user data access operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Domain.Entities;
using MongoDB.Driver;

namespace EVChargingSystem.Application.Interfaces
{
    /// <summary>
    /// Repository interface for user data persistence operations
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Retrieves a user by their unique identifier
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User object if found, null otherwise</returns>
        Task<User?> GetByIdAsync(string id);
        
        /// <summary>
        /// Retrieves a user by their email address
        /// </summary>
        /// <param name="email">User's email address</param>
        /// <returns>User object if found, null otherwise</returns>
        Task<User?> GetByEmailAsync(string email);
        
        /// <summary>
        /// Retrieves a user by their National Identity Card number
        /// </summary>
        /// <param name="nic">National Identity Card number</param>
        /// <returns>User object if found, null otherwise</returns>
        Task<User?> GetByNICAsync(string nic);
        
        /// <summary>
        /// Retrieves all users from the database
        /// </summary>
        /// <returns>Collection of all users</returns>
        Task<IEnumerable<User>> GetAllAsync();
        
        /// <summary>
        /// Creates a new user in the database
        /// </summary>
        /// <param name="user">User object to create</param>
        Task CreateAsync(User user);
        
        /// <summary>
        /// Updates an existing user in the database
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="user">Updated user object</param>
        Task UpdateAsync(string id, User user);
        
        /// <summary>
        /// Deletes a user from the database
        /// </summary>
        /// <param name="id">User ID</param>
        Task DeleteAsync(string id);
        
        Task<bool> PartialUpdateAsync(string id, UpdateDefinition<User> update);
    }
}
