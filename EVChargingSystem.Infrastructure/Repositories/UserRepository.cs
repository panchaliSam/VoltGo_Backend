// ============================================================================
// File: UserRepository.cs
// Description: MongoDB repository implementation for user data persistence
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Infrastructure.Persistence;
using MongoDB.Driver;
using EVChargingSystem.Domain.Enums;
using System.Linq;

namespace EVChargingSystem.Infrastructure.Repositories
{
    /// <summary>
    /// MongoDB repository implementation for user data operations
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly IMongoCollection<User> _users;

        /// <summary>
        /// Initializes a new instance of the UserRepository class
        /// </summary>
        /// <param name="context">MongoDB context for database access</param>
        public UserRepository(IMongoDatabase database)
        {
            _users = database.GetCollection<User>("Users");
        }

        /// <summary>
        /// Retrieves a user by their unique identifier from MongoDB
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User object if found, null otherwise</returns>
        public async Task<User?> GetByIdAsync(string id) =>
            await _users.Find(u => u.Id == id).FirstOrDefaultAsync();

        /// <summary>
        /// Retrieves a user by their email address from MongoDB
        /// </summary>
        /// <param name="email">User's email address</param>
        /// <returns>User object if found, null otherwise</returns>
        public async Task<User?> GetByEmailAsync(string email) =>
            await _users.Find(u => u.Email == email).FirstOrDefaultAsync();

        /// <summary>
        /// Retrieves a user by their National Identity Card number from MongoDB
        /// </summary>
        /// <param name="nic">National Identity Card number</param>
        /// <returns>User object if found, null otherwise</returns>
        public async Task<User?> GetByNICAsync(string nic) =>
            await _users.Find(u => u.NIC == nic).FirstOrDefaultAsync();

        /// <summary>
        /// Retrieves all users from MongoDB
        /// </summary>
        /// <returns>Collection of all users</returns>
        public async Task<IEnumerable<User>> GetAllAsync() =>
            await _users.Find(_ => true).ToListAsync();

        /// <summary>
        /// Inserts a new user document into MongoDB
        /// </summary>
        /// <param name="user">User object to insert</param>
        public async Task CreateAsync(User user)
        {
            // Validate allowed roles (enum-based)
            var allowedRoles = new[] { RoleType.ADMIN, RoleType.BACKOFFICE_OPERATOR, RoleType.EV_OWNER, RoleType.STATION_OPERATOR };
            if (!allowedRoles.Contains(user.Role))
                throw new ArgumentException("Invalid role. Allowed values: ADMIN, BACKOFFICE_OPERATOR, EV_OWNER, STATION_OPERATOR.");

            await _users.InsertOneAsync(user);
        }

        /// <summary>
        /// Replaces an existing user document in MongoDB
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="user">Updated user object</param>
        public async Task UpdateAsync(string id, User user) =>
            await _users.ReplaceOneAsync(u => u.Id == id, user);

        /// <summary>
        /// Deletes a user document from MongoDB
        /// </summary>
        /// <param name="id">User ID</param>
        public async Task DeleteAsync(string id) =>
            await _users.DeleteOneAsync(u => u.Id == id);

        public async Task<bool> PartialUpdateAsync(string id, UpdateDefinition<User> update)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Id, id);
            var result = await _users.UpdateOneAsync(filter, update);
            return result.MatchedCount > 0;
        }
    }
}
