// ============================================================================
// File: UserService.cs
// Description: Service implementation for user management operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using BCrypt.Net;
using EVChargingSystem.Application.DTOs;
using MongoDB.Driver;

namespace EVChargingSystem.Application.Services
{
    /// <summary>
    /// Service implementation for managing user accounts and authentication
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        /// <summary>
        /// Initializes a new instance of the UserService class
        /// </summary>
        /// <param name="repo">User repository for data access</param>
        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        /// <summary>
        /// Authenticates a user with email and password credentials
        /// </summary>
        /// <param name="email">User's email address</param>
        /// <param name="password">User's password</param>
        /// <returns>User object if authentication successful, null otherwise</returns>
        public async Task<User?> AuthenticateAsync(string email, string password)
        {
            var user = await _repo.GetByEmailAsync(email);
            Console.WriteLine(user); if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)) 
                return null;
            return user;
        }

        /// <summary>
        /// Registers a new user in the system with hashed password
        /// </summary>
        /// <param name="user">User object containing registration details</param>
        public async Task RegisterAsync(User user)
        {
            // Hash the password before storing
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.Password);
            await _repo.CreateAsync(user);
        }

        /// <summary>
        /// Retrieves all users from the system
        /// </summary>
        /// <returns>Collection of all users</returns>
        public async Task<IEnumerable<User>> GetAllAsync() => await _repo.GetAllAsync();

        /// <summary>
        /// Gets a user by their unique identifier
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User object if found, null otherwise</returns>
        public async Task<User?> GetByIdAsync(string id) => await _repo.GetByIdAsync(id);
        
        /// <summary>
        /// Gets a user by their email address
        /// </summary>
        /// <param name="email">User's email address</param>
        /// <returns>User object if found, null otherwise</returns>
        public async Task<User?> GetByEmailAsync(string email) => await _repo.GetByEmailAsync(email);
        
        /// <summary>
        /// Gets an EV owner by their National Identity Card number
        /// </summary>
        /// <param name="nic">National Identity Card number</param>
        /// <returns>User object if found, null otherwise</returns>
        public async Task<User?> GetByNICAsync(string nic) => await _repo.GetByNICAsync(nic);

        /// <summary>
        /// Updates an existing user's information with optional password re-hashing
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="user">Updated user object</param>
        public async Task UpdateAsync(string id, User user)
        {
            // If password is being updated, hash it
            if (!string.IsNullOrEmpty(user.Password) && !user.Password.StartsWith("$2"))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.Password);
            }
            await _repo.UpdateAsync(id, user);
        }

        /// <summary>
        /// Deletes a user from the system
        /// </summary>
        /// <param name="id">User ID</param>
        public async Task DeleteAsync(string id) => await _repo.DeleteAsync(id);

        /// <summary>
        /// Deactivates a user account by setting IsActive to false
        /// </summary>
        /// <param name="id">User ID</param>
        public async Task DeactivateAsync(string id)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user != null)
            {
                user.IsActive = false;
                await _repo.UpdateAsync(user.Id, user);
            }
        }

        public async Task UpdateProfileAsync(string userId, UpdateProfileRequest request)
        {
            var existingUser = await _repo.GetByIdAsync(userId);
            if (existingUser == null) throw new KeyNotFoundException("User not found.");

            var updates = new List<UpdateDefinition<User>>();

            // Only set fields that are provided (null = don't change)
            if (request.Email is not null)
                updates.Add(Builders<User>.Update.Set(u => u.Email, request.Email));

            if (request.Phone is not null)
                updates.Add(Builders<User>.Update.Set(u => u.Phone, request.Phone));

            if (request.FullName is not null)
                updates.Add(Builders<User>.Update.Set(u => u.FullName, request.FullName));

            if (request.Address is not null)
                updates.Add(Builders<User>.Update.Set(u => u.Address, request.Address));

            // Password: change only when provided & non-empty
            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);
                updates.Add(Builders<User>.Update.Set(u => u.PasswordHash, hash));

                // Optional: if you still keep a legacy plaintext field and want it gone:
                // updates.Add(Builders<User>.Update.Unset(u => u.Password));
            }

            if (updates.Count == 0) return;

            var ok = await _repo.PartialUpdateAsync(userId, Builders<User>.Update.Combine(updates));
            if (!ok) throw new KeyNotFoundException("User not found.");
        }

    }
}
